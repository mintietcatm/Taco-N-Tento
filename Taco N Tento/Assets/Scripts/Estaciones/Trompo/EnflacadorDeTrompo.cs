using UnityEngine;

public class EnflacadorDeTrompo : MonoBehaviour //enflaca el trompo
{
    [SerializeField] private ProductInstance producto;

    private Vector3 escalaOriginal;
    private int cantidadInicial;

    private void Start()
    {
        escalaOriginal = transform.localScale;
        cantidadInicial = producto.ObtenerCantidadRestante();
    }

    private void Update()
    {
        if (cantidadInicial <= 0) return;

        float porcentaje = (float)producto.ObtenerCantidadRestante()
            / cantidadInicial;

        float grosor = Mathf.Lerp(0.05f, 1f, porcentaje);

        transform.localScale = new Vector3(
            escalaOriginal.x * grosor,
            escalaOriginal.y,
            escalaOriginal.z * grosor);
    }
}
