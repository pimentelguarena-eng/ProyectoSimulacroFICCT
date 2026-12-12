using UnityEngine;

public class PulsadorAlarma : MonoBehaviour, IInteractuable
{
    [Header("Audio")]
    [SerializeField] AudioSource fuenteAudio;
    [SerializeField] AudioClip clipAlarma;

    bool activada;

    void Awake()
    {
        if (fuenteAudio == null)
        {
            fuenteAudio = GetComponent<AudioSource>();
        }
    }

    public string ObtenerTextoIndicacion()
    {
        return "[E] Activar alarma de emergencia";
    }

    public bool PuedeInteractuar()
    {
        return !activada;
    }

    public void Interactuar(GameObject jugador)
    {
        if (activada) return;

        activada = true;

        if (fuenteAudio == null)
        {
            fuenteAudio = gameObject.AddComponent<AudioSource>();
        }

        if (clipAlarma != null)
        {
            fuenteAudio.clip = clipAlarma;
        }

        fuenteAudio.loop = true;
        if (fuenteAudio.clip != null && !fuenteAudio.isPlaying)
        {
            fuenteAudio.Play();
        }

        if (GestorSimulacion.Instancia != null)
        {
            GestorSimulacion.Instancia.IniciarEmergencia();
        }
    }
}
