Shader "Custom/StylizedGrass"
{
    Properties
    {
        [Header(Colors)]
        _BaseColor ("Root Color (Ambient Occlusion)", Color) = (0.05, 0.16, 0.04, 1)
        _TipColor ("Tip Color", Color) = (0.38, 0.58, 0.14, 1)
        _TranslucencyColor ("Sun Translucency Tint", Color) = (1.0, 0.85, 0.35, 1)

        [Header(Blade Shape and Wind)]
        _RestBend ("Natural Droop / Curve", Range(0.0, 1.0)) = 0.25
        _WindDirection ("Wind Direction (XZ)", Vector) = (1.0, 0.0, 0.4, 0.0)
        _WindSpeed ("Wind Speed", Float) = 2.2
        _WindFrequency ("Wind Wave Frequency", Float) = 0.18
        _WindStrength ("Wind Strength", Float) = 0.45

        [Header(Lighting)]
        _TranslucencyPower ("Sun Glow Focus (Power)", Range(1.0, 16.0)) = 5.0
        _TranslucencyIntensity ("Sun Glow Intensity", Range(0.0, 3.0)) = 1.4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off // Render both front and back faces of each thin grass blade

        Pass
        {
            // ForwardBase gives us access to the main Directional Light (_WorldSpaceLightPos0 and _LightColor0)
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // Enables GPU Instancing so Graphics.DrawMeshInstanced works
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID // Required for reading per-instance matrices
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 _BaseColor;
            float4 _TipColor;
            float4 _TranslucencyColor;
            float _RestBend;
            float4 _WindDirection;
            float _WindSpeed;
            float _WindFrequency;
            float _WindStrength;
            float _TranslucencyPower;
            float _TranslucencyIntensity;

            // Evaluates a Quadratic Bezier curve at parameter t in [0, 1]
            float3 EvaluateBezier(float3 p0, float3 p1, float3 p2, float t)
            {
                float oneMinusT = 1.0 - t;
                return (oneMinusT * oneMinusT) * p0 +
                       (2.0 * oneMinusT * t) * p1 +
                       (t * t) * p2;
            }

            // Evaluates the analytical derivative B'(t) for exact surface normal calculation
            float3 EvaluateBezierDerivative(float3 p0, float3 p1, float3 p2, float t)
            {
                return 2.0 * (1.0 - t) * (p1 - p0) + 2.0 * t * (p2 - p1);
            }

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                // t = 0 at root, t = 1 at tip
                float t = v.uv.y;

                // 1. Sample world-space root position so wind ripples cohesively across the field
                float3 worldRoot = mul(unity_ObjectToWorld, float4(0.0, 0.0, 0.0, 1.0)).xyz;

                // 2. Calculate layered wind waves in world space (Day 4)
                float2 windDir = normalize(_WindDirection.xz + float2(0.0001, 0.0));
                float waveProjection = dot(worldRoot.xz, windDir);

                float primaryWave = sin(waveProjection * _WindFrequency + _Time.y * _WindSpeed);
                float gustWave = sin(waveProjection * (_WindFrequency * 2.3) + worldRoot.z * 0.35 + _Time.y * (_WindSpeed * 1.4));
                float windOffset = (primaryWave * 0.65 + gustWave * 0.35) * _WindStrength;

                // Convert world wind push into the blade's local XZ plane so rotated blades bend in the same world wind direction
                float3 worldWindPush = float3(windDir.x, 0.0, windDir.y) * windOffset;
                float3 localWindPush = mul((float3x3)unity_WorldToObject, worldWindPush);

                // 3. Construct Quadratic Bezier control points in local blade space (Day 3)
                float bladeHeight = 1.0; // Scaled automatically by unity_ObjectToWorld matrix
                float3 p0 = float3(0.0, 0.0, 0.0); // Root stays planted at origin
                float3 p1 = float3(0.0, bladeHeight * 0.5, _RestBend * 0.25); // Mid-control point

                // Tip control point bends forward naturally (_RestBend) plus dynamic wind push
                // Note: Because P2 is multiplied by t^2 in EvaluateBezier, the root stays locked while the tip sways smoothly
                float3 p2 = float3(
                    localWindPush.x,
                    bladeHeight - abs(windOffset) * 0.25, // Slightly lowers tip height as blade bends over
                    _RestBend + localWindPush.z
                );

                // 4. Evaluate curved spine position and keep original X width offset
                float3 bezierPos = EvaluateBezier(p0, p1, p2, t);
                float3 finalLocalPos = float3(v.vertex.x, bezierPos.y, bezierPos.z + bezierPos.x * 0.0);
                finalLocalPos.x += bezierPos.x;

                // 5. Compute analytical normal from curve tangent cross blade width vector
                float3 tangent = normalize(EvaluateBezierDerivative(p0, p1, p2, t));
                float3 bitangent = float3(1.0, 0.0, 0.0);
                float3 localNormal = normalize(cross(tangent, bitangent));

                // Transform position and analytical normal to world/clip space
                o.worldPos = mul(unity_ObjectToWorld, float4(finalLocalPos, 1.0)).xyz;
                o.worldNormal = UnityObjectToWorldNormal(localNormal);
                o.pos = UnityObjectToClipPos(float4(finalLocalPos, 1.0));
                o.uv = v.uv;

                return o;
            }

            fixed4 frag(v2f i, fixed facing : VFACE) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                // Flip normal if viewing the back side of the two-sided blade
                float3 N = normalize(i.worldNormal) * (facing > 0 ? 1.0 : -1.0);
                float3 L = normalize(_WorldSpaceLightPos0.xyz); // Sun direction
                float3 V = normalize(_WorldSpaceCameraPos - i.worldPos); // View direction toward camera

                // 1. Root-to-Tip Color Gradient (fakes ambient occlusion near the soil)
                float3 albedo = lerp(_BaseColor.rgb, _TipColor.rgb, pow(i.uv.y, 1.2));

                // 2. Soft Wrap-Diffuse Lighting (prevents harsh black shadows on thin grass)
                float NdotL = dot(N, L);
                float wrapDiffuse = saturate(NdotL * 0.5 + 0.5);
                float3 diffuse = albedo * _LightColor0.rgb * wrapDiffuse;

                // 3. View-Dependent Subsurface Scattering / Translucency (backlit sun glow)
                // Glows brightest when looking toward the sun (-L aligned with V) and stronger near the thin upper blade
                float backLight = saturate(dot(-L, V));
                float translucencyFactor = pow(backLight, _TranslucencyPower) * i.uv.y * _TranslucencyIntensity;
                float3 translucency = _TranslucencyColor.rgb * _LightColor0.rgb * translucencyFactor;

                // 4. Subtle ambient sky fill so shaded blades keep rich color
                float3 ambient = albedo * UNITY_LIGHTMODEL_AMBIENT.rgb;

                float3 finalColor = ambient + diffuse + translucency;
                return float4(finalColor, 1.0);
            }
            ENDCG
        }
    }
}