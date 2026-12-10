using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private float dineroInicial = 500f;

    private float dineroActual;
    public event Action DineroActualizado;  //evento pa avisar cuando cambia el dinero

    private void Awake()
    {
        dineroActual = dineroInicial; //ponemos la cantidad de dinero actual
    }

    public float ObtenerDineroActual()
    {
        return dineroActual;
    }
    public bool PuedePagar(float cantidad) //checamos si hay dinero suficiente
    {
        if (cantidad <= 0)
        {
            return false;
        }

        return dineroActual >= cantidad;
    }
    public bool RetirarDinero(float cantidad) //quitamos el dinero al comprar algo
    {
        if (!PuedePagar(cantidad))
        {
            return false;
        }

        dineroActual -= cantidad;

        DineroActualizado?.Invoke();

        return true;
    }
    public void AgregarDinero(float cantidad)
    {
        if (cantidad <= 0)
        {
            return;
        }

        dineroActual += cantidad;

        DineroActualizado?.Invoke();
    }

    #region borrar despues

    [ContextMenu("Probar Compra")]
    private void ProbarCompra()
    {
        bool compraExitosa = RetirarDinero(100f);

        Debug.Log("Compra exitosa: " + compraExitosa);
        Debug.Log("Dinero actual: $" + dineroActual);
    }

    [ContextMenu("Probar Venta")]
    private void ProbarVenta()
    {
        AgregarDinero(25f);

        Debug.Log("Dinero actual: $" + dineroActual);
    }

    #endregion
}