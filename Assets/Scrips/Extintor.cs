using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Extintor : MonoBehaviour, IInteractuable
{
    [Header("Referencias")]
    [SerializeField] ParticleSystem polvoQuimico;
    [SerializeField] Collider colliderRecogida;
    [SerializeField] AudioSource audioExtintor;
    [SerializeField] TextMeshProUGUI textoAviso;

    [Header("Uso")]
    [SerializeField] float alcanceRayo = 5.5f;
    [SerializeField] float potenciaPorSegundo = 45f;
    [SerializeField] Vector3 posicionEnCamara = new Vector3(0.35f, -0.30f, 0.65f);

    bool recogido;
    Transform camaraJugador;
    float tiempoOcultarAviso;

    void Awake()
    {
        if (colliderRecogida == null)
        {
            colliderRecogida = GetComponent<Collider>();
        }

        if (polvoQuimico != null)
        {
            polvoQuimico.Stop();
        }
    }

    void Update()
    {
        if (textoAviso != null && tiempoOcultarAviso > 0f)
        {
            tiempoOcultarAviso -= Time.deltaTime;
            if (tiempoOcultarAviso <= 0f)
            {
                textoAviso.gameObject.SetActive(false);
            }
        }

        if (!recogido || camaraJugador == null) return;

        bool disparando = Mouse.current != null && Mouse.current.leftButton.isPressed;

        if (disparando)
        {
            if (polvoQuimico != null && !polvoQuimico.isPlaying)
            {
                polvoQuimico.Play();
            }
            if (audioExtintor != null && !audioExtintor.isPlaying)
            {
                audioExtintor.Play();
            }

            Ray rayo = new Ray(camaraJugador.position, camaraJugador.forward);
            if (Physics.Raycast(rayo, out RaycastHit impacto, alcanceRayo, ~0, QueryTriggerInteraction.Collide))
            {
                FuegoControlador fuego = impacto.collider.GetComponentInParent<FuegoControlador>();
                if (fuego != null)
                {
                    if (fuego.esFuegoGrande)
                    {
                        MostrarAviso("Fuego demasiado grande, ¡evacúa!");
                    }
                    else
                    {
                        fuego.AplicarExtintor(potenciaPorSegundo * Time.deltaTime);
                    }
                }
            }
        }
        else
        {
            if (polvoQuimico != null && polvoQuimico.isPlaying)
            {
                polvoQuimico.Stop();
            }
            if (audioExtintor != null && audioExtintor.isPlaying)
            {
                audioExtintor.Stop();
            }
        }
    }

    public string ObtenerTextoIndicacion()
    {
        return "[E] Recoger extintor";
    }

    public bool PuedeInteractuar()
    {
        return !recogido;
    }

    public void Interactuar(GameObject jugador)
    {
        if (recogido) return;

        recogido = true;

        if (colliderRecogida != null)
        {
            colliderRecogida.enabled = false;
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        Camera cam = jugador != null ? jugador.GetComponentInChildren<Camera>() : Camera.main;
        if (cam == null) cam = Camera.main;

        if (cam != null)
        {
            camaraJugador = cam.transform;
            transform.SetParent(camaraJugador, false);
            transform.localPosition = posicionEnCamara;
            transform.localRotation = Quaternion.identity;
        }

        MostrarAviso("Extintor equipado (mantén clic izquierdo para usar)");
    }

    void MostrarAviso(string mensaje)
    {
        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(true);
            textoAviso.text = mensaje;
            tiempoOcultarAviso = 2f;
        }
        else if (GestorSimulacion.Instancia != null)
        {
            GestorSimulacion.Instancia.MostrarAviso(mensaje, 2f);
        }
    }
}
