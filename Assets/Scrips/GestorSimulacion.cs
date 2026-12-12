using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GestorSimulacion : MonoBehaviour
{
    public enum EstadoSimulacion
    {
        Inicio,
        Normal,
        Emergencia,
        Exito,
        Fracaso
    }

    public static GestorSimulacion Instancia { get; private set; }

    [Header("Configuración")]
    [SerializeField] float tiempoLimite = 150f;
    [SerializeField] int metaPersonas = 3;
    [SerializeField] bool iniciarEnNormalSiNoHayPanelInicio = true;

    [Header("Estado y Contadores")]
    public EstadoSimulacion EstadoActual = EstadoSimulacion.Inicio;
    public int personasSalvadas;
    public int atrapadosSalvados;
    public int fuegosApagados;
    public bool alarmaActivada;

    [Header("Eventos")]
    public UnityEvent OnIniciarEmergencia;

    [Header("Referencias")]
    [SerializeField] ControladorPrimeraPersona controladorJugador;
    [SerializeField] SaludJugador saludJugador;
    [SerializeField] GameObject panelInicio;
    [SerializeField] GameObject panelHUD;
    [SerializeField] GameObject panelFinal;
    [SerializeField] TextMeshProUGUI textoTiempo;
    [SerializeField] TextMeshProUGUI textoPersonas;
    [SerializeField] TextMeshProUGUI textoFuegos;
    [SerializeField] TextMeshProUGUI textoEstado;
    [SerializeField] TextMeshProUGUI textoObjetivos;
    [SerializeField] TextMeshProUGUI textoAviso;
    [SerializeField] TextMeshProUGUI textoResultadoFinal;
    [SerializeField] TextMeshProUGUI textoEstadisticasFinales;

    float tiempoRestante;
    float tiempoOcultarAviso;

    public bool AlarmaActivada => alarmaActivada;
    public float TiempoRestante => tiempoRestante;
    public int MetaPersonas => metaPersonas;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        tiempoRestante = tiempoLimite;
    }

    void Start()
    {
        if (panelFinal != null) panelFinal.SetActive(false);

        if (panelInicio == null && iniciarEnNormalSiNoHayPanelInicio)
        {
            ComenzarSimulacro();
        }
        else if (panelInicio != null)
        {
            EstadoActual = EstadoSimulacion.Inicio;
            panelInicio.SetActive(true);
            if (panelHUD != null) panelHUD.SetActive(false);
            if (controladorJugador != null) controladorJugador.PuedeMoverse = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        ActualizarHUD();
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

        if (EstadoActual == EstadoSimulacion.Emergencia)
        {
            tiempoRestante -= Time.deltaTime;
            if (tiempoRestante <= 0f)
            {
                tiempoRestante = 0f;
                ActualizarHUD();
                FinalizarSimulacion(false, "Se agotó el tiempo límite de evacuación.");
                return;
            }
            ActualizarHUD();
        }
        else if (EstadoActual == EstadoSimulacion.Exito || EstadoActual == EstadoSimulacion.Fracaso)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                ReiniciarSimulacion();
            }
        }
    }

    public void ComenzarSimulacro()
    {
        EstadoActual = EstadoSimulacion.Normal;
        tiempoRestante = tiempoLimite;
        if (panelInicio != null) panelInicio.SetActive(false);
        if (panelHUD != null) panelHUD.SetActive(true);
        if (panelFinal != null) panelFinal.SetActive(false);

        if (controladorJugador != null) controladorJugador.PuedeMoverse = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        ActualizarHUD();
    }

    public void IniciarEmergencia()
    {
        if (EstadoActual == EstadoSimulacion.Emergencia ||
            EstadoActual == EstadoSimulacion.Exito ||
            EstadoActual == EstadoSimulacion.Fracaso)
        {
            return;
        }

        EstadoActual = EstadoSimulacion.Emergencia;
        alarmaActivada = true;

        OnIniciarEmergencia?.Invoke();
        MostrarAviso("¡EMERGENCIA! Evacúa el edificio hacia la Zona Segura.", 4f);
        ActualizarHUD();
    }

    public void RegistrarPersonaSalvada(bool esAtrapado = false)
    {
        personasSalvadas++;
        if (esAtrapado) atrapadosSalvados++;
        MostrarAviso($"Persona evacuada ({personasSalvadas})", 2.5f);
        ActualizarHUD();
    }

    public void RegistrarFuegoApagado()
    {
        fuegosApagados++;
        MostrarAviso($"Foco de incendio extinguido ({fuegosApagados})", 2f);
        ActualizarHUD();
    }

    public void MostrarAviso(string mensaje, float duracion = 2.5f)
    {
        if (textoAviso == null) return;
        textoAviso.gameObject.SetActive(true);
        textoAviso.text = mensaje;
        tiempoOcultarAviso = duracion;
    }

    public void FinalizarSimulacion(bool exito, string motivo)
    {
        if (EstadoActual == EstadoSimulacion.Exito || EstadoActual == EstadoSimulacion.Fracaso)
        {
            return;
        }

        EstadoActual = exito ? EstadoSimulacion.Exito : EstadoSimulacion.Fracaso;

        if (controladorJugador != null)
        {
            controladorJugador.PuedeMoverse = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelFinal != null) panelFinal.SetActive(true);

        if (textoResultadoFinal != null)
        {
            textoResultadoFinal.text = exito ? "SIMULACRO COMPLETADO CON ÉXITO" : "SIMULACRO FALLIDO";
        }

        if (textoEstadisticasFinales != null)
        {
            float vidaFinal = saludJugador != null ? saludJugador.vidaActual : 0f;
            float tiempoUsado = Mathf.Max(0f, tiempoLimite - tiempoRestante);
            textoEstadisticasFinales.text =
                $"{motivo}\n\n" +
                $"Personas evacuadas: {personasSalvadas} (atrapados: {atrapadosSalvados}/{metaPersonas})\n" +
                $"Fuegos apagados: {fuegosApagados}\n" +
                $"Alarma activada: {(alarmaActivada ? "Sí" : "No")}\n" +
                $"Tiempo empleado: {tiempoUsado:F1} s (restante: {tiempoRestante:F1} s)\n" +
                $"Salud restante: {Mathf.CeilToInt(vidaFinal)}%\n\n" +
                "Presiona [R] para reiniciar";
        }

        ActualizarHUD();
    }

    public void ReiniciarSimulacion()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void ActualizarHUD()
    {
        if (textoTiempo != null)
        {
            int mins = Mathf.FloorToInt(tiempoRestante / 60f);
            int segs = Mathf.FloorToInt(tiempoRestante % 60f);
            textoTiempo.text = $"Tiempo: {mins:00}:{segs:00}";
        }

        if (textoPersonas != null)
        {
            textoPersonas.text = $"Evacuados: {personasSalvadas} (Atrapados: {atrapadosSalvados}/{metaPersonas})";
        }

        if (textoObjetivos != null)
        {
            string chkAlarma = alarmaActivada ? "[X]" : "[ ]";
            string chkAtrapados = atrapadosSalvados >= metaPersonas ? "[X]" : "[ ]";
            string chkEncuentro = EstadoActual == EstadoSimulacion.Exito ? "[X]" : "[ ]";
            textoObjetivos.text =
                "Objetivos:\n" +
                $"{chkAlarma} Activar alarma\n" +
                $"{chkAtrapados} Rescatar {metaPersonas} atrapados ({atrapadosSalvados}/{metaPersonas})\n" +
                $"{chkEncuentro} Llegar al punto de encuentro";
        }

        if (textoFuegos != null)
        {
            textoFuegos.text = $"Fuegos apagados: {fuegosApagados}";
        }

        if (textoEstado != null)
        {
            textoEstado.text = $"Estado: {EstadoActual}";
        }
    }
}
