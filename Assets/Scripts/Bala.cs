using UnityEngine;

public class Bala : MonoBehaviour
{
    public float velocidad = 10f;
    public float vidaMaxima = 5f;

    void Start()
    {
        Destroy(gameObject, vidaMaxima);
    }

    void Update()
    {
        transform.Translate(Vector2.up * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Block"))
        {
            GameManager manager = GameObject.FindFirstObjectByType<GameManager>();
            if (manager != null)
                manager.DesactivarBloque(other.gameObject);

            Destroy(gameObject);
        }
    }
}


