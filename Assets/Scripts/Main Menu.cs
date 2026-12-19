
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelMenuPanel;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("Level Scene Build Indices")]
    [SerializeField] private int level1Index = 1;
    [SerializeField] private int level2Index = 2;
    [SerializeField] private int level3Index = 3;

    private void Start()
    {
        ShowMainMenu();
    }

    // PLAY BUTTON
    public void playgame()
    {
        mainMenuPanel.SetActive(false);
        levelMenuPanel.SetActive(true);
    }

    // BACK FROM LEVEL SELECTION
    public void backToMainMenu()
    {
        ShowMainMenu();
    }

    // OPEN OPTIONS
    public void openOptions()
    {
        mainMenuPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    // CLOSE OPTIONS
    public void closeOptions()
    {
        optionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // OPEN CONTROLS
    public void openControls()
    {
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    // CLOSE CONTROLS
    public void closeControls()
    {
        controlsPanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    // RETURN TO MAIN MENU
    private void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelMenuPanel.SetActive(false);
        optionsPanel.SetActive(false);
        controlsPanel.SetActive(false);
    }

    // LOAD LEVEL 1
    public void loadLevel1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(level1Index);
    }

    // LOAD LEVEL 2
    public void loadLevel2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(level2Index);
    }

    // LOAD LEVEL 3
    public void loadLevel3()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(level3Index);
    }

    // QUIT GAME
    public void quitgame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
