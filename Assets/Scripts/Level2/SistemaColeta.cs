
using UnityEngine;

public class SistemaColeta : MonoBehaviour
{
    public GameObject textoColetar;

    public Inventario inventario;
    public Timer timerFase;

    private GameObject itemAtual;

    void Update()
    {
        if (itemAtual != null && Input.GetKeyDown(KeyCode.E))
        {
            ColetarItem();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            itemAtual = collision.gameObject;
            textoColetar.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == itemAtual)
        {
            itemAtual = null;
            textoColetar.SetActive(false);
        }
    }

    void ColetarItem()
    {
        if (itemAtual == null)
            return;

        inventario.AdicionarItem();

        timerFase.AdicionarTempo(1f);

        Destroy(itemAtual);

        itemAtual = null;
        textoColetar.SetActive(false);

        Debug.Log("Item coletado!");
    }
}
