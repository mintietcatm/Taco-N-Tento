using UnityEngine;
using TMPro;
using System.Collections;

public class InventoryNotificationUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI notificacionTxt;
    [SerializeField] private GameObject panelNotificacion;
    [SerializeField] private float duracion = 6f;

    private Coroutine rutinaNotificacion;

    private void Start()
    {
        panelNotificacion.SetActive(false);
    }

    public void MostrarNotificacion(string mensaje)
    {
        //borramos la notificacion anterior
        if (rutinaNotificacion != null)
        {
            StopCoroutine(rutinaNotificacion);
        }

        notificacionTxt.text = mensaje;
        panelNotificacion.SetActive(true);

        rutinaNotificacion = StartCoroutine(OcultarNotificacion());
    }

    private IEnumerator OcultarNotificacion()
    {
        yield return new WaitForSeconds(duracion);

        panelNotificacion.SetActive(false);
        rutinaNotificacion = null;
    }
}