using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public float showDelay = 1.5f; // Game Over ekranının kaç saniye sonra açılacağı

    public void ShowGameOver()
    {
        // Paneli hemen açmak yerine belirtilen süre kadar bekle
        Invoke(nameof(ActivatePanel), showDelay);
    }

    private void ActivatePanel()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}