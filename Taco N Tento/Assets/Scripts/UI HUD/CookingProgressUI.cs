using UnityEngine;
using UnityEngine.UI;

public class CookingProgressUI : MonoBehaviour
{
    [SerializeField] private IngredientInstance ingrediente;
    [SerializeField] private Canvas canvas;
    [SerializeField] private Image cookingFill; //barrita de cocinar
    [SerializeField] private Image burningFill; //barrita de quemar

    private Transform camara;

    private void Start()
    {
        camara = Camera.main.transform;
        canvas.enabled = false;
    }

    private void LateUpdate()
    {
        // revisamos si mostrar la barra
        canvas.enabled = ingrediente.RequiereCoccion() &&
    ingrediente.EstaEnComal();

        if (!canvas.enabled) return;

        // coccion
        cookingFill.fillAmount =
            ingrediente.ObtenerProgresoCoccion();

        cookingFill.color = cookingFill.fillAmount >= 1f
            ? Color.green : Color.yellow;

        //  quemado
        burningFill.fillAmount =
            ingrediente.ObtenerProgresoQuemado();

        // Para que la barra siempre apunte a la camara
        transform.rotation = camara.rotation;
    }
}
