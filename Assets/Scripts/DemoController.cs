using UnityEngine;
using UnityEngine.InputSystem;

public class DemoController : MonoBehaviour
{
    [Header("References")]
    public Material grassMaterial;

    [Header("Camera Movement")]
    public float moveSpeed = 8f;
    public float lookSensitivity = 0.15f;

    private float _yaw;
    private float _pitch;
    private int _currentMode = 0;

    private void Start()
    {
        Vector3 angles = transform.eulerAngles;
        _yaw = angles.y;
        _pitch = angles.x;

        if (grassMaterial != null)
            grassMaterial.SetInt("_DebugMode", 0);
    }

    private void Update()
    {
        HandleCameraMovement();
        HandleDebugKeys();
    }

    private void HandleCameraMovement()
    {
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse == null || keyboard == null) return;

        // Hold Right-Click to look around
        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            _yaw += delta.x * lookSensitivity;
            _pitch -= delta.y * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch, -85f, 85f);
            transform.eulerAngles = new Vector3(_pitch, _yaw, 0f);
        }

        // WASD + Q/E vertical movement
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
            "1: Final Painterly Render",
            "2: Analytical Bezier Normals",
            "3: World-Space Wind Wave Field",
            "4: Backlit Sun Translucency"
        };

        GUI.Box(new Rect(15, 15, 290, 125), "Graphics Demo Controls");
        GUI.Label(new Rect(25, 40, 270, 20), "RMB + WASD / QE: Fly Camera");
        for (int i = 0; i < modeNames.Length; i++)
        {
            string prefix = (_currentMode == i) ? "> " : "   ";
            GUI.Label(new Rect(25, 60 + i * 18, 270, 20), prefix + modeNames[i]);
        }
    }
}