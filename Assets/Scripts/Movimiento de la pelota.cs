using UnityEngine;

public class MovimientoPelota : MonoBehaviour
{
    public float speed = 5f;
    public GameManager manager;
    private Vector3 direccion;

    void Start() { Spawn(); }

    void Update()
    {
        transform.position += direccion * speed * Time.deltaTime;
    }

    void Spawn()
    {
        transform.position = Vector3.zero;
        ReiniciarDireccion();
    }

    public void ReiniciarDireccion()
    {
        direccion = new Vector3(Random.Range(-1f, 1f), Random.Range(0.5f, 1f), 0).normalized;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("WallX")) direccion.x *= -1;
        if (collision.CompareTag("WallY")) direccion.y *= -1;

        if (collision.CompareTag("Paddle"))
            direccion = (transform.position - collision.transform.position).normalized;

        if (collision.CompareTag("Block"))
        {
            direccion = (transform.position - collision.transform.position).normalized;
            if (manager != null) manager.DesactivarBloque(collision.gameObject);
        }

        if (collision.CompareTag("DeadZone"))
        {
            if (manager != null)
            {
                manager.pelotasActivas.Remove(gameObject);
                if (manager.pelotasActivas.Count == 0) manager.PerderVida();
            }
            Destroy(gameObject);
        }
    }
}







