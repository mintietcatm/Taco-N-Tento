using System.Collections.Generic;
using UnityEngine;

public class TacoAssembly : MonoBehaviour
{
    [SerializeField] private List<IngredientData> ingredientes = new List<IngredientData>();
    private List<GameObject> porcionesAgregadas = new List<GameObject>();
    //[SerializeField] private IngredientData ingredientePrueba;

    private TutorialManager tutorialManager;
    private OrderManager orderManager;

    private void Awake()
    {
        tutorialManager = FindFirstObjectByType<TutorialManager>();
        orderManager = FindFirstObjectByType<OrderManager>();
    }

    public void AgregarIngrediente(IngredientData ingrediente, GameObject porcion)
    {
        if (ingrediente == null || porcion == null)
        {
            return;
        }

        if (porcionesAgregadas.Contains(porcion))
        {
            return;
        }

        ingredientes.Add(ingrediente);
        porcionesAgregadas.Add(porcion);

        // Hacemos que la porcion sea hija de la tortilla
        porcion.transform.SetParent(transform, true);

        Debug.Log("Ingrediente agregado: " + ingrediente.ObtenerNombre());
        Debug.Log("Ingredientes en el taco: " + ingredientes.Count);

        RevisarTacoParaTutorial();
    }

    public void QuitarIngrediente(GameObject porcion)
    {
        int Indice = porcionesAgregadas.IndexOf(porcion);

        if (Indice == -1)
        {
            return;
        }

        ingredientes.RemoveAt(Indice);
        porcionesAgregadas.RemoveAt(Indice);

        RevisarTacoParaTutorial();
    }

    private void RevisarTacoParaTutorial()
    {
        if (tutorialManager == null || orderManager == null)
            return;

        if (tutorialManager.ObtenerEtapaActual() !=
            TutorialManager.EtapaTutorial.Armar)
            return;

        if (orderManager.TacoCoincideConPedido(this))
        {
            tutorialManager.RegistrarTacoArmado();
        }
    }

    public List<IngredientData> ObtenerIngredientes()
    {
        return new List<IngredientData>(ingredientes);
    }

    public IngredientData ObtenerBase()
    {
        return GetComponent<IngredientInstance>().ObtenerIngrediente();
    }

    public bool EstaBienPreparado()
    {
        IngredientInstance tortilla = GetComponent<IngredientInstance>();

        if (tortilla.ObtenerEstado() != EstadoIngrediente.Listo)
            return false;

        foreach (GameObject porcion in porcionesAgregadas)
        {
            IngredientInstance instancia = porcion.GetComponent<IngredientInstance>();

            if (instancia == null) return false;

            if (instancia.ObtenerIngrediente().ObtenerRequiereCoccion())
            {
                if (instancia.ObtenerEstado() != EstadoIngrediente.Listo)
                    return false;
            }
        }

        return true;
    }

    public void ActivarColisionesIngredientes(bool activar)
    {
        foreach (GameObject porcion in porcionesAgregadas)
        {
            Rigidbody rb = porcion.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.detectCollisions = activar;
            }
        }
    }

    public bool TieneIngredientes()
    {
        return ingredientes.Count > 0;
    }

    public Dictionary<IngredientData, int> ObtenerCantidadDeIngredientes()
    {
        Dictionary<IngredientData, int> cantidades =
            new Dictionary<IngredientData, int>();

        foreach (IngredientData ingrediente in ingredientes)
        {
            if (cantidades.ContainsKey(ingrediente))
            {
                cantidades[ingrediente]++;
            }
            else
            {
                cantidades.Add(ingrediente, 1);
            }
        }

        return cantidades;
    }

    public string ObtenerNombreTaco()
    {
        string nombreTaco = "Taco de " + ObtenerBase().ObtenerNombreCorto();

        List<string> contenido = new List<string>();

        foreach (var item in ObtenerCantidadDeIngredientes())
        {
            contenido.Add(item.Key.ObtenerNombreCorto() + " x" + item.Value);
        }

        return nombreTaco + " [" + string.Join(", ", contenido) + "]";
    }

    [ContextMenu("Comprobar taco")]
    private void ComprobarTaco()
    {
        Debug.Log("Base: " + ObtenerBase().ObtenerNombre());
        Debug.Log("Cantidad de ingredientes: " + ingredientes.Count);
        Debug.Log("Bien preparado: " + EstaBienPreparado());
    }
}