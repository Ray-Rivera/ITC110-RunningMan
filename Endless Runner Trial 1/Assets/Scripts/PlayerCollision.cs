using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip hitSound;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Obstacle")
        {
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

            Destroy(gameObject);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    void Start()
    {

    }

    void Update()
    {

    }
}