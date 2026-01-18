using UnityEngine;
using UnityEngine.InputSystem;

public class Paddle : MonoBehaviour
{
    [Header("Velocidad de la pala")]
    public float speed = 10f;

    [Header("Límites de movimiento")]
    public float limiteIzquierda = -6.4f;
    public float limiteDerecha = 6.4f;

    [Header("Escopeta")]
    [SerializeField] private bool escopetaActiva = false;
    public float duracionEscopeta = 10f;
    public GameObject balaPrefab;
    public Transform spawnBala;
    public float cadencia = 0.5f;

    private float tiempoEscopeta = 0f;
    private float tiempoDisparo = 0f;

    void Start()
    {
        escopetaActiva = false;
        tiempoEscopeta = 0f;
        tiempoDisparo = 0f;
    }

    void Update()
    {
        // Movimiento horizontal
        float direccionX = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            direccionX = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            direccionX = 1f;

        Vector3 nuevaPos = transform.position + new Vector3(direccionX * speed * Time.deltaTime, 0, 0);
        float mitadPala = transform.localScale.x / 2f;
        nuevaPos.x = Mathf.Clamp(nuevaPos.x, limiteIzquierda + mitadPala, limiteDerecha - mitadPala);
        transform.position = nuevaPos;

        // CAMBIO: Solo se dispara si la escopeta está activa
        tiempoDisparo -= Time.deltaTime;
        if (Keyboard.current.spaceKey.wasPressedThisFrame && tiempoDisparo <= 0f && escopetaActiva)
        {
            DispararEscopeta();
            tiempoDisparo = cadencia;
        }

        // Manejar duración de la escopeta
        if (escopetaActiva)
        {
            tiempoEscopeta -= Time.deltaTime;
            if (tiempoEscopeta <= 0f)
            {
                escopetaActiva = false;
                Debug.Log("Escopeta desactivada");
            }
        }
    }

    // Se activa la escopeta con el PowerUp
    public void ActivarEscopeta()
    {
        escopetaActiva = true;
        tiempoEscopeta = duracionEscopeta;
        tiempoDisparo = 0f;
        Debug.Log("Escopeta activada!");
    }

    // Disparo de escopeta solo 1 bala
    private void DispararEscopeta()
    {
        if (balaPrefab == null || spawnBala == null) return;
        Instantiate(balaPrefab, spawnBala.position, Quaternion.identity);
    }
}




