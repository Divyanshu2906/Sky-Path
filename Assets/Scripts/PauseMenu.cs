using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

    public class PauseMenupanel : MonoBehaviour
    {

        [SerializeField] GameObject PauseMenu;  

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (PauseMenu.activeSelf)
            {
                resume();
            }
            else
            {
                pause();
            }
        }
    }
 

        public void pause()
        {
            PauseMenu.SetActive(true);
            Time.timeScale = 0;
            AudioListener.pause = true; // pauses all audio
        }

        public void home()
        {
            AudioListener.pause = false;
            SceneManager.LoadScene(0);
            Time.timeScale = 1;
        }

        public void resume()
        {
            PauseMenu.SetActive(false);
            AudioListener.pause = false;
            Time.timeScale = 1;
            

        }

        public void restart()
        {
            AudioListener.pause = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            Time.timeScale = 1;
        }
    }
