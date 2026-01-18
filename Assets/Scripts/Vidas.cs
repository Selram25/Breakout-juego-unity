using UnityEngine;
using TMPro;

public class VidasUI : MonoBehaviour
{
    public TMP_Text textoVidas;
    public GameManager manager;

    void Start()
    {
        if (manager != null) ActualizarVidas(manager.vidas);
    }

    public void ActualizarVidas(int vidas)
    {
        if (textoVidas != null)
            textoVidas.text = "Vidas: " + vidas;
        else
            Debug.LogError("No se asignó el TMP_Text de vidas en el inspector.");
    }
}


