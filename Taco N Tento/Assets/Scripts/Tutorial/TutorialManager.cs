using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TutorialManager : MonoBehaviour
{
    public enum EtapaTutorial
    {
        Bienvenida,
        Comprar,
        Recibir,
        Almacenar,
        Retirar,
        Preparar,
        Abastecer,
        Cocinar,
        Atender,
        Armar,
        Entregar,
        Finalizado
    }

    [Header("Estado del tutorial")]
    [SerializeField] private EtapaTutorial etapaActual;

    [Header("Referencias UI")]
    [SerializeField] private TextMeshProUGUI instruccionTxt;
    [SerializeField] private GameObject panelTutorial;

    [Header("Referencias de la escena")]
    [SerializeField] private GameObject cliente;

    [Header("Productos necesarios para el tutorial")]
    [SerializeField] private List<ProductData> productosNecesarios;

    private List<ProductData> productosComprados =
        new List<ProductData>();

    private List<ProductData> productosRecibidos =
        new List<ProductData>();

    private List<ProductData> productosAlmacenados =
        new List<ProductData>();

    [Header("Ingredientes necesarios")]
    [SerializeField] private List<IngredientData> ingredientesNecesarios;

    private List<ProductData> productosRetirados =
        new List<ProductData>();

    private List<IngredientData> ingredientesPreparados =
        new List<IngredientData>();

    private List<IngredientData> ingredientesAbastecidos =
        new List<IngredientData>();

    [Header("Ingredientes para cocinar")]
    [SerializeField] private IngredientData porcionRes;
    [SerializeField] private IngredientData tortillaMaiz;
    [SerializeField] private IngredientData tortillaHarina;

    private bool carneCocinada = false;
    private bool tortillaCalentada = false;

    [Header("Finalizacion del tutorial")]
    [SerializeField] private GameObject botonReiniciar;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HeadbobSystem headbobSystem;
    [SerializeField] private PickupObject pickupObject;

    private void Start()
    {
        botonReiniciar.SetActive(false);
        etapaActual = EtapaTutorial.Bienvenida;

        // El cliente no spawne hasta que el jugador este listo
        cliente.SetActive(false);

        panelTutorial.SetActive(true);

        ActualizarInstruccion();
    }

    private void Update()
    {
        // Permitimos reiniciar el tutorial
        if (Keyboard.current != null &&
            Keyboard.current.f5Key.wasPressedThisFrame)
        {
            ReiniciarTutorial();
        }
    }

    public void CompletarEtapa(EtapaTutorial etapa)
    {
        // solo se avanza si se completa la etapa que estamos haciendo
        if (etapaActual != etapa)
            return;

        if (etapaActual == EtapaTutorial.Finalizado)
            return;

        etapaActual = (EtapaTutorial)((int)etapaActual + 1);

        ActualizarInstruccion();

        Debug.Log("etapa: " + etapaActual);
        RevisarProgreso();
    }

    //casos
    private void ActualizarInstruccion()
    {
        switch (etapaActual)
        {
            case EtapaTutorial.Bienvenida:

                instruccionTxt.text =
                    "¡Bienvenido a TacoNTento!\n" +
                    "Usa WASD para moverte y el mouse para mirar.\n" +
                    "Acercate a la tablet e interactua con ella.";

                break;

            case EtapaTutorial.Comprar:

                instruccionTxt.text =
                    "Compra los siguientes productos en la tablet:\n" +
                    ObtenerProductosPendientes(productosComprados);

                break;

            case EtapaTutorial.Recibir:

                instruccionTxt.text =
                    "Tu mercancía ha llegado.\n" +
                    "Interactúa con la camioneta para recibirla.";

                break;

            case EtapaTutorial.Almacenar:

                instruccionTxt.text =
                    "Lleva la caja al puesto y presiona E para descargarla.";

                break;

            case EtapaTutorial.Retirar:

                instruccionTxt.text =
                    "Abre el inventario de la tablet y retira:\n" +
                    ObtenerProductosPendientes(productosRetirados);

                break;

            case EtapaTutorial.Preparar:

                instruccionTxt.text =
                    "Coloca la carne en la tabla de cortar.\n" +
                    "Utiliza el cuchillo para porcionarla.";

                break;

            case EtapaTutorial.Abastecer:

                instruccionTxt.text =
                    "Las porciones se guardaron en el inventario.\n" +
                    "Utiliza la tablet para rellenar un recipiente con carne.";

                break;

            case EtapaTutorial.Cocinar:

                instruccionTxt.text =
                    "Extrae una porcion de carne y una tortilla.\n" +
                    "Colocalas en el comal y retiralas antes de que se quemen.\n" +
                    (carneCocinada ? "[X]" : "[ ]") + " Cocinar carne\n" +
                    (tortillaCalentada ? "[X]" : "[ ]") + " Calentar tortilla";

                break;

            case EtapaTutorial.Atender:

                instruccionTxt.text =
                    "¡Ha llegado tu primer cliente!\n" +
                    "Interactua con el para conocer su pedido.";

                cliente.SetActive(true);

                break;

            case EtapaTutorial.Armar:

                instruccionTxt.text =
                    "Prepara el taco utilizando los ingredientes solicitados.\n" +
                    "Recuerda cocinar la carne y utilizar la tortilla correcta.";

                break;

            case EtapaTutorial.Entregar:

                instruccionTxt.text =
                    "Coloca el taco en la estación de entrega.\n" +
                    "Si el pedido es incorrecto, puedes intentarlo nuevamente.";

                break;

            case EtapaTutorial.Finalizado:

                instruccionTxt.text =
                    "¡Felicidades!\n" +
                    "Has completado tu primera venta en TacoNTento.";

                botonReiniciar.SetActive(true);

                // Bloqueamos los controles del jugador
                playerController.enabled = false;
                headbobSystem.enabled = false;
                pickupObject.enabled = false;

                // Liberamos el cursor para usar el boton
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                break;
        }
    }

    public void ReiniciarTutorial()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public EtapaTutorial ObtenerEtapaActual()
    {
        return etapaActual;
    }

    // temporal para probar el tutorial
    [ContextMenu("Avanzar etapa")]
    private void ProbarSiguienteEtapa()
    {
        CompletarEtapa(etapaActual);
    }

    //registrar las cosas para el tutorial
    public void RegistrarCompra(ProductData producto)
    {
        productosComprados.Add(producto);

        RevisarProgreso();
    }

    public void RegistrarRecepcion(List<ProductData> productos)
    {
        productosRecibidos.AddRange(productos);

        RevisarProgreso();
    }

    public void RegistrarAlmacenamiento(ProductData producto)
    {
        productosAlmacenados.Add(producto);

        RevisarProgreso();
    }

    private bool TieneProductosNecesarios(List<ProductData> productos)
    {
        if (productosNecesarios == null || productosNecesarios.Count == 0)
            return false;

        // se crea una copia para no modificar la lista original
        List<ProductData> copia = new List<ProductData>(productos);

        foreach (ProductData necesario in productosNecesarios)
        {
            if (!copia.Remove(necesario))
                return false;
        }

        return true;
    }

    // Mostramos los productos que todavia faltan
    private string ObtenerProductosPendientes(List<ProductData> productos)
    {
        List<ProductData> copia = new List<ProductData>(productos);
        List<string> nombres = new List<string>();

        foreach (ProductData necesario in productosNecesarios)
        {
            if (necesario == null)
                continue;

            if (copia.Remove(necesario))
            {
                nombres.Add("[X] " + necesario.ObtenerNombre());
            }
            else
            {
                nombres.Add("[ ] " + necesario.ObtenerNombre());
            }
        }

        return string.Join("\n", nombres);
    }

    private void RevisarProgreso()
    {
        switch (etapaActual)
        {
            case EtapaTutorial.Comprar:

                if (TieneProductosNecesarios(productosComprados))
                    CompletarEtapa(EtapaTutorial.Comprar);

                break;

            case EtapaTutorial.Recibir:

                if (TieneProductosNecesarios(productosRecibidos))
                    CompletarEtapa(EtapaTutorial.Recibir);

                break;

            case EtapaTutorial.Almacenar:

                if (TieneProductosNecesarios(productosAlmacenados))
                    CompletarEtapa(EtapaTutorial.Almacenar);

                break;

            case EtapaTutorial.Retirar:

                if (TieneProductosNecesarios(productosRetirados))
                    CompletarEtapa(EtapaTutorial.Retirar);

                break;

            case EtapaTutorial.Preparar:

                if (TieneIngredientesNecesarios(ingredientesPreparados))
                    CompletarEtapa(EtapaTutorial.Preparar);

                break;

            case EtapaTutorial.Abastecer:

                if (TieneIngredientesNecesarios(ingredientesAbastecidos))
                    CompletarEtapa(EtapaTutorial.Abastecer);

                break;

            case EtapaTutorial.Cocinar:

                if (carneCocinada && tortillaCalentada)
                    CompletarEtapa(EtapaTutorial.Cocinar);

                break;
        }

        ActualizarInstruccion();
    }

    public void RegistrarRetiro(ProductData producto)
    {
        productosRetirados.Add(producto);

        RevisarProgreso();
    }

    public void RegistrarPreparacion(IngredientData ingrediente)
    {
        ingredientesPreparados.Add(ingrediente);

        Debug.Log("TUTORIAL - Ingrediente preparado: " +
            ingrediente.ObtenerNombre());

        foreach (IngredientData necesario in ingredientesNecesarios)
        {
            Debug.Log("TUTORIAL - Ingrediente necesario: " +
                necesario.ObtenerNombre() +
                " | Preparado: " +
                ingredientesPreparados.Contains(necesario));
        }

        RevisarProgreso();
    }

    public void RegistrarAbastecimiento(IngredientData ingrediente)
    {
        ingredientesAbastecidos.Add(ingrediente);

        RevisarProgreso();
    }

    private bool TieneIngredientesNecesarios(
        List<IngredientData> ingredientes)
    {
        if (ingredientesNecesarios == null ||
            ingredientesNecesarios.Count == 0)
            return false;

        foreach (IngredientData necesario in ingredientesNecesarios)
        {
            if (!ingredientes.Contains(necesario))
                return false;
        }

        return true;
    }

    #region Ultimas etapas del tutorial

    public void RegistrarCoccion(IngredientData ingrediente)
    {
        if (ingrediente == null)
            return;

        if (ingrediente == porcionRes)
        {
            carneCocinada = true;
        }

        if (ingrediente == tortillaMaiz ||
            ingrediente == tortillaHarina)
        {
            tortillaCalentada = true;
        }

        RevisarProgreso();
    }

    public void RegistrarPedidoAceptado()
    {
        CompletarEtapa(EtapaTutorial.Atender);
    }

    public void RegistrarTacoArmado()
    {
        CompletarEtapa(EtapaTutorial.Armar);
    }

    public void RegistrarPedidoCompletado()
    {
        // Por si el jugador preparo el taco antes de aceptar el pedido
        if (etapaActual == EtapaTutorial.Armar)
        {
            CompletarEtapa(EtapaTutorial.Armar);
        }

        CompletarEtapa(EtapaTutorial.Entregar);
    }

    #endregion
}