using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    [SerializeField] private TacoManager tacoManager;
    [SerializeField] private TacoRecipeData pedidoActual;
    [SerializeField] private List<TacoRecipeData> recetasDisponibles;
    [SerializeField] private float dineroActual = 0;

    // Interfaz de pedidos PLACEHOLDER!!!!! El final NO va a estar en UI, estara en un lugar fisico
    [SerializeField] private TextMeshProUGUI pedidoActualTxt;
    [SerializeField] private TextMeshProUGUI dineroActualTxt;
    [SerializeField] private TextMeshProUGUI resultadoPedidoTxt;
    private Coroutine rutinaMensaje;

    private void Start()
    {
        resultadoPedidoTxt.text = "";
        GenerarPedido();
    }

    private void GenerarPedido()
    {
        if (recetasDisponibles.Count == 0)
            return;

        int indice = Random.Range(0, recetasDisponibles.Count);

        pedidoActual = recetasDisponibles[indice];

        Debug.Log("Nuevo pedido: " + pedidoActual.ObtenerNombre());
        ActualizarHUD();
    }

    //Borrar esto cuando este el lugar fisico
    private void ActualizarHUD()
    {
        if (pedidoActual != null)
        {
            pedidoActualTxt.text = "Pedido actual: " +
                pedidoActual.ObtenerNombre();
        }

        dineroActualTxt.text = "$" + dineroActual.ToString("F2");
    }

    private void MostrarResultado(string mensaje, Color color)
    {
        // Cancelamos el contador anterior si existe
        if (rutinaMensaje != null)
        {
            StopCoroutine(rutinaMensaje);
        }

        resultadoPedidoTxt.text = mensaje;
        resultadoPedidoTxt.color = color;

        rutinaMensaje = StartCoroutine(OcultarResultado());
    }

    private IEnumerator OcultarResultado()
    {
        yield return new WaitForSeconds(5f);

        resultadoPedidoTxt.text = "";
        rutinaMensaje = null;
    }
    //

    public bool EntregarPedido(TacoAssembly taco) //procesar el pedido del taco 
    {
        if (pedidoActual == null || taco == null)
            return false;

        if (tacoManager.ValidarTaco(taco, pedidoActual, out string motivo))
        {
            Debug.Log("Pedido correcto!");
            dineroActual += pedidoActual.ObtenerPrecioVenta();

            //placeholder
            MostrarResultado(
      "¡Pedido correcto! +$" + pedidoActual.ObtenerPrecioVenta(),
      Color.green);

            //

            Debug.Log("Dinero total: $" + dineroActual);

            Debug.Log("Ganaste $" + pedidoActual.ObtenerPrecioVenta());

            Destroy(taco.gameObject);
            GenerarPedido();

            return true;
        }

        Debug.Log("Pedido incorrecto!");

        //plahecolder
        MostrarResultado("¡Pedido incorrecto!\n" + motivo, Color.red);
        //

        return false;
    }
}
