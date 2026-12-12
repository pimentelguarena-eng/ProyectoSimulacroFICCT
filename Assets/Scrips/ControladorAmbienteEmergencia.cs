using System.Collections.Generic;
using UnityEngine;

public class ControladorAmbienteEmergencia : MonoBehaviour
{
    public enum EstadoSenal
    {
        Normal,
        Emergencia,
        Bloqueada
    }

    [Header("Iluminación Normal")]
    [SerializeField] List<Light> lucesNormales = new List<Light>();
    [SerializeField] Light directionalLight;
    [SerializeField] float intensidadDirectionalEmergencia = 0.15f;

    [Header("Iluminación de Emergencia")]
    [SerializeField] List<Light> lucesRojasPorPiso = new List<Light>();
    [SerializeField] float intensidadRojaMaxima = 3.5f;
    [SerializeField] float velocidadParpadeo = 4f;

    [Header("Señalética (MAT_Senal_SG)")]
    [SerializeField] List<Renderer> senalesSalida = new List<Renderer>();
    [SerializeField] float velocidadPulsoSenalEmergencia = 3.5f;
    [SerializeField] float velocidadPulsoSenalBloqueada = 6f;

    [Header("Bloqueo Ruta Principal")]
    [SerializeField] GameObject bloqueoRutaPrincipal;
    [SerializeField] Renderer letreroSalidaPrincipal;
    [SerializeField] float tiempoParaBloqueo = 25f;

    static readonly int PropColorBase = Shader.PropertyToID("_ColorBase");
    static readonly int PropVelocidadPulso = Shader.PropertyToID("_VelocidadPulso");

    MaterialPropertyBlock bloquePropiedades;
    bool enEmergencia;
    Coroutine corrutinaBloqueo;

    void Awake()
    {
        bloquePropiedades = new MaterialPropertyBlock();

        foreach (Light luzRoja in lucesRojasPorPiso)
        {
            if (luzRoja != null)
            {
                luzRoja.color = Color.red;
                luzRoja.enabled = false;
            }
        }

        ActualizarTodasLasSenales(EstadoSenal.Normal);
    }

    void Update()
    {
        if (!enEmergencia) return;

        float pulso = 0.5f + 0.5f * Mathf.Sin(Time.time * velocidadParpadeo * Mathf.PI);
        float intensidad = pulso * intensidadRojaMaxima;

        foreach (Light luzRoja in lucesRojasPorPiso)
        {
            if (luzRoja != null)
            {
                luzRoja.intensity = intensidad;
            }
        }
    }

    public void ActivarAmbienteEmergencia()
    {
        enEmergencia = true;

        foreach (Light luzNormal in lucesNormales)
        {
            if (luzNormal != null) luzNormal.enabled = false;
        }

        if (directionalLight != null)
        {
            directionalLight.intensity = intensidadDirectionalEmergencia;
        }

        foreach (Light luzRoja in lucesRojasPorPiso)
        {
            if (luzRoja != null)
            {
                luzRoja.color = Color.red;
                luzRoja.enabled = true;
            }
        }

        ActualizarTodasLasSenales(EstadoSenal.Emergencia);

        if (bloqueoRutaPrincipal != null)
        {
            if (corrutinaBloqueo != null) StopCoroutine(corrutinaBloqueo);
            corrutinaBloqueo = StartCoroutine(RutinaActivarBloqueo());
        }
    }

    System.Collections.IEnumerator RutinaActivarBloqueo()
    {
        yield return new WaitForSeconds(tiempoParaBloqueo);

        if (GestorSimulacion.Instancia != null && GestorSimulacion.Instancia.EstadoActual != GestorSimulacion.EstadoSimulacion.Emergencia)
        {
            yield break;
        }

        if (bloqueoRutaPrincipal != null)
        {
            bloqueoRutaPrincipal.SetActive(true);
        }

        if (letreroSalidaPrincipal != null)
        {
            ActualizarSenal(letreroSalidaPrincipal, EstadoSenal.Bloqueada);
        }

        if (GestorSimulacion.Instancia != null)
        {
            GestorSimulacion.Instancia.MostrarAviso("¡Ruta principal bloqueada! Usa la salida de emergencia.", 4f);
        }
    }

    public void ActualizarTodasLasSenales(EstadoSenal estado)
    {
        foreach (Renderer rend in senalesSalida)
        {
            ActualizarSenal(rend, estado);
        }
    }

    public void ActualizarSenal(Renderer rend, EstadoSenal estado)
    {
        if (rend == null) return;
        if (bloquePropiedades == null) bloquePropiedades = new MaterialPropertyBlock();

        Color colorBase;
        float velocidad;

        switch (estado)
        {
            case EstadoSenal.Emergencia:
                colorBase = Color.green;
                velocidad = velocidadPulsoSenalEmergencia;
                break;
            case EstadoSenal.Bloqueada:
                colorBase = Color.red;
                velocidad = velocidadPulsoSenalBloqueada;
                break;
            default:
                colorBase = Color.green;
                velocidad = 0f;
                break;
        }

        rend.GetPropertyBlock(bloquePropiedades);
        bloquePropiedades.SetColor(PropColorBase, colorBase);
        bloquePropiedades.SetFloat(PropVelocidadPulso, velocidad);
        rend.SetPropertyBlock(bloquePropiedades);
    }
}
