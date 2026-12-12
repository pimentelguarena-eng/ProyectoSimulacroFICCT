using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PersonaNPC : MonoBehaviour, IInteractuable
{
    public enum TipoNPC
    {
        Normal,
        Desorientado,
        Atrapado
    }

    [Header("Configuración")]
    public TipoNPC tipoNPC = TipoNPC.Normal;
    [SerializeField] Transform[] puntosPatrulla;
    [SerializeField] Transform destinoZonaSegura;
    [SerializeField] float velocidadPatrulla = 1.6f;
    [SerializeField] float velocidadGiroDesorientado = 120f;
    [SerializeField] float distanciaLlegada = 0.6f;

    NavMeshAgent agente;
    Transform jugadorObjetivo;
    int indicePatrulla;
    bool evacuando;
    bool siguiendoJugador;
    bool rescatado;
    bool enZonaSegura;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        if (GestorSimulacion.Instancia != null)
        {
            GestorSimulacion.Instancia.OnIniciarEmergencia.AddListener(AlIniciarEmergencia);
        }

        if (tipoNPC == TipoNPC.Normal && puntosPatrulla != null && puntosPatrulla.Length > 0 && agente.isOnNavMesh)
        {
            agente.speed = velocidadPatrulla;
            agente.SetDestination(puntosPatrulla[0].position);
        }
    }

    void OnDestroy()
    {
        if (GestorSimulacion.Instancia != null)
        {
            GestorSimulacion.Instancia.OnIniciarEmergencia.RemoveListener(AlIniciarEmergencia);
        }
    }

    void Update()
    {
        if (enZonaSegura) return;

        switch (tipoNPC)
        {
            case TipoNPC.Normal:
                ActualizarNormal();
                break;

            case TipoNPC.Desorientado:
                if (!rescatado)
                {
                    transform.Rotate(0f, velocidadGiroDesorientado * Time.deltaTime, 0f);
                }
                break;

            case TipoNPC.Atrapado:
                if (siguiendoJugador && jugadorObjetivo != null && agente.isOnNavMesh)
                {
                    agente.SetDestination(jugadorObjetivo.position);
                }
                break;
        }
    }

    void ActualizarNormal()
    {
        if (evacuando) return;
        if (puntosPatrulla == null || puntosPatrulla.Length == 0 || !agente.isOnNavMesh) return;

        if (!agente.pathPending && agente.remainingDistance <= distanciaLlegada)
        {
            indicePatrulla = (indicePatrulla + 1) % puntosPatrulla.Length;
            if (puntosPatrulla[indicePatrulla] != null)
            {
                agente.SetDestination(puntosPatrulla[indicePatrulla].position);
            }
        }
    }

    void AlIniciarEmergencia()
    {
        if (tipoNPC == TipoNPC.Normal)
        {
            IniciarEvacuacionAZonaSegura();
        }
    }

    void IniciarEvacuacionAZonaSegura()
    {
        evacuando = true;
        if (agente != null && agente.isOnNavMesh && destinoZonaSegura != null)
        {
            agente.speed = Random.Range(2.2f, 3.8f);
            agente.SetDestination(destinoZonaSegura.position);
        }
    }

    public string ObtenerTextoIndicacion()
    {
        if (tipoNPC == TipoNPC.Desorientado)
        {
            return "[E] Guiar persona desorientada";
        }
        if (tipoNPC == TipoNPC.Atrapado)
        {
            return "[E] Rescatar persona atrapada";
        }
        return string.Empty;
    }

    public bool PuedeInteractuar()
    {
        if (enZonaSegura) return false;
        if (tipoNPC == TipoNPC.Desorientado) return !rescatado;
        if (tipoNPC == TipoNPC.Atrapado) return !siguiendoJugador;
        return false;
    }

    public void Interactuar(GameObject jugador)
    {
        if (!PuedeInteractuar()) return;

        if (tipoNPC == TipoNPC.Desorientado)
        {
            rescatado = true;
            IniciarEvacuacionAZonaSegura();
        }
        else if (tipoNPC == TipoNPC.Atrapado)
        {
            rescatado = true;
            siguiendoJugador = true;
            jugadorObjetivo = jugador != null ? jugador.transform : null;
            if (agente != null)
            {
                agente.speed = Random.Range(2.8f, 3.6f);
            }
        }
    }

    public bool PuedeCompletarRescate()
    {
        if (enZonaSegura) return false;
        if (tipoNPC == TipoNPC.Normal) return evacuando || (GestorSimulacion.Instancia != null && GestorSimulacion.Instancia.AlarmaActivada);
        return rescatado;
    }

    public void MarcarEnZonaSegura()
    {
        enZonaSegura = true;
        siguiendoJugador = false;
        if (agente != null && agente.isOnNavMesh)
        {
            agente.ResetPath();
        }
    }
}
