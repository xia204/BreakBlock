using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    int BlocksLeft;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BlocksLeft = GameObject.FindGameObjectsWithTag("block").Length;
        Debug.Log(BlocksLeft);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void RestartScene()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex);
    }
    public void DecreaseBlock()
    {
        BlocksLeft -= 1;
        if (BlocksLeft == 0)
        {
            LoadNextScene();
        }
    }
    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // Si ya no hay más niveles, volver al menú principal
            SceneManager.LoadScene("Menu");
        }
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
    }
}