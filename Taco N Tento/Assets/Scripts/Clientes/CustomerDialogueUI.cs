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

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    private Customer clienteActual;
    private bool mostrandoResultado = false;
    private bool pedidoCorrecto = false;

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

        // Si estamos mostrando la respuesta del cliente
        if (mostrandoResultado)
        {
            bool finalizarTutorial = pedidoCorrecto;

            // Si el pedido fue correcto, el cliente se retira
            if (pedidoCorrecto)
            {
                clienteActual.Retirarse();
            }

            mostrandoResultado = false;
            pedidoCorrecto = false;

            CerrarDialogo();

            // Finalizamos el tutorial despues de cerrar el dialogo
            if (finalizarTutorial && tutorialManager != null)
            {
                tutorialManager.RegistrarPedidoCompletado();
            }

            return;
        }

        // Solamente aceptamos el pedido una vez
        if (!clienteActual.PedidoAceptado())
        {
            if (!orderManager.AceptarPedido(clienteActual))
                return;

            clienteActual.AceptarPedido();

            if (tutorialManager != null)
            {
                tutorialManager.RegistrarPedidoAceptado();
            }
        }

        CerrarDialogo();
    }

    public void CerrarDialogo()
    {
        panelDialogo.SetActive(false);

        DesbloquearControles();

        clienteActual = null;
    }

    public void MostrarResultado(Customer cliente, string respuesta, bool correcto)
    {
        clienteActual = cliente;

        mostrandoResultado = true;
        pedidoCorrecto = correcto;

        nombreClienteTxt.text = cliente.ObtenerNombre();
        dialogoTxt.text = respuesta;
        textoBoton.text = "Continuar";

        BloquearControles();

        panelDialogo.SetActive(true);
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