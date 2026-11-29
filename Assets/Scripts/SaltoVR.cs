using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SaltoVR : MonoBehaviour
{
    public InputActionProperty botonSalto;
    public float alturaSalto = 0.5f;
    public float gravedad = -9.81f;
    CharacterController cc;
    float velY;

    void Awake() { cc = GetComponent<CharacterController>(); }
    void OnEnable() { botonSalto.action?.Enable(); }
    void OnDisable() { botonSalto.action?.Disable(); }

    void Update()
    {
        if (cc.isGrounded && velY < 0) velY = -2f;

        if (cc.isGrounded && botonSalto.action != null && botonSalto.action.WasPressedThisFrame())
            velY = Mathf.Sqrt(alturaSalto * -2f * gravedad);

        velY += gravedad * Time.deltaTime;
        cc.Move(Vector3.up * velY * Time.deltaTime);
    }
}
