using UnityEngine;
using UnityEngine.SceneManagement;
public class StartMenu : MonoBehaviour
{

    public void StartGame()
    {
        CoinSystem.coinCount = 0;
        SceneManager.LoadScene(1);

    }

    public void EndGame()
    {
        Application.Quit();
    }
}
