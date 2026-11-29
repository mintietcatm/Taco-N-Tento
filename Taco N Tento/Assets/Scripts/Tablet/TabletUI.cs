using UnityEngine;

public class TabletUI : MonoBehaviour
{
    [SerializeField] private GameObject[] paneles; //mejor hago un arreglo, que flojera poner toooooooooooodas las referencias
    [SerializeField] private GameObject panelPrincipal;


    private void Start()
    {
        MostrarPanel(panelPrincipal);
    }

    public void MostrarPanel(GameObject panelSeleccionado)
    {
        // Desactivamos todos los paneles
        foreach (GameObject panel in paneles)
        {
            panel.SetActive(false);
        }

        // Activamos unicamente el panel seleccionado
        panelSeleccionado.SetActive(true);
    }
}