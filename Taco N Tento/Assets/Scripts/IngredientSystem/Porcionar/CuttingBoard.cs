using UnityEngine;

public class CuttingBoard : MonoBehaviour
{
    [SerializeField] private IngredientInventory inventario; //almacena las porciones 
    [SerializeField] private ProductInstance productoActual; //almacena que producto estamos cortando
    [SerializeField] private InventoryNotificationUI notificacionUI; //ui de notificacion

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    public bool ColocarProducto(ProductInstance producto)
    {
        if (productoActual != null || producto == null)
        {
            return false;
        }

        productoActual = producto;
        return true;
    }

    public bool EstaDisponible()
    {
        if (productoActual == null)
        {
            return true;
        }
        return false;
    }

    public void RetirarProducto()
    {
        productoActual = null;
    }

    public bool Cortar()
    {
        if (productoActual == null)
        {
            return false;
        }
        ProductData datosProducto = productoActual.ObtenerProducto();

        if (datosProducto == null)
        {
            return false;
        }

        IngredientData ingredienteResultado = datosProducto.ObtenerIngredienteResultado();

        if (ingredienteResultado == null || inventario == null)
        {
            return false;
        }

        int porcionesRestantes = productoActual.ObtenerCantidadRestante();
        if (porcionesRestantes < 2)
        {
            return false;
        }

        int porcionesACortar = 1;

        if (porcionesRestantes == 2)
        {
            porcionesACortar = 2;
        }

        if (!productoActual.RetirarPorciones(porcionesACortar))
        {
            return false;
        }

        inventario.AgregarIngredientes(ingredienteResultado, porcionesACortar);
        // Notificamos al tutorial que cortamos un ingrediente
        if (tutorialManager == null)
        {
            tutorialManager = FindFirstObjectByType<TutorialManager>();
        }

        if (tutorialManager != null)
        {
            tutorialManager.RegistrarPreparacion(ingredienteResultado);
        }

        // mostramos las porciones agregadas al inventario en el ui
        if (notificacionUI != null)
        {
            notificacionUI.MostrarNotificacion(
                datosProducto.ObtenerNombre() + " cortado\n" +
                "+" + porcionesACortar + " " +
                ingredienteResultado.ObtenerNombre() +
                " al inventario");
        }

        //test. borrar cuando funcione el inventario

        Debug.Log("Porciones en el inventario: " + inventario.ObtenerCantidad(ingredienteResultado));
        Debug.Log("Porciones que quedan: " + productoActual.ObtenerCantidadRestante());

        if (productoActual.ObtenerCantidadRestante() <= 0)
        {
            Destroy(productoActual.gameObject);
            RetirarProducto();
        }

        return true;

    }





    [ContextMenu("ProbarCortar")]
    private void ProbarCortar()
    {
        Cortar();
    }


    
    }


