using TMPro;
using UnityEngine;

public class CustomerDialogueUI : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private TextMeshProUGUI nombreClienteTxt;
    [SerializeField] private TextMeshProUGUI dialogoTxt;
    [SerializeField] private TextMeshProUGUI textoBoton;

    [Header("Controles del jugador")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HeadbobSystem headbobSystem;
    [SerializeField] private PickupObject pickupObject;

    [Header("HUD")]
    [SerializeField] private GameObject hud;
    //[SerializeField] private GameObject containerHud;

    [Header("Pedidos")]
    [SerializeField] private OrderManager orderManager;

    private Customer clienteActual;

    private void Start()
    {
        panelDialogo.SetActive(false);
    }

    public void MostrarDialogo(Customer cliente)
    {
        clienteActual = cliente;

        nombreClienteTxt.text = cliente.ObtenerNombre();
        dialogoTxt.text = cliente.ObtenerDialogo();

        if (cliente.PedidoAceptado())
        {
            textoBoton.text = "Cerrar";
        }
        else
        {
            textoBoton.text = "Aceptar pedido";
        }

        BloquearControles();

        panelDialogo.SetActive(true);
    }

    public void AceptarOCerrar()
    {
        if (clienteActual == null)
            return;

        // Solamente aceptamos el pedido una vez
        if (!clienteActual.PedidoAceptado())
        {
            if (!orderManager.AceptarPedido(clienteActual))
                return;

            clienteActual.AceptarPedido();
        }

        CerrarDialogo();
    }

    public void CerrarDialogo()
    {
        panelDialogo.SetActive(false);

        DesbloquearControles();

        clienteActual = null;
    }

    #region Controles del jugador

    private void BloquearControles()
    {
        playerController.enabled = false;
        headbobSystem.enabled = false;
        pickupObject.enabled = false;

        hud.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void DesbloquearControles()
    {
        playerController.enabled = true;
        headbobSystem.enabled = true;
        pickupObject.enabled = true;

        hud.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    #endregion
}