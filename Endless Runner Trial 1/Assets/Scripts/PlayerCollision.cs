
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip hitSound;

    private bool isDead = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Obstacle") && !isDead)
        {
            isDead = true;

            // Save actual score, coins and survival time
            ScoreCounter counter =
                FindFirstObjectByType<ScoreCounter>();

            if (counter != null)
            {
                counter.StopScoring();
            }
            else
            {
                Debug.LogWarning("ScoreCounter not found!");
            }

            // Play collision sound
            if (hitSound != null)
            {
                GameObject soundObject = new GameObject("HitSound");
                AudioSource audio = soundObject.AddComponent<AudioSource>();

                audio.clip = hitSound;
                audio.Play();

                DontDestroyOnLoad(soundObject);
                Destroy(soundObject, hitSound.length);
            }

            // Destroy player
            Destroy(gameObject);

            // Load Game Over scene
            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
}
