using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ControladorPrimeraPersona : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;
    [SerializeField] InputActionReference accionAgachar;

    [Header("Velocidades (m/s)")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float velocidadAgachado = 1.8f;
    [SerializeField] float gravedad = -20f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    [Header("Postura")]
    [SerializeField] float alturaDePie = 1.8f;
    [SerializeField] float alturaAgachado = 0.9f;
    [SerializeField] float alturaCamaraDePie = 1.6f;
    [SerializeField] float alturaCamaraAgachado = 0.75f;

    public bool EstaAgachado { get; private set; }
    public bool PuedeMoverse { get; set; } = true;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        AplicarPostura(false);
    }

    void OnEnable()
    {
        if (accionCorrer != null && accionCorrer.action != null) accionCorrer.action.Enable();
        if (accionMirar != null && accionMirar.action != null) accionMirar.action.Enable();
        if (accionMover != null && accionMover.action != null) accionMover.action.Enable();
        if (accionAgachar != null && accionAgachar.action != null) accionAgachar.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        if (accionCorrer != null && accionCorrer.action != null) accionCorrer.action.Disable();
        if (accionMirar != null && accionMirar.action != null) accionMirar.action.Disable();
        if (accionMover != null && accionMover.action != null) accionMover.action.Disable();
        if (accionAgachar != null && accionAgachar.action != null) accionAgachar.action.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (!PuedeMoverse) return;

        ProcesarAgachado();
        Mirar();
        Mover();
    }

    void ProcesarAgachado()
    {
        bool pulsoAgachar = (accionAgachar != null && accionAgachar.action != null && accionAgachar.action.WasPressedThisFrame())
            || (accionAgachar == null && Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame);

        if (pulsoAgachar)
        {
            AplicarPostura(!EstaAgachado);
        }
    }

    void AplicarPostura(bool agachar)
    {
        EstaAgachado = agachar;
        float altura = agachar ? alturaAgachado : alturaDePie;
        controlador.height = altura;
        controlador.center = new Vector3(0f, altura * 0.5f, 0f);

        if (camara != null)
        {
            Vector3 posCam = camara.localPosition;
            posCam.y = agachar ? alturaCamaraAgachado : alturaCamaraDePie;
            camara.localPosition = posCam;
        }
    }

    void Mirar()
    {
        if (accionMirar == null || accionMirar.action == null || camara == null) return;

        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);

        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        if (accionMover == null || accionMover.action == null) return;

        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        bool estaCorriendo = !EstaAgachado && accionCorrer != null && accionCorrer.action != null && accionCorrer.action.IsPressed();
        float velocidad = EstaAgachado ? velocidadAgachado : (estaCorriendo ? velocidadCorrer : velocidadCaminar);

        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = Vector3.ClampMagnitude(direccion, 1f) * velocidad;

        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}
