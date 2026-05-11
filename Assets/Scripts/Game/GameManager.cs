using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Text killsText;
    [SerializeField] private int killsToWin = 10;

    private int currentKills;
    private bool gameEnded;

    private void Start()
    {
        Time.timeScale = 1f;
        victoryPanel.SetActive(false);
        defeatPanel.SetActive(false);
        UpdateKillsText();
    }

    public void RegisterEnemyKill()
    {
        if (gameEnded)
            return;

        currentKills++;
        UpdateKillsText();

        if (currentKills >= killsToWin)
            Win();
    }

    public void Lose()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        defeatPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Win()
    {
        gameEnded = true;
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void UpdateKillsText()
    {
        if (killsText != null)
            killsText.text = "Вбито ворогів: " + currentKills + "/" + killsToWin;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}