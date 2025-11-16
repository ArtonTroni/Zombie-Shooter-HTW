using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverMenu : MonoBehaviour
{
    [Header("UI-Elemente")]
    // Das Haupt-Panel, das alles enthält
    public GameObject gameOverPanel;
    
    // Die Textfelder für die finale Statistik
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI finalWaveText;

    void Start()
    {
        // Menu beim start unsichtbar
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // Wenn Spieler stirbt
    public void ShowGameOverScreen(int finalScore, int finalWave)
    {
        if (gameOverPanel != null)
        {
            // Texte setzen
            finalScoreText.text = "Score: " + finalScore;
            finalWaveText.text = "Welle: " + finalWave;
            
            // Menu sichtbar
            gameOverPanel.SetActive(true);
        }
    }

    // "Erneut Spielen"-Button Methode
    public void RestartGame()
    {
        // Zeit wird zurückgesetzt
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // "Zum Hauptmenü"-Button Methode
    public void GoToMainMenu()
    {
        // Zeit wird zurückgesetzt
        Time.timeScale = 1f;
        
        SceneManager.LoadScene("MainMenuScene"); 
    }
}