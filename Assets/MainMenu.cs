using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI highscoreText;
    public TextMeshProUGUI highWaveText;

    void Start()
    {
        // Lade den gespeicherten Highscore und zeige ihn an
        int highscore = PlayerPrefs.GetInt("Highscore", 0);
        highscoreText.text = "Highscore: " + highscore;
        
        // Lade die gespeicherte höchste Welle und zeige sie an
        int highWave = PlayerPrefs.GetInt("HighWave", 0);
        highWaveText.text = "Höchste Welle: " + highWave;
    }

    // Play-Button Funktion
    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    // Exit-Button Funktion
    public void QuitGame()
    {
        Debug.Log("Spiel wird beendet!");
        Application.Quit();
    }
    
    // Reset-Button Funktion
    public void ResetStats()
    {
        // Löscht alle gespeicherten Daten Highscore und MaxWave
        PlayerPrefs.DeleteAll();
        Debug.Log("PlayerPrefs (Highscore/HighWave) wurden zurückgesetzt!");

        // Scores werden auf 0 gesetzt 
        highscoreText.text = "Highscore: 0";
        highWaveText.text = "Höchste Welle: 0";
    }
}