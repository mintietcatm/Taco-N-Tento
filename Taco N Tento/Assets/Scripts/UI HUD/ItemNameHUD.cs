using TMPro;
using UnityEngine;

public class ItemNameHUD : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI ItemNameTxt;
    [SerializeField] private TextMeshProUGUI InteractionHint;
    [SerializeField] private RaycastDetector raycastDetector;
    [SerializeField] private PickupObject pickupObject; //de PickupObject sacamos el placement state. Aqui referencio el componente para poder mandar a llamar el metodo
    [SerializeField] private DeliveryZone zonaDeDescarga; //para interactuar con la caja


    public void Start()
    {
        ItemNameTxt.text = "ItemNameHud not working. check references in game manager";

    }

    private void Update()
    {
        if (pickupObject.IsPlacing()) // este metodo revisa si estamos en Placing y quita el texto del UI para que no estorbe
        {
            ItemNameTxt.text = "";
            InteractionHint.text = "";
            return;
        }

        if (raycastDetector.Hit()) //el raycast golpeo algo
        {
            RaycastHit hit = raycastDetector.GetHit(); // que golpeo

            if (hit.collider.CompareTag("Interactuable")) // tiene el tag de interactuable
            {
                // si estamos apuntando a una caja
                DeliveryBox caja = hit.collider.GetComponentInParent<DeliveryBox>();

                if (caja != null)
                {
                    ItemNameTxt.text = "Caja de productos";

                    if (zonaDeDescarga != null &&
                        zonaDeDescarga.CajaDentroDelCarrito(caja))
                    {
                        InteractionHint.text = "[Click Izq] Recoger\n[E] Descargar productos";
                    }
                    else
                    {
                        InteractionHint.text = "[Click Izq] Recoger\nLleva la caja al carrito";
                    }

                    return;
                }

                // Revisamos si estamos apuntando a un dispensador
                DispensadorDePorciones dispensador =
                    hit.collider.GetComponent<DispensadorDePorciones>();

                if (dispensador != null)
                {
                    InteractableData datos =
                        hit.collider.GetComponent<InteractableData>();

                    ItemNameTxt.text = datos != null
                        ? datos.ObtenerNombre()
                        : "Dispensador";

                    InteractionHint.text =
                        "[Click Izq] Extraer porcion\n[Click Der] Recoger paquete";

                    return;
                }

                CuttingBoard tabla = hit.collider.GetComponent<CuttingBoard>();

                if (tabla != null)
                {
                    ItemNameTxt.text = "Tabla de Cortar";

                    if (tabla.EstaDisponible())
                    {
                        InteractionHint.text = "[Click Izq] Recoger";
                    }
                    else
                    {
                        InteractionHint.text = "Tabla ocupada";
                    }

                    return;
                }

                InteractableData datosInteractuables = hit.collider.gameObject.GetComponent<InteractableData>();

                // Revisamos si estamos apuntando a un taco armado
                TacoAssembly taco = hit.collider.GetComponentInParent<TacoAssembly>();

                if (taco != null && taco.TieneIngredientes())
                {
                    ItemNameTxt.text = taco.ObtenerNombreTaco();
                    InteractionHint.text = "[Click Izq] Interactuar";

                    return;
                }

                if (datosInteractuables != null)
                {
                    ItemNameTxt.text = datosInteractuables.ObtenerNombre();
                    InteractionHint.text = "[Click Izq] Interactuar";
                }
                else
                {
                    ItemNameTxt.text = "";
                    InteractionHint.text = "";
                }
            }
            else //si no tiene interactuable se borra el texto
            {
                ItemNameTxt.text = "";
                InteractionHint.text = "";
            }
        }

        else // si no golpea nada no ponemos nada en el ui
        {
            ItemNameTxt.text = "";
            InteractionHint.text = "";
        }

    }

    public void DisplayItemName(string itemName)
    {

    }

}
