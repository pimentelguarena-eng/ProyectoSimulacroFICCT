using UnityEngine;

public class FuegoControlador : MonoBehaviour
{
    [Header("Estado del Fuego")]
    public bool esFuegoGrande;
    public float vidaFuego = 100f;
    [SerializeField] float vidaMaximaFuego = 100f;

    [Header("Componentes")]
    [SerializeField] ParticleSystem particulasLlamas;
    [SerializeField] ParticleSystem particulasHumo;
    [SerializeField] Light luzFuego;
    [SerializeField] AudioSource audioFuego;

    [Header("Daño")]
    [SerializeField] float danoPorSegundo = 25f;

    float intensidadLuzInicial = 1f;
    Vector3 escalaInicial;
    bool apagado;

    void Awake()
    {
        escalaInicial = transform.localScale;
        if (luzFuego != null)
        {
            intensidadLuzInicial = luzFuego.intensity;
        }
        if (vidaMaximaFuego <= 0f) vidaMaximaFuego = 100f;
    }

    public void AplicarExtintor(float potencia)
    {
        if (apagado || esFuegoGrande || potencia <= 0f) return;

        vidaFuego = Mathf.Max(0f, vidaFuego - potencia);
        float factor = Mathf.Clamp01(vidaFuego / vidaMaximaFuego);

        if (luzFuego != null)
        {
            luzFuego.intensity = intensidadLuzInicial * factor;
        }

        transform.localScale = Vector3.Lerp(escalaInicial * 0.35f, escalaInicial, factor);

        if (vidaFuego <= 0f)
        {
            apagado = true;
            if (particulasLlamas != null) particulasLlamas.Stop();
            if (particulasHumo != null) particulasHumo.Stop();
            if (luzFuego != null) luzFuego.enabled = false;
            if (audioFuego != null) audioFuego.Stop();

            if (GestorSimulacion.Instancia != null)
            {
                GestorSimulacion.Instancia.RegistrarFuegoApagado();
            }

            gameObject.SetActive(false);
        }
    }

    public void Encender()
    {
        apagado = false;
        vidaFuego = vidaMaximaFuego;
        gameObject.SetActive(true);

        if (particulasLlamas != null) particulasLlamas.Play();
        if (particulasHumo != null) particulasHumo.Play();
        if (luzFuego != null)
        {
            luzFuego.enabled = true;
            luzFuego.intensity = intensidadLuzInicial;
        }
        if (audioFuego != null && !audioFuego.isPlaying) audioFuego.Play();
    }

    public void EscalarFuego(float multiplicador, float escalaMaxima)
    {
        if (apagado || !gameObject.activeInHierarchy) return;

        Vector3 nuevaEscala = transform.localScale * multiplicador;
        nuevaEscala = Vector3.Min(nuevaEscala, escalaInicial * escalaMaxima);
        transform.localScale = nuevaEscala;
    }

    void OnTriggerStay(Collider other)
    {
        if (apagado) return;

        SaludJugador salud = other.GetComponentInParent<SaludJugador>();
        if (salud != null)
        {
            salud.RecibirDano(danoPorSegundo * Time.deltaTime, false);
        }
    }
}
