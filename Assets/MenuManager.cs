using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1); // carrega a cena do museu
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Saindo do jogo...");
    }
}