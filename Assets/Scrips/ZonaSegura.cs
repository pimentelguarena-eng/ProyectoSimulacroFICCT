using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ZonaSegura : MonoBehaviour
{
    readonly HashSet<PersonaNPC> npcsEnZona = new HashSet<PersonaNPC>();

    void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        PersonaNPC npc = other.GetComponentInParent<PersonaNPC>();
        if (npc != null && !npcsEnZona.Contains(npc) && npc.PuedeCompletarRescate())
        {
            npcsEnZona.Add(npc);
            npc.MarcarEnZonaSegura();
            if (GestorSimulacion.Instancia != null)
            {
                GestorSimulacion.Instancia.RegistrarPersonaSalvada(npc.tipoNPC == PersonaNPC.TipoNPC.Atrapado);
            }
            return;
        }

        ControladorPrimeraPersona jugador = other.GetComponentInParent<ControladorPrimeraPersona>();
        if (jugador != null && GestorSimulacion.Instancia != null &&
            GestorSimulacion.Instancia.EstadoActual == GestorSimulacion.EstadoSimulacion.Emergencia)
        {
            GestorSimulacion.Instancia.FinalizarSimulacion(true, "Llegaste a la Zona Segura durante la emergencia.");
        }
    }
}
