using UnityEngine;
using UnityEngine.AI;

public class PuertaInteractuable : MonoBehaviour, IInteractuable
{
    [Header("Configuración de Puerta")]
    [SerializeField] float anguloApertura = 90f;
    [SerializeField] float velocidadRotacion = 6f;
    [SerializeField] bool iniciaAbierta = false;
    public bool esSalidaEmergencia;
    [SerializeField] float desplazamientoPivoteX = -0.9f;

    [Header("Audio (Opcional)")]
    [SerializeField] AudioSource fuenteAudio;
    [SerializeField] AudioClip sonidoPuerta;

    Transform pivote;
    NavMeshObstacle obstaculoNavMesh;
    Quaternion rotacionCerrada;
    Quaternion rotacionAbierta;
    bool estaAbierta;
    bool desbloqueadaEmergencia;

    void Awake()
    {
        GameObject objPivote = new GameObject("Pivote_" + gameObject.name);
        pivote = objPivote.transform;
        pivote.SetParent(transform.parent, false);
        pivote.localPosition = new Vector3(transform.localPosition.x + desplazamientoPivoteX, transform.localPosition.y, transform.localPosition.z);
        pivote.localRotation = transform.localRotation;
        pivote.localScale = Vector3.one;

        transform.SetParent(pivote, true);

        rotacionCerrada = pivote.localRotation;
        rotacionAbierta = rotacionCerrada * Quaternion.Euler(0f, anguloApertura, 0f);

        obstaculoNavMesh = GetComponent<NavMeshObstacle>();
        if (obstaculoNavMesh == null)
        {
            obstaculoNavMesh = gameObject.AddComponent<NavMeshObstacle>();
            obstaculoNavMesh.shape = NavMeshObstacleShape.Box;
            MeshFilter mf = GetComponent<MeshFilter>();
            if (mf != null && mf.sharedMesh != null)
            {
                obstaculoNavMesh.center = mf.sharedMesh.bounds.center;
                obstaculoNavMesh.size = mf.sharedMesh.bounds.size;
            }
        }

        estaAbierta = iniciaAbierta;
        pivote.localRotation = estaAbierta ? rotacionAbierta : rotacionCerrada;
        ActualizarObstaculo();
    }

    void Update()
    {
        if (pivote == null) return;

        Quaternion objetivo = estaAbierta ? rotacionAbierta : rotacionCerrada;
        if (Quaternion.Angle(pivote.localRotation, objetivo) > 0.05f)
        {
            pivote.localRotation = Quaternion.Slerp(pivote.localRotation, objetivo, Time.deltaTime * velocidadRotacion);
        }
        else
        {
            pivote.localRotation = objetivo;
        }
    }

    public bool EstaDesbloqueada()
    {
        if (!esSalidaEmergencia) return true;
        if (desbloqueadaEmergencia) return true;
        return GestorSimulacion.Instancia != null && GestorSimulacion.Instancia.AlarmaActivada;
    }

    public void DesbloquearSalidaEmergencia()
    {
        desbloqueadaEmergencia = true;
    }

    public string ObtenerTextoIndicacion()
    {
        if (esSalidaEmergencia && !EstaDesbloqueada())
        {
            return "Salida de emergencia bloqueada (activa la alarma)";
        }

        return estaAbierta ? "[E] Cerrar puerta" : "[E] Abrir puerta";
    }

    public bool PuedeInteractuar()
    {
        return true;
    }

    public void Interactuar(GameObject jugador)
    {
        if (esSalidaEmergencia && !EstaDesbloqueada())
        {
            return;
        }

        estaAbierta = !estaAbierta;
        ActualizarObstaculo();

        if (fuenteAudio != null && sonidoPuerta != null)
        {
            fuenteAudio.PlayOneShot(sonidoPuerta);
        }
    }

    public void EstablecerEstado(bool abrir)
    {
        estaAbierta = abrir;
        ActualizarObstaculo();
    }

    void ActualizarObstaculo()
    {
        if (obstaculoNavMesh != null)
        {
            obstaculoNavMesh.carving = !estaAbierta;
        }
    }
}
