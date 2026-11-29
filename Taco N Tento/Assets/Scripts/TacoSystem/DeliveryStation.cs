using UnityEngine;

public class DeliveryStation : MonoBehaviour
{
    [SerializeField] private OrderManager orderManager;

    public void EntregarTaco(TacoAssembly taco)
    {
        orderManager.EntregarPedido(taco);
    }
}