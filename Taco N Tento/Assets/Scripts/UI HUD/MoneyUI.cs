using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MoneyManager moneyManager;
    [SerializeField] private TextMeshProUGUI dineroTxt;

    private void OnEnable()
    {
        moneyManager.DineroActualizado += ActualizarDinero;
        ActualizarDinero();
    }

    private void Start()
    {
        ActualizarDinero();
    }

    private void OnDisable()
    {
        moneyManager.DineroActualizado -= ActualizarDinero;
    }

    private void ActualizarDinero()
    {
        dineroTxt.text = "$" + moneyManager.ObtenerDineroActual().ToString("F2"); //tostring f2 es para que salgan 2 decimales

    }
}
