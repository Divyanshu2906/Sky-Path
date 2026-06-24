using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float LoadNextLevelDelay = 1f;
    [SerializeField] AudioClip crashSound;
    [SerializeField] AudioClip successSound;
    [SerializeField] ParticleSystem successparticles;
    [SerializeField] ParticleSystem crashParticles;

    AudioSource audioSource;
    bool iscontrolable = true; //made a bool variable so that movement freezes after touching the landing pad 
    bool iscollidable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

    }

    void Update()
    {
        RespondToDebuKeys();
    }

    void RespondToDebuKeys()
    {
        if (Keyboard.current.lKey.isPressed)
        {
            loadnextlevel();
        }
        
        else if(Keyboard.current.cKey.wasPressedThisFrame) {

            iscollidable = !iscollidable;
        }
    
    }

    void OnCollisionEnter(Collision other) // used when colliding with other objects 
    {
        if (!iscontrolable || !iscollidable)
        {
            return;
        }

        switch (other.gameObject.tag) // always remember this to use when using collision with other game objects
        {
            case "Friendly":
                Debug.Log("Level Starts");
                break;

            case "Finish":
                Debug.Log("Level Complete");
                successsequence();
                break;

            default:
                Debug.Log("rocket crashed");
                crashingsequence();
                break;
        }
    }

    void successsequence() {

        iscontrolable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(successSound);     
        successparticles.Play();   
        GetComponent<Movement>().enabled = false; // made this so that after crashing the movement freezes so the player cannot control the rocket after it has been crashed
        unlocknewlevel();
        Invoke("loadnextlevel", LoadNextLevelDelay);
    }

    void crashingsequence()
    {
        iscontrolable = false;
        audioSource.Stop(); // made this because if we landed or hit anything the thrust stops 
        audioSource.PlayOneShot(crashSound);
        crashParticles.Play();
        GetComponent<Movement>().enabled = false; // made this so that after crashing the movement freezes so the player cannot control the rocket after it has been crashed
        Invoke("reloadLevel", LoadNextLevelDelay); // now reload level method will work normally but there will a delay of 2 seconds 
    }

    void reloadLevel() //new method to reload level as soon as the rocket hits and obstacle
    {
        int currentscene = SceneManager.GetActiveScene().buildIndex; 
        SceneManager.LoadScene(currentscene);
    }


    void loadnextlevel() //new method to load next scene 
    {
        int currentscene = SceneManager.GetActiveScene().buildIndex; //pre made template for getting active scene
        int nextscene = currentscene + 1; // loading scene = current scene + 1 so every next level is loaded

        if (nextscene == SceneManager.sceneCountInBuildSettings)
        {
            nextscene = 0;
        }
        SceneManager.LoadScene(nextscene); 
    } 


    void unlocknewlevel()
    {
        if (SceneManager.GetActiveScene().buildIndex >= PlayerPrefs.GetInt("ReachedIndex"))
        {
            PlayerPrefs.SetInt("ReachedIndex", SceneManager.GetActiveScene().buildIndex +1);
            PlayerPrefs.SetInt("UnlockedLevel", PlayerPrefs.GetInt("UnlockedLevel", +1 ) + 1);
            PlayerPrefs.Save();
        }
    }
                 
}
