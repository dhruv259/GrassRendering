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
        _WindSpeed ("Wind Speed", Float) = 2.0
        _WindFrequency ("Wind Wave Frequency", Float) = 0.20
        _WindStrength ("Wind Strength", Float) = 0.40

        [Header(Lighting)]
        _TranslucencyPower ("Sun Glow Focus (Power)", Range(1.0, 16.0)) = 5.0
        _TranslucencyIntensity ("Sun Glow Intensity", Range(0.0, 3.0)) = 1.4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        Cull Off

        Pass
        {
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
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

            float3 EvaluateBezier(float3 p0, float3 p1, float3 p2, float t)
            {
                float oneMinusT = 1.0 - t;
                return (oneMinusT * oneMinusT) * p0 +
                       (2.0 * oneMinusT * t) * p1 +
                       (t * t) * p2;
            }

            float3 EvaluateBezierDerivative(float3 p0, float3 p1, float3 p2, float t)
            {
                return 2.0 * (1.0 - t) * (p1 - p0) + 2.0 * t * (p2 - p1);
            }

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                float t = v.uv.y;

                float3 worldRoot = mul(unity_ObjectToWorld, float4(0.0, 0.0, 0.0, 1.0)).xyz;

                float2 windDir = normalize(_WindDirection.xz + float2(0.0001, 0.0));
                float waveProjection = dot(worldRoot.xz, windDir);

                float primaryWave = sin(waveProjection * _WindFrequency + _Time.y * _WindSpeed);
                float gustWave = sin(waveProjection * (_WindFrequency * 2.3) + worldRoot.z * 0.35 + _Time.y * (_WindSpeed * 1.4));
                float windOffset = (primaryWave * 0.65 + gustWave * 0.35) * _WindStrength;

                float3 worldWindPush = float3(windDir.x, 0.0, windDir.y) * windOffset;
                float3 localWindPush = mul((float3x3)unity_WorldToObject, worldWindPush);

                float bladeHeight = 1.0;
                float3 p0 = float3(0.0, 0.0, 0.0);
                float3 p1 = float3(0.0, bladeHeight * 0.5, _RestBend * 0.25);
                float3 p2 = float3(
                    localWindPush.x,
                    bladeHeight - abs(windOffset) * 0.25,
                    _RestBend + localWindPush.z
                );

                float3 bezierPos = EvaluateBezier(p0, p1, p2, t);
                float3 finalLocalPos = float3(v.vertex.x, bezierPos.y, bezierPos.z + bezierPos.x * 0.0);
                finalLocalPos.x += bezierPos.x;

                float3 tangent = normalize(EvaluateBezierDerivative(p0, p1, p2, t));
                float3 bitangent = float3(1.0, 0.0, 0.0);
                float3 localNormal = normalize(cross(tangent, bitangent));

                o.worldPos = mul(unity_ObjectToWorld, float4(finalLocalPos, 1.0)).xyz;
                o.worldNormal = UnityObjectToWorldNormal(localNormal);
                o.pos = UnityObjectToClipPos(float4(finalLocalPos, 1.0));
                o.uv = v.uv;

                return o;
            }

            fixed4 frag(v2f i, fixed facing : VFACE) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                float3 N = normalize(i.worldNormal) * (facing > 0 ? 1.0 : -1.0);
                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                float3 V = normalize(_WorldSpaceCameraPos - i.worldPos);

                float3 albedo = lerp(_BaseColor.rgb, _TipColor.rgb, pow(i.uv.y, 1.2));

                float NdotL = dot(N, L);
                float wrapDiffuse = saturate(NdotL * 0.5 + 0.5);
                float3 diffuse = albedo * _LightColor0.rgb * wrapDiffuse;

                float backLight = saturate(dot(-L, V));
                float translucencyFactor = pow(backLight, _TranslucencyPower) * i.uv.y * _TranslucencyIntensity;
                float3 translucency = _TranslucencyColor.rgb * _LightColor0.rgb * translucencyFactor;

                float3 ambient = albedo * UNITY_LIGHTMODEL_AMBIENT.rgb;

                float3 finalColor = ambient + diffuse + translucency;
                return float4(finalColor, 1.0);
            }
            ENDCG
        }
    }
}