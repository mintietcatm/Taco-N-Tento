using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NuevaReceta", menuName = "TacoNTento/Receta de taco")]
public class TacoRecipeData : ScriptableObject
{
    [SerializeField] private string Nombre;
    [SerializeField] private IngredientData Tortilla;
    [SerializeField] private List<IngredientData> Ingredientes;
    [SerializeField] private float PrecioVenta;

    public string ObtenerNombre()
    {
        return Nombre;
    }

    public IngredientData ObtenerTortilla()
    {
        return Tortilla;
    }

    public List<IngredientData> ObtenerIngredientes()
    {
        return new List<IngredientData>(Ingredientes);
    }

    public float ObtenerPrecioVenta()
    {
        return PrecioVenta;
    }
}