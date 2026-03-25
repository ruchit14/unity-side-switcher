using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject MainMenuCanvas;
    public GameObject ShopCanvas;

    public int PlaySceneIndex;

    public TMP_Text coinsText;
    private void OnEnable()
    {
        GoToMainMenu();
    }

    public void Play()
    {
        SceneManager.LoadScene(PlaySceneIndex);
    }

    public void GoToMainMenu()
    {
        ShopCanvas.SetActive(false);
        MainMenuCanvas.SetActive(true);
    }

    public void GoToShop()
    {
        ShopCanvas.SetActive(true);
        MainMenuCanvas.SetActive(false);
    }

    public void DisplayCoinsAmount()
    {
        coinsText.text = SaveAndLoadData.saveData.inGameCurrency.ToString();
    }

    private void Update()
    {
        DisplayCoinsAmount();
    }
}
