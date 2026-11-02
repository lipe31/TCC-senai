
using UnityEngine;
using System.Collections;

public class SpawnItens : MonoBehaviour
{
    public GameObject[] prefabsItens;
    public Transform[] pontosSpawn;
    public Timer timerFase;

    public float intervaloSpawn = 2f;
    public float tempoVidaItem = 5f;

    void Start()
    {
        StartCoroutine(SpawnarItens());
    }

    IEnumerator SpawnarItens()
    {
        while (timerFase != null && !timerFase.FaseTerminou)
        {
            yield return new WaitForSeconds(intervaloSpawn);

            if (timerFase.FaseTerminou)
                yield break;

            if (prefabsItens.Length == 0 || pontosSpawn.Length == 0)
                yield break;

            int itemAleatorio = Random.Range(0, prefabsItens.Length);
            int pontoAleatorio = Random.Range(0, pontosSpawn.Length);

            GameObject novoItem = Instantiate(
                prefabsItens[itemAleatorio],
                pontosSpawn[pontoAleatorio].position,
                Quaternion.identity
            );

            Destroy(novoItem, tempoVidaItem);
        }
    }
}
