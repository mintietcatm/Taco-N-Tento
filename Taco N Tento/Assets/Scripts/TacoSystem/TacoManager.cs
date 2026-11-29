using System.Collections.Generic;
using UnityEngine;

public class TacoManager : MonoBehaviour
{
    public bool ValidarTaco(TacoAssembly taco, TacoRecipeData receta,
     out string motivo)
    {
        motivo = "";

        if (taco == null || receta == null)
        {
            motivo = "Pedido no valido";
            return false;
        }

        //revisamos el tipo de tortilla
        if (taco.ObtenerBase() != receta.ObtenerTortilla())
        {
            motivo = "Tipo de tortilla incorrecto";
            return false;
        }

        //revisamos que no este crudo
        if (!taco.EstaBienPreparado())
        {
            motivo = "Hay ingredientes crudos o quemados";
            return false;
        }

        List<IngredientData> ingredientesSolicitados =
            receta.ObtenerIngredientes();

        List<IngredientData> ingredientesPreparados =
            taco.ObtenerIngredientes();

        // Revisamos que tengan la misma cantidad de ingredientes
        if (ingredientesPreparados.Count < ingredientesSolicitados.Count)
        {
            motivo = "Faltan ingredientes";
            return false;
        }

        if (ingredientesPreparados.Count > ingredientesSolicitados.Count)
        {
            motivo = "Sobran ingredientes";
            return false;
        }

        // commparamos los ingredientes uno por uno
        foreach (IngredientData ingrediente in ingredientesSolicitados)
        {
            if (!ingredientesPreparados.Remove(ingrediente))
            {
                motivo = "Ingredientes incorrectos";
                return false;
            }
        }

        return true;
    }


}
