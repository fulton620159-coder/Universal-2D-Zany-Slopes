
using UnityEngine;
using UnityEngine.SceneManagement;

public class YetiColliderLong : MonoBehaviour
{
    // Variables and Classes
    public Animator animator;
    public float speed = 8f;

    public GameObject skier;
    public GameObject gameOverPanel;
    public Transform skierCamera;
    private PlayerControls playerControls;

    public AudioClip roar;
    private AudioSource audioSource;

    public float aggressiveDistance = 6f;
    private Vector2 direction;

    // Behaviors
    public bool followPlayer = false;
    public bool moveDownRight = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        audioSource = GetComponent<AudioSource>();
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (skier.transform.position.y < this.transform.position.y + aggressiveDistance)
        {
            // Yeti movement triggered
            if (followPlayer)
            {
                direction = skier.transform.position - this.transform.position;
            }
            else if (moveDownRight)
            {
                direction = new Vector2(1, -1);
            }
            else
            {
                direction = new Vector2(1, 0);
            }

            // Normalize direction for consistent speed
            direction.Normalize();

            // Move yeti using new direction
            transform.Translate(direction * speed * Time.deltaTime);

            // Animate walking yeti
            animator.SetFloat("Speed", speed);
        }

        if (skier.transform.position.y < -220)
        {
            speed = 0;
        }
    }



    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Detach camera from skier
            skierCamera.parent = null;

            // Rotate skier 90 degrees
            skier.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);

            // Reposition skier above the yeti
            skier.transform.position = new Vector2(this.transform.position.x, this.transform.position.y + 1);

            // Stop skier movement on collision
            playerControls.inputEnabled = false;


            // Sound effect of roar is played if not playing already
            if (audioSource.isPlaying == false)
            {
                audioSource.PlayOneShot(roar);
            }

            speed = 0;

            gameOverPanel.SetActive(true);

            Invoke("RestartScene", 2f);
        }
    }

    void RestartScene()
    {
        // Restart the game based on current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}