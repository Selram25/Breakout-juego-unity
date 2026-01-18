using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Prefabs y referencias")]
    public GameObject pelotaPrefab;
    public Transform spawnPoint;
    public VidasUI vidasUI;

    [Header("Power-Ups")]
    public GameObject powerUpBolaExtra;
    public GameObject powerUpEscopeta;
    public GameObject powerUpMultiplicar;

    [Header("UI")]
    public TextMeshProUGUI textoPuntuacion;

    [Header("Configuración de juego")]
    public int vidas = 3;
    public int puntuacion = 0;

    [Header("Bolas activas")]
    public List<GameObject> pelotasActivas = new List<GameObject>();

    [Header("Control de bloques")]
    private int bloquesTotales;
    private int bloquesDestruidos = 0;

    void Start()
    {
        SpawnPelota();
        if (vidasUI != null) vidasUI.ActualizarVidas(vidas);
        if (textoPuntuacion != null) textoPuntuacion.text = "Puntuación: " + puntuacion;

        // Cuenta todos los bloques que tienen el componente Block
        Block[] bloques = FindObjectsByType<Block>(FindObjectsSortMode.None);
        bloquesTotales = bloques.Length;
        bloquesDestruidos = 0;

        Debug.Log("TOTAL BLOQUES AL INICIO: " + bloquesTotales);

        // Me muestra el nombre de cada bloque
        foreach (Block b in bloques)
        {
            Debug.Log("Bloque encontrado: " + b.gameObject.name);
        }
    }

    public void SpawnPelota()
    {
        if (pelotaPrefab != null && spawnPoint != null)
        {
            GameObject pelota = Instantiate(pelotaPrefab, spawnPoint.position, Quaternion.identity);
            MovimientoPelota mp = pelota.GetComponent<MovimientoPelota>();
            if (mp != null) mp.manager = this;
            pelotasActivas.Add(pelota);
        }
    }

    public void PerderVida()
    {
        vidas--;
        if (vidasUI != null) vidasUI.ActualizarVidas(vidas);
        if (vidas <= 0)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        else
            SpawnPelota();
    }

    public void DesactivarBloque(GameObject bloque)
    {
        // me comfirma si el bloque aún existe
        if (bloque == null) return;

        Block b = bloque.GetComponent<Block>();
        if (b != null)
        {
            puntuacion += b.valor;
            if (textoPuntuacion != null)
                textoPuntuacion.text = "Puntuación: " + puntuacion;

            // Drop aleatorio de power-ups , mas equilibrado
            float rnd = Random.value;
            GameObject prefab = null;
            if (rnd <= 0.03f) prefab = powerUpBolaExtra;        // 3 %
            else if (rnd <= 0.09f) prefab = powerUpEscopeta;    // 6 %
            else if (rnd <= 0.12f) prefab = powerUpMultiplicar; // 3 %
            if (prefab != null)
                Instantiate(prefab, bloque.transform.position, Quaternion.identity);

            
            // Esto evita contar por duplicados
            Destroy(b);
            Destroy(bloque);

            // Comprobar si he destruido todos los bloques
            bloquesDestruidos++;
            Debug.Log("Bloques destruidos: " + bloquesDestruidos + " / " + bloquesTotales);

            if (bloquesDestruidos >= bloquesTotales)
            {
                Debug.Log("¡TODOS DESTRUIDOS! Reiniciando en 1 segundo...");
                Invoke("ReiniciarJuego", 1f);
            }
        }
    }

    public void ActivarBolaExtra(GameObject referencia)
    {
        GameObject nueva = Instantiate(pelotaPrefab, referencia.transform.position, Quaternion.identity);
        MovimientoPelota mp = nueva.GetComponent<MovimientoPelota>();
        if (mp != null)
        {
            mp.manager = this;
            mp.ReiniciarDireccion();
        }
        pelotasActivas.Add(nueva);

        // Se añade vida
        vidas++;
        if (vidasUI != null) vidasUI.ActualizarVidas(vidas);
        Debug.Log("¡Bola extra! +1 vida. Total vidas: " + vidas);
    }

    public void ActivarMultiplicarBolas()
    {
        List<GameObject> actuales = new List<GameObject>(pelotasActivas);
        int bolasAnteriores = actuales.Count;

        foreach (GameObject bola in actuales)
        {
            GameObject nueva = Instantiate(pelotaPrefab, bola.transform.position, Quaternion.identity);
            MovimientoPelota mp = nueva.GetComponent<MovimientoPelota>();
            if (mp != null)
            {
                mp.manager = this;
                mp.ReiniciarDireccion();
            }
            pelotasActivas.Add(nueva);
        }

        // añade vidas (tantas como bolas había antes de multiplicar)
        vidas += bolasAnteriores;
        if (vidasUI != null) vidasUI.ActualizarVidas(vidas);
        Debug.Log("¡Bolas multiplicadas! +" + bolasAnteriores + " vidas. Total vidas: " + vidas);
    }

    public void ActivarEscopeta(Paddle pala)
    {
        if (pala != null)
            pala.ActivarEscopeta();

        // Añade 3 vidas 
        vidas += 3;
        if (vidasUI != null) vidasUI.ActualizarVidas(vidas);
        Debug.Log("¡Escopeta activada! +3 vidas. Total vidas: " + vidas);
    }

    private void ReiniciarJuego()
    {
        Invoke("CargarEscena", 2f);
    }

    private void CargarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}








