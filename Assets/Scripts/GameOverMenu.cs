using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene(1); // reinicia desde Level01
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene(0); // vuelve al menú principal
    }
}
