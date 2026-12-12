using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZonaHumo : MonoBehaviour
{
    [SerializeField] float danoDePie = 14f;
    [SerializeField] float danoAgachado = 3.5f;
    [SerializeField] float exposicionDePie = 35f;
    [SerializeField] float exposicionAgachado = 10f;

    void Reset()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null) col.isTrigger = true;
    }

    void Awake()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerStay(Collider other)
    {
        SaludJugador salud = other.GetComponentInParent<SaludJugador>();
        if (salud == null) return;

        ControladorPrimeraPersona controlador = other.GetComponentInParent<ControladorPrimeraPersona>();
        bool agachado = controlador != null && controlador.EstaAgachado;

        float dano = agachado ? danoAgachado : danoDePie;
        float exposicion = agachado ? exposicionAgachado : exposicionDePie;

        salud.RegistrarExposicionHumo(exposicion * Time.deltaTime);
        salud.RecibirDano(dano * Time.deltaTime, true);
    }
}
