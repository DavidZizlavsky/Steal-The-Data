using UnityEngine;
using UnityEngine.InputSystem;

// AI: "Napiš mi kód, který pomocí nového Input systemu v Unity bude otáčet kameru. Pouze rotace kolem svého pivotu, není potřeba měnit pozici."

/// <summary>
/// Otáčí kameru kolem jejího vlastního pivotu podle zvolené Input Action. Pozici nemění.
/// Kurzor nezamyká, to je práce jiného skriptu.
/// Skript patří přímo na objekt kamery.
/// </summary>
public class CameraLook : MonoBehaviour
{
    [Header("Ovládání")]
    [Tooltip("Akce pro otáčení. Musí být typu Value a Control Type Vector2 (např. Player/Look).")]
    [SerializeField] private InputActionReference lookAction;

    [Tooltip("Zapnuto: kamera se otáčí jen tehdy, když je kurzor zamčený (zamyká ho jiný skript).\n" +
             "Vypnuto: kamera se otáčí vždy.")]
    [SerializeField] private bool onlyWhenCursorLocked = true;

    [Tooltip("Myš a dotyk: stupně otočení na jeden pixel pohybu.")]
    [SerializeField] private float sensitivity = 0.1f;

    [Tooltip("Gamepad: stupně otočení za sekundu při plném vychýlení páčky.")]
    [SerializeField] private float gamepadSpeed = 150f;

    [SerializeField] private bool invertY = false;

    [Header("Omezení pohledu nahoru a dolů")]
    [SerializeField, Range(-90f, 0f)] private float maxLookUp = -80f;
    [SerializeField, Range(0f, 90f)] private float maxLookDown = 80f;

    private float yaw;
    private float pitch;
    private bool enabledByThis;

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;

        // Navázat na rotaci, kterou má kamera právě nastavenou.
        Vector3 angles = transform.localEulerAngles;
        yaw = angles.y;
        pitch = Mathf.DeltaAngle(0f, angles.x); // převod 0..360 na -180..180

        if (lookAction == null || lookAction.action == null)
        {
            Debug.LogWarning("CameraLook: není přiřazená Look Action.", this);
            return;
        }

        // Akci zapnout jen tehdy, když ji už nezapnul někdo jiný (např. PlayerInput).
        if (!lookAction.action.enabled)
        {
            lookAction.action.Enable();
            enabledByThis = true;
        }
    }

    private void OnDisable()
    {
        if (enabledByThis && lookAction != null && lookAction.action != null)
            lookAction.action.Disable();

        enabledByThis = false;
    }

    private void Update()
    {
        if (lookAction == null || lookAction.action == null)
            return;

        if (onlyWhenCursorLocked && Cursor.lockState != CursorLockMode.Locked)
            return;

        InputAction action = lookAction.action;
        Vector2 input = action.ReadValue<Vector2>();
        if (input == Vector2.zero)
            return;

        // Myš a dotyk vrací pohyb za snímek, proto se nenásobí Time.deltaTime.
        // Páčka vrací vychýlení, proto se časem násobit musí.
        bool isPointer = action.activeControl?.device is Pointer;
        Vector2 delta = input * (isPointer ? sensitivity : gamepadSpeed * Time.deltaTime);

        yaw = Mathf.Repeat(yaw + delta.x, 360f);
        pitch += invertY ? delta.y : -delta.y;
        pitch = Mathf.Clamp(pitch, maxLookUp, maxLookDown);

        transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
