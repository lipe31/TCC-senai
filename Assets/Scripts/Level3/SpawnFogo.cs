using UnityEngine;

public class SpawnFogo : MonoBehaviour
{
    public GameObject fogoPrefab;
    public BoxCollider2D areaSpawn;

    private Vector2 ultimaPosicao;
    private bool primeiroSpawn = true;

    void Start()
    {
        // Cria um fogo a cada 1 segundo
        InvokeRepeating(nameof(CriarFogo), 0f, 1.5f);
    }

    void CriarFogo()
    {
        Bounds limites = areaSpawn.bounds;
        Vector2 posicao;
        int tentativas = 0;

        do
        {
            float x = Random.Range(limites.min.x, limites.max.x);
            float y = Random.Range(limites.min.y, limites.max.y);

            posicao = new Vector2(x, y);
            tentativas++;

        } while (!primeiroSpawn &&
                 Vector2.Distance(posicao, ultimaPosicao) < 1.5f &&
                 tentativas < 30);

        ultimaPosicao = posicao;
        primeiroSpawn = false;

        Instantiate(fogoPrefab, posicao, Quaternion.identity);
    }
}