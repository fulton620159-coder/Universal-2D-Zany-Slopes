using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    public TimerManager timerHud;
    public GameObject skier;
    public GameObject YouDidItPanel;
    private PlayerControls playerControls;
    private AudioSource audioSource;
    public AudioClip celebrate;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        YouDidItPanel.SetActive(false);
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
    {
        // Stop player movement on collision
        playerControls.inputEnabled = false;
        if (audioSource.isPlaying == false)
        {
            audioSource.PlayOneShot(celebrate);
        }
            // Call StopTimer() function from timerScript
            timerHud.StopTimer();

            YouDidItPanel.SetActive(true);
    
        // Invoke a method with a delay
        Invoke("LoadNextScene", 3f); // Change 5f to your desired delay
}
    }
    
    void LoadNextScene()
{
    int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

    if (nextScene >= SceneManager.sceneCountInBuildSettings)
    {
        SceneManager.LoadScene(0);
    }
    else
    {
        SceneManager.LoadScene(nextScene);
    }
}
}
