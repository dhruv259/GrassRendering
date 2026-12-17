using UnityEngine;
using UnityEngine.InputSystem;

public class DemoController : MonoBehaviour
{
    [Header("References")]
    public Material grassMaterial;

    [Header("Camera Movement")]
    public float moveSpeed = 8f;
    public float lookSensitivity = 0.15f;

    [Header("Wind Controls")]
    [Range(0f, 1.5f)]
    public float windStrength = 0.40f;

    private float _yaw;
    private float _pitch;
    private int _currentMode = 0;

    private float _deltaTime = 0.0f;
    private GUIStyle _fpsStyle;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _yaw = angles.y;
        _pitch = angles.x;

        if (grassMaterial != null)
        {
            grassMaterial.SetInt("_DebugMode", 0);
            if (grassMaterial.HasProperty("_WindStrength"))
                windStrength = grassMaterial.GetFloat("_WindStrength");
        }
    }

    private void Update()
    {
        HandleCameraMovement();
        HandleDebugKeys();
        UpdateFPS();
    }

    private void UpdateFPS()
    {
        _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
    }

    private void HandleCameraMovement()
    {
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse == null || keyboard == null) return;
        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            _yaw += delta.x * lookSensitivity;
            _pitch -= delta.y * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch, -85f, 85f);
            transform.eulerAngles = new Vector3(_pitch, _yaw, 0f);
        }

        float h = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
        float v = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
        float up = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);

        Vector3 move = (transform.forward * v + transform.right * h + Vector3.up * up) * moveSpeed * Time.deltaTime;
        transform.position += move;
    }

    private void HandleDebugKeys()
    {
        if (grassMaterial == null || Keyboard.current == null) return;

        var kb = Keyboard.current;
        if (kb.digit1Key.wasPressedThisFrame) SetDebugMode(0);
        if (kb.digit2Key.wasPressedThisFrame) SetDebugMode(1);
        if (kb.digit3Key.wasPressedThisFrame) SetDebugMode(2);
        if (kb.digit4Key.wasPressedThisFrame) SetDebugMode(3);
    }

    private void SetDebugMode(int mode)
    {
        _currentMode = mode;
        grassMaterial.SetInt("_DebugMode", _currentMode);
    }

    private void OnGUI()
    {
        string[] modeNames = {
            "1: Final Render",
            "2: Normals",
        };

        GUI.Box(new Rect(15, 15, 290, 185), "Graphics Demo Controls");
        GUI.Label(new Rect(25, 40, 270, 20), "RMB + WASD / QE: Fly Camera");

        for (int i = 0; i < modeNames.Length; i++)
        {
            string prefix = (_currentMode == i) ? "> " : "   ";
            GUI.Label(new Rect(25, 62 + i * 18, 270, 20), prefix + modeNames[i]);
        }

        GUI.Label(new Rect(25, 142, 270, 20), $"Wind Strength: {windStrength:F2}");
        float newWind = GUI.HorizontalSlider(new Rect(25, 165, 265, 20), windStrength, 0.0f, 1.5f);
        if (!Mathf.Approximately(newWind, windStrength))
        {
            windStrength = newWind;
            if (grassMaterial != null)
                grassMaterial.SetFloat("_WindStrength", windStrength);
        }

        if (_fpsStyle == null)
        {
            _fpsStyle = new GUIStyle(GUI.skin.label);
            _fpsStyle.alignment = TextAnchor.MiddleRight;
            _fpsStyle.fontSize = 15;
            _fpsStyle.fontStyle = FontStyle.Bold;
            _fpsStyle.normal.textColor = Color.white;
        }

        float avgFps = (_deltaTime > 0f) ? (1.0f / _deltaTime) : 0f;

        float boxWidth = 175f;
        float boxHeight = 36f;
        Rect fpsRect = new Rect(Screen.width - boxWidth - 15f, 15f, boxWidth, boxHeight);

        GUI.Box(fpsRect, "");
        GUI.Label(new Rect(fpsRect.x, fpsRect.y, boxWidth - 10f, boxHeight), $"FPS: {avgFps:F1}", _fpsStyle);
    }
}