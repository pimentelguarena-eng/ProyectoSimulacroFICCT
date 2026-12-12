using UnityEngine;

public interface IInteractuable
{
    string ObtenerTextoIndicacion();
    bool PuedeInteractuar();
    void Interactuar(GameObject jugador);
}
