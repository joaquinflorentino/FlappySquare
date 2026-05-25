using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float jumpForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Cursor.visible = false;
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.Escape) && !GameManager.Instance.HasGameEnded) {
            if (!GameManager.Instance.IsGamePaused) {
                GameManager.Instance.PauseGame();
                AudioManager.Instance.PlayPause();
            }
            else {
                GameManager.Instance.ResumeGame();
            }
        }

        if (GameManager.Instance.HasGameEnded && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))) {
            GameManager.Instance.RestartGame();
        }
    }

    private void Jump() {
        if (!GameManager.Instance.HasGameStarted) {
            GameManager.Instance.StartGame();
        }

        rb.linearVelocity = Vector2.up * jumpForce;
        if (!GameManager.Instance.IsGamePaused) {
            AudioManager.Instance.PlayJump();
        }
    }

    private void OnTriggerEnter2D(Collider2D coll) {
        if (coll.CompareTag("Ground")) {
            SceneManager.LoadScene("Main");
        }
        else if (coll.CompareTag("Pipe")) {
            GameManager.Instance.GameOver();
            AudioManager.Instance.PlayHit();
        }
    }
}
