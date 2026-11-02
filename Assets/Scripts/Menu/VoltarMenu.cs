
using UnityEngine;
using UnityEngine.SceneManagement;

public class VoltarMenu : MonoBehaviour
{
    public string nomeCenaMenu = "Menu";

    public void IrParaMenu()
    {
        // Despausa o jogo
        Time.timeScale = 1f;

        // Carrega a cena do menu
        SceneManager.LoadScene(nomeCenaMenu);
    }
}
