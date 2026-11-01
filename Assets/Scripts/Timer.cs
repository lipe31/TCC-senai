
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float tempoInicial = 30f;
    public float tempoAtual;

    public TextMeshProUGUI textoTimer;
    public TextMeshProUGUI textoResultado;

    public GameObject telaFim;

    public Inventario inventario;

    private bool faseTerminouInterno = false;

    public bool FaseTerminou
    {
        get
        {
            return faseTerminouInterno;
        }
    }
    void Start()
    {
        Time.timeScale = 1f;

        tempoAtual = tempoInicial;

        telaFim.SetActive(false);

        AtualizarTexto();
    }

    void Update()
    {
        if (FaseTerminou)
            return;

        tempoAtual -= Time.deltaTime;

        if (tempoAtual <= 0)
        {
            tempoAtual = 0;
            FinalizarFase();
        }

        AtualizarTexto();
    }

    public void AdicionarTempo(float segundos)
    {
        if (!FaseTerminou)
        {
            tempoAtual += segundos;
            AtualizarTexto();
        }
    }

    void FinalizarFase()
    {
        faseTerminouInterno = true;

        int totalItens = inventario.quantidadeItens;

        textoResultado.text =
            "Itens coletados: " + totalItens;

        telaFim.SetActive(true);

        Time.timeScale = 0f;
    }

    void AtualizarTexto()
    {
        textoTimer.text =
            "Tempo: " + Mathf.CeilToInt(tempoAtual);
    }
}
