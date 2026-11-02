
using UnityEngine;
using TMPro;

public class Inventario : MonoBehaviour
{
    public int quantidadeItens = 0;
    public TextMeshProUGUI textoContador;

    void Start()
    {
        AtualizarContador();
    }

    public void AdicionarItem()
    {
        quantidadeItens++;
        AtualizarContador();
    }

    void AtualizarContador()
    {
        textoContador.text = "Itens: " + quantidadeItens;
    }
}
