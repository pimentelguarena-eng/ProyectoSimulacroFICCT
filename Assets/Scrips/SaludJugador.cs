using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaludJugador : MonoBehaviour
{
    [Header("Salud y Humo")]
    public float vidaActual = 100f;
    [SerializeField] float vidaMaxima = 100f;
    [Range(0f, 100f)]
    public float exposicionHumo = 0f;
    [SerializeField] float recuperacionHumoPorSegundo = 15f;

    [Header("UI")]
    [SerializeField] Slider barraVida;
    [SerializeField] Image imagenRellenoVida;
    [SerializeField] Image panelDanoRojo;
    [SerializeField] TextMeshProUGUI textoVida;
    [SerializeField] TextMeshProUGUI textoHumo;
    [SerializeField] float velocidadDesvanecimientoDano = 2.5f;

    bool estaMuerto;
    bool recibioDanoHumoEsteFrame;
    float alfaDanoActual;

    void Awake()
    {
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaMaxima);
        ActualizarUI();
    }

    void Update()
    {
        if (!recibioDanoHumoEsteFrame && exposicionHumo > 0f)
        {
            exposicionHumo = Mathf.Max(0f, exposicionHumo - recuperacionHumoPorSegundo * Time.deltaTime);
            ActualizarUI();
        }
        recibioDanoHumoEsteFrame = false;

        if (panelDanoRojo != null && alfaDanoActual > 0f)
        {
            alfaDanoActual = Mathf.MoveTowards(alfaDanoActual, 0f, velocidadDesvanecimientoDano * Time.deltaTime);
            Color c = panelDanoRojo.color;
            c.a = Mathf.Max(alfaDanoActual, (exposicionHumo / 100f) * 0.35f);
            panelDanoRojo.color = c;
        }
    }

    public void RecibirDano(float cantidad, bool esHumo = false)
    {
        if (estaMuerto || cantidad <= 0f) return;

        vidaActual = Mathf.Max(0f, vidaActual - cantidad);
        alfaDanoActual = Mathf.Clamp(alfaDanoActual + 0.35f, 0f, 0.65f);

        if (esHumo)
        {
            recibioDanoHumoEsteFrame = true;
        }

        ActualizarUI();

        if (vidaActual <= 0f)
        {
            estaMuerto = true;
            if (GestorSimulacion.Instancia != null)
            {
                GestorSimulacion.Instancia.FinalizarSimulacion(false, "Te quedaste sin vida por el fuego o el humo");
            }
        }
    }

    public void RegistrarExposicionHumo(float incremento)
    {
        if (estaMuerto) return;
        recibioDanoHumoEsteFrame = true;
        exposicionHumo = Mathf.Clamp(exposicionHumo + incremento, 0f, 100f);
        ActualizarUI();
    }

    void ActualizarUI()
    {
        float fraccion = vidaMaxima > 0f ? vidaActual / vidaMaxima : 0f;

        if (barraVida != null)
        {
            barraVida.value = fraccion;
        }

        if (imagenRellenoVida != null)
        {
            imagenRellenoVida.fillAmount = fraccion;
        }

        if (textoVida != null)
        {
            textoVida.text = $"Salud: {Mathf.CeilToInt(vidaActual)}%";
        }

        if (textoHumo != null)
        {
            textoHumo.text = $"Humo: {Mathf.RoundToInt(exposicionHumo)}%";
        }

        if (panelDanoRojo != null)
        {
            Color c = panelDanoRojo.color;
            c.a = Mathf.Max(alfaDanoActual, (exposicionHumo / 100f) * 0.35f);
            panelDanoRojo.color = c;
        }
    }
}
