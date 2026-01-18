using UnityEngine;

public enum TipoPowerUp { BolaExtra, Escopeta, Multiplicar }

public class PowerUp : MonoBehaviour
{
    public TipoPowerUp tipo;
    public float velocidadCaida = 2f;

    void Update()
    {
        transform.Translate(Vector2.down * velocidadCaida * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.CompareTag("Paddle")) return;

        GameManager manager = GameObject.FindFirstObjectByType<GameManager>();
        if (manager == null) return;

        Paddle pala = col.GetComponent<Paddle>();

        switch (tipo)
        {
            case TipoPowerUp.BolaExtra:
                if (pala != null) manager.ActivarBolaExtra(pala.gameObject);
                break;

            case TipoPowerUp.Escopeta:
                if (pala != null) manager.ActivarEscopeta(pala);
                break;

            case TipoPowerUp.Multiplicar:
                manager.ActivarMultiplicarBolas();
                break;
        }

        Destroy(gameObject); // desaparece si cae en cima
    }
}






