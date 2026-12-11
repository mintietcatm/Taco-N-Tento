using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Tablet : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Camera camaraDelJugador;
    [SerializeField] private Transform camaraFocusPoint; //El empty dentro de Tablet

    //referenciando los otros scripts que controlan la camara 
    [SerializeField] private PlayerController playerController;
    [SerializeField] private HeadbobSystem headbobSystem;
    [SerializeField] private PickupObject pickupObject;

    //y el hud para esconderlo cuando interactues con la tablet
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject containerHud;

    [Header("Ajustes")]
    [SerializeField] private float velocidadDeLaTransicion = 5f;

    [Header("Tutorial")]
    [SerializeField] private TutorialManager tutorialManager;

    //guardamos los valores originales de la camara para cuando dejemos de interactuar con la tabelt

    private Vector3 posOriginal;
    private Quaternion rotOriginal;

    //bool de q si estamos usando la tablet

    private bool usandoTablet = false;
    private bool enTransicion = false;

    //antes que nada bloquear llos controles 

    private void BloquearControles()
    {
        playerController.enabled = false;
        headbobSystem.enabled = false;
        pickupObject.enabled = false;

        hud.SetActive(false);
        containerHud.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    //y desbloquearlos

    private void DesbloquearControles()
    {
        playerController.enabled = true;
        headbobSystem.enabled = true;
        pickupObject.enabled = true;

        hud.SetActive(true);
        containerHud.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (!usandoTablet)
        {
            return;
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CerrarTablet();
        }
    }

   
    public void AbrirTablet()
    {
        if (usandoTablet || enTransicion) //si ya estamos haciendo la tablet ps no hacemos nada
        {
            return;
        }

        //Guardamos los valores originales de la camara!!!!!!!!!
        posOriginal = camaraDelJugador.transform.localPosition;
        rotOriginal = camaraDelJugador.transform.localRotation;

        usandoTablet = true; //pues si estamos usando la tablet

        BloquearControles();
        // Avanzamos el tutorial al abrir la tablet
        if (tutorialManager != null)
        {
            tutorialManager.CompletarEtapa(
                TutorialManager.EtapaTutorial.Bienvenida);
        }

        //movemos la camara al punto que habiamos declarado
        StartCoroutine(MoverCamara(camaraFocusPoint.position, camaraFocusPoint.rotation)); //una corutina!! wowwwwwwwwwww las clases me sirvieron de algoo wowwwwwwwwwwwwww aprendi wowwwwwwwwww


    }

  
    public void CerrarTablet()
    {
        if (!usandoTablet || enTransicion )
        {
            return;
        }

        StartCoroutine(RegresarCamara());
    }

    #region smooth camara
    //eeeehhhh igual que con el headbob. para que no se mueva de golpe, la vdd lo saque de internet y lo adapte a mis variables xd.
    private IEnumerator MoverCamara(Vector3 destinoPos, Quaternion destinoRot)
    {
        enTransicion = true;

        Vector3 posicionInicial = camaraDelJugador.transform.position;
        Quaternion rotacionInicial = camaraDelJugador.transform.rotation;

        float progreso = 0f;

        while (progreso < 1f)
        {
            progreso += Time.deltaTime * velocidadDeLaTransicion;

            camaraDelJugador.transform.position = Vector3.Lerp(
                posicionInicial, destinoPos, progreso);

            camaraDelJugador.transform.rotation = Quaternion.Slerp(
                rotacionInicial, destinoRot, progreso);

            yield return null;
        }

        camaraDelJugador.transform.position = destinoPos;
        camaraDelJugador.transform.rotation = destinoRot;

        enTransicion = false;
    }

    private IEnumerator RegresarCamara()
    {
        Transform padreCamara = camaraDelJugador.transform.parent;

        // Convertimos los valores locales originales a valores globales
        Vector3 destinoPos = padreCamara.TransformPoint(posOriginal);
        Quaternion destinoRot = padreCamara.rotation * rotOriginal;

        // Esperamos a que termine la transicion
        yield return StartCoroutine(MoverCamara(destinoPos, destinoRot));

        usandoTablet = false;

        DesbloquearControles();
    }

    #endregion
}
