using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InteractorJugador : MonoBehaviour
{
    [Header("Interacción")]
    [SerializeField] InputActionReference accionInteractuar;
    [SerializeField] float distanciaInteraccion = 3.2f;
    [SerializeField] LayerMask capaInteractuable;

    [Header("Referencias")]
    [SerializeField] TextMeshProUGUI textoIndicacion;
    [SerializeField] GameObject jugadorRaiz;

    IInteractuable objetivoActual;

    void Awake()
    {
        if (capaInteractuable.value == 0)
        {
            int capa = LayerMask.NameToLayer("Interactuable");
            if (capa >= 0) capaInteractuable = 1 << capa;
        }

        if (jugadorRaiz == null)
        {
            jugadorRaiz = transform.root.gameObject;
        }

        ActualizarIndicacion(null);
    }

    void OnEnable()
    {
        if (accionInteractuar != null && accionInteractuar.action != null)
        {
            accionInteractuar.action.Enable();
        }
    }

    void OnDisable()
    {
        if (accionInteractuar != null && accionInteractuar.action != null)
        {
            accionInteractuar.action.Disable();
        }
        ActualizarIndicacion(null);
    }

    void Update()
    {
        DetectarInteractuable();

        if (objetivoActual != null && PulsoInteractuar())
        {
            objetivoActual.Interactuar(jugadorRaiz);
            ActualizarIndicacion(objetivoActual.PuedeInteractuar() ? objetivoActual.ObtenerTextoIndicacion() : null);
        }
    }

    void DetectarInteractuable()
    {
        objetivoActual = null;
        Ray rayo = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(rayo, out RaycastHit impacto, distanciaInteraccion, capaInteractuable, QueryTriggerInteraction.Collide))
        {
            IInteractuable interactuable = impacto.collider.GetComponentInParent<IInteractuable>();
            if (interactuable != null && interactuable.PuedeInteractuar())
            {
                objetivoActual = interactuable;
                ActualizarIndicacion(interactuable.ObtenerTextoIndicacion());
                return;
            }
        }

        ActualizarIndicacion(null);
    }

    bool PulsoInteractuar()
    {
        if (accionInteractuar != null && accionInteractuar.action != null)
        {
            return accionInteractuar.action.WasPressedThisFrame();
        }

        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
    }

    void ActualizarIndicacion(string texto)
    {
        if (textoIndicacion == null) return;

        bool visible = !string.IsNullOrEmpty(texto);
        if (textoIndicacion.gameObject.activeSelf != visible)
        {
            textoIndicacion.gameObject.SetActive(visible);
        }

        if (visible)
        {
            textoIndicacion.text = texto;
        }
    }
}
