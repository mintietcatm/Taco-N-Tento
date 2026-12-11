using UnityEngine;

public class IngredientPortioner : MonoBehaviour
{
    [SerializeField] private IngredientInventory inventario;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    public bool Porcionar(ProductData producto)
    {
        if (inventario == null || producto == null)
        {
            return false;
        }

        IngredientData ingredienteResultado = producto.ObtenerIngredienteResultado();
        int cantidad = producto.ObtenerCantidadProducida();

        if (ingredienteResultado == null || cantidad <= 0)
        {
            return false;
        }

        inventario.AgregarIngredientes(ingredienteResultado, cantidad);

        Debug.Log("cantidad guardada en inventario: " + inventario.ObtenerCantidad(ingredienteResultado));

        // Buscamos el tutorial si no tenemos la referencia asignada
        if (tutorialManager == null)
        {
            tutorialManager = FindFirstObjectByType<TutorialManager>();
        }

        // Notificamos al tutorial que preparamos el ingrediente
        if (tutorialManager != null)
        {
            Debug.Log("preparando: " + ingredienteResultado.ObtenerNombre());

            tutorialManager.RegistrarPreparacion(ingredienteResultado);
        }
        else
        {
            Debug.LogWarning("no se encontro TutorialManager");
        }

        return true;
    }
}