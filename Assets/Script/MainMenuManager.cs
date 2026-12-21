using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Ses Ayarları")]
    public AudioSource sfxSource;
    public AudioClip clickSound;

    void Awake()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }
    }

    public void PlayClickSound()
    {
        if (sfxSource != null && clickSound != null)
        {
            sfxSource.PlayOneShot(clickSound);
        }
    }

    public void LoadSceneButton(string LoadScene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(LoadScene);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Oyundan çıkıldı!");
    }
}