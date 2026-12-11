using UnityEngine;

public class IngredientContainer : MonoBehaviour
{
    [SerializeField] private IngredientData ingredienteActual; //guarda que ingrediente esta almacenado en el recipiente
    [SerializeField] private int capacidadMaxima = 20;
    [SerializeField] private int cantidadActual = 0;

    [SerializeField] private IngredientInventory inventario;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    //bool para checar si el contenedor puede recibir un ingrediente
    public bool PuedeRecibirIngrediente(IngredientData ingrediente)
    {
        if (ingrediente == null) return false;

        if (cantidadActual >= capacidadMaxima) return false;

        if (cantidadActual == 0) return true;

        return ingredienteActual == ingrediente;
    }

    public int ObtenerCantidadActual()
    {
        return cantidadActual;
    }

    public int ObtenerCapacidadMaxima()
    {
        return capacidadMaxima;
    }

    public bool AgregarPorcion(IngredientData ingrediente)
    {
        if (!PuedeRecibirIngrediente(ingrediente)) return false;

        ingredienteActual = ingrediente;
        cantidadActual++;

        return true;
    }

    public IngredientData ObtenerIngredienteActual()
    {
        return ingredienteActual;
    }

    public bool RetirarPorcion()
    {
        if (cantidadActual <= 0)
        {
            return false;
        }

        cantidadActual--;

        if (cantidadActual == 0)
        {
            ingredienteActual = null;
        }

        return true;
    }

    public bool RellenarRecipiente(IngredientData ingrediente)
    {
        if (inventario == null) return false; //si no existen las referencias

        if (!PuedeRecibirIngrediente(ingrediente)) return false;

        int espacioDisponible = capacidadMaxima - cantidadActual; //self explanatory xd

        int cantidadInventario = inventario.ObtenerCantidad(ingrediente); //revisamos cuantos ingredientes hay en el inventario

        int cantidadATransferir = Mathf.Min(espacioDisponible, cantidadInventario); //mathf.min es para elegir la cantidad menor entre las dos

        if (cantidadATransferir <= 0) return false;//si es menor o igual a 0 pues no se transfiere nada

        if (inventario.RetirarIngredientes(ingrediente, cantidadATransferir))
        {
            ingredienteActual = ingrediente;
            cantidadActual += cantidadATransferir;

            // Notificamos al tutorial que rellenamos el recipiente
            if (tutorialManager != null)
            {
                tutorialManager.RegistrarAbastecimiento(ingrediente);
            }

            return true;
        }

        return false;
    }

    public GameObject ExtraerPorcion()
    {
        if (ingredienteActual == null) return null;

        GameObject prefab = ingredienteActual.ObtenerModelo();

        if (prefab == null) return null;

        if (!RetirarPorcion()) return null;

        GameObject porcion = Instantiate(prefab);

        return porcion;
    }

    //PRUEBA. BORRAR DESPUES
    [ContextMenu("Probar agregar porcion")]
    private void ProbarAgregarPorcion()
    {
        bool resultado = AgregarPorcion(ingredienteActual);
        Debug.Log($"bool: {resultado}. Cantidad: {cantidadActual}");
    }

    [ContextMenu("Probar quitar porcion")]
    private void ProbarQuitarPorcion()
    {
        bool resultado = RetirarPorcion();
        Debug.Log($"bool: {resultado}. Cantidad: {cantidadActual}");
    }
}