
using UnityEngine;

public class CollectItem : MonoBehaviour
{
    private bool pertoDoItem = false;
    public Timer timerFase;

    void Update()
    {
        if (pertoDoItem && Input.GetKeyDown(KeyCode.E))
        {
            Destroy(gameObject);
            Debug.Log("Item coletado!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pertoDoItem = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            pertoDoItem = false;
        }
    }
}
