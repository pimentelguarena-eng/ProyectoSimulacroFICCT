using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PropagacionIncendio : MonoBehaviour
{
    [Header("Focos Iniciales y Nuevos")]
    [SerializeField] List<FuegoControlador> focosActivos = new List<FuegoControlador>();
    [SerializeField] List<FuegoControlador> focosPasilloPiso1 = new List<FuegoControlador>();
    [SerializeField] List<FuegoControlador> focosPasilloPiso2 = new List<FuegoControlador>();

    [Header("Parámetros de Propagación")]
    [SerializeField] float intervaloPropagacion = 12f;
    [SerializeField] float multiplicadorEscala = 1.15f;
    [SerializeField] float escalaMaxima = 2.2f;

    Coroutine corrutinaPropagacion;
    int indicePiso1;
    int indicePiso2;

    public void IniciarPropagacion()
    {
        if (corrutinaPropagacion != null)
        {
            StopCoroutine(corrutinaPropagacion);
        }
        corrutinaPropagacion = StartCoroutine(RutinaPropagacion());
    }

    public void DetenerPropagacion()
    {
        if (corrutinaPropagacion != null)
        {
            StopCoroutine(corrutinaPropagacion);
            corrutinaPropagacion = null;
        }
    }

    IEnumerator RutinaPropagacion()
    {
        while (GestorSimulacion.Instancia == null || GestorSimulacion.Instancia.EstadoActual == GestorSimulacion.EstadoSimulacion.Emergencia)
        {
            yield return new WaitForSeconds(intervaloPropagacion);

            if (GestorSimulacion.Instancia != null && GestorSimulacion.Instancia.EstadoActual != GestorSimulacion.EstadoSimulacion.Emergencia)
            {
                yield break;
            }

            foreach (FuegoControlador foco in focosActivos)
            {
                if (foco != null && foco.gameObject.activeInHierarchy)
                {
                    foco.EscalarFuego(multiplicadorEscala, escalaMaxima);
                }
            }

            EncenderSiguienteFoco(focosPasilloPiso1, ref indicePiso1);
            EncenderSiguienteFoco(focosPasilloPiso2, ref indicePiso2);
        }
    }

    void EncenderSiguienteFoco(List<FuegoControlador> lista, ref int indice)
    {
        if (lista == null || indice >= lista.Count) return;

        FuegoControlador siguiente = lista[indice];
        indice++;

        if (siguiente != null)
        {
            siguiente.Encender();
            if (!focosActivos.Contains(siguiente))
            {
                focosActivos.Add(siguiente);
            }
        }
    }
}
