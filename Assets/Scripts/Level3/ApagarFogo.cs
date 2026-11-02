using UnityEngine;

public class ApagarFogo : MonoBehaviour
{
    private int cliques = 0;

    private void OnMouseDown()
    {
        cliques++;

        // Diminui o tamanho em cada clique
        transform.localScale *= 0.7f;

        // Desaparece no terceiro clique
        if (cliques >= 2)
        {
            Destroy(gameObject);
        }
    }
}