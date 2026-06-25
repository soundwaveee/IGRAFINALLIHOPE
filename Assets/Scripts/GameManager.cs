using UnityEngine;
using TMPro;
using UnityEngine.UI; 
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    public TextMeshProUGUI counterText;
    public TextMeshProUGUI winText;
    public Button restartButton;       
    public Button mainMenuButton;       

    [Header("Game Settings")]
    public int totalChests = 3;

    private int collectedChests = 0;
    private bool allChestsCollected = false;

    public bool AllChestsCollected => allChestsCollected;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (counterText == null)
        {
            GameObject found = GameObject.Find("CoinCounterText");
            if (found != null) counterText = found.GetComponent<TextMeshProUGUI>();
        }
        if (winText == null)
        {
            GameObject foundWin = GameObject.Find("WinText");
            if (foundWin != null) winText = foundWin.GetComponent<TextMeshProUGUI>();
        }
        if (restartButton == null)
        {
            GameObject foundBtn = GameObject.Find("RestartButton");
            if (foundBtn != null) restartButton = foundBtn.GetComponent<Button>();
        }

        if (mainMenuButton == null)
        {
            GameObject foundMenuBtn = GameObject.Find("MenuButton");
            if (foundMenuBtn != null) mainMenuButton = foundMenuBtn.GetComponent<Button>();
        }

        if (winText != null) winText.gameObject.SetActive(false);
        if (restartButton != null) restartButton.gameObject.SetActive(false);
        if (mainMenuButton != null) mainMenuButton.gameObject.SetActive(false);

        UpdateUI();
    }

    public void CollectChest()
    {
        if (allChestsCollected) return;

        collectedChests++;
        UpdateUI();

        if (collectedChests >= totalChests)
        {
            allChestsCollected = true;
            if (counterText != null)
                counterText.text = "Пора домой...";
        }
    }

    void UpdateUI()
    {
        if (!allChestsCollected && counterText != null)
            counterText.text = "Собрано сундуков: " + collectedChests + " / " + totalChests;
    }

    public void FinishGame()
    {
        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "Поздравляю! Вы собрали все сундуки и отправились домой считать золото!";
        }

        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.gameObject.SetActive(true);
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(GoToMainMenu);
        }

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene("MainMenu");
    }
}