using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneUIManager : MonoBehaviour
{
    public GameObject GameplayCanvas;
    public GameObject DeadCanvas;

    public int MainMenuSceneIndex;
    private void Awake()
    {
        GameplayCanvas.SetActive(true);
        DeadCanvas.SetActive(false);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(MainMenuSceneIndex);
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Dead()
    {
        GameplayCanvas.SetActive(false);
        DeadCanvas.SetActive(true);
    }
}
