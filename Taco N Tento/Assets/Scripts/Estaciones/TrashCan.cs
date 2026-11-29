using UnityEngine;

public class TrashCan : MonoBehaviour
{
    public bool PuedeDesechar(GameObject objeto)
    {
        return objeto.GetComponent<IngredientInstance>() != null;
    }

    public void DesecharObjeto(GameObject objeto)
    {
        if (!PuedeDesechar(objeto)) return;

        Debug.Log("se tiro:" + objeto.name);

        Destroy(objeto);
    }
}