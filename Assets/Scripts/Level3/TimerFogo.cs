
using UnityEngine;
using TMPro;

public class TimerFogo : MonoBehaviour
{
    public TMP_Text timerText;

    public float tempo = 60f;

    public GameObject telaVitoria;
    public GameObject telaDerrota;

    private bool jogoAcabou = false;

    void Start()
    {
        Time.timeScale = 1f;

        telaVitoria.SetActive(false);
        telaDerrota.SetActive(false);
    }

    void Update()
    {
        if (jogoAcabou)
            return;

        // Verifica a quantidade de fogos
        GameObject[] fogos = GameObject.FindGameObjectsWithTag("Fogo");

        if (fogos.Length >= 20)
        {
            Derrota();
            return;
        }

        // Contagem regressiva
        tempo -= Time.deltaTime;

        int segundos = Mathf.CeilToInt(tempo);
        timerText.text = "Tempo: " + segundos;

        // Se o tempo acabar, o jogador vence
        if (tempo <= 0)
        {
            Vitoria();
        }
    }


    void Vitoria()
    {
        jogoAcabou = true;

        // Encontra todos os fogos da cena
        GameObject[] fogos = GameObject.FindGameObjectsWithTag("Fogo");

        // Destrói todos eles
        foreach (GameObject fogo in fogos)
        {
            Destroy(fogo);
        }

        // Mostra a tela de vitória
        telaVitoria.SetActive(true);

        Time.timeScale = 0f;
    }


    void Derrota()
    {
        jogoAcabou = true;

        telaDerrota.SetActive(true);

        Time.timeScale = 0f;
    }
}
