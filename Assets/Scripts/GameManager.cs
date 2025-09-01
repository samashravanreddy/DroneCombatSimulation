using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject winUI;
    public GameObject restartButton;

    private bool gameEnded = false;

    void Update()
    {
        // Allow restart if game ended
        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;

        gameOverUI.SetActive(true);
        Time.timeScale = 0f; // Pause the game
        gameOverUI.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);

    }

    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;

        winUI.SetActive(true);
        Time.timeScale = 0f;
        gameOverUI.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);

    }
    public void RestartGame()
    {
        Time.timeScale = 1f; // Reset time
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload current scene
    }
}
