using System.Collections.Generic;
using UnityEngine;

public class TacoRecepieData : MonoBehaviour
{
    [CreateAssetMenu(fileName = "NuevaReceta", menuName = "TacoNTento/Receta de taco")]
    public class TacoRecipeData : ScriptableObject
    {
        [SerializeField] private string Nombre;
        [SerializeField] private IngredientData Tortilla;
        [SerializeField] private List<IngredientData> Ingredientes;
        [SerializeField] private float PrecioVenta;
    }

    

}
