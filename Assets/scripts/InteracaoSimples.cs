using UnityEngine;

public class InteracaoSimples : MonoBehaviour
{
    private Renderer objetoRenderer;
    private Color corOriginal;

    void Start()
    {
        // Pega o componente visual do objeto
        objetoRenderer = GetComponent<Renderer>();
        
        if (objetoRenderer != null)
        {
            corOriginal = objetoRenderer.material.color;
        }
    }

    // Essa função detecta o clique do mouse no PC (simulando interação)
    void OnMouseDown()
    {
        if (objetoRenderer != null)
        {
            // Muda a cor para vermelho ao clicar
            if (objetoRenderer.material.color == corOriginal)
            {
                objetoRenderer.material.color = Color.red;
                Debug.Log("Objeto ativado! Cor alterada.");
            }
            else
            {
                // Se já estiver vermelho, volta ao normal
                objetoRenderer.material.color = corOriginal;
            }
        }
    }
}