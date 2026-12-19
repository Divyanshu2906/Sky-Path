
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenupanel : MonoBehaviour
{
    [SerializeField] GameObject PauseMenu;
    [SerializeField] AudioSource pauseMusic;

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (PauseMenu.activeSelf)
                resume();
            else
                pause();
        }
    }

    public void pause()
    {
        PauseMenu.SetActive(true);

        Time.timeScale = 0;
        AudioListener.pause = true;

        if (pauseMusic != null)
        {
            pauseMusic.ignoreListenerPause = true;
            pauseMusic.Play();
        }
    }

    public void home()
    {
        if (pauseMusic != null)
            pauseMusic.Stop();

        AudioListener.pause = false;
        Time.timeScale = 1;

        SceneManager.LoadScene(0);
    }

    public void resume()
    {
        if (pauseMusic != null)
            pauseMusic.Stop();

        PauseMenu.SetActive(false);

        AudioListener.pause = false;
        Time.timeScale = 1;
    }

    public void restart()
    {
        if (pauseMusic != null)
            pauseMusic.Stop();

        AudioListener.pause = false;
        Time.timeScale = 1;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
