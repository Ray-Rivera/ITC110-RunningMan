
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public AudioClip pickupSound;
    public ScoreCounter LM;

    private bool didPickupAlready = false;

    private void Start()
    {
        if (LM == null)
        {
            LM = FindFirstObjectByType<ScoreCounter>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Coin touched by: " + other.name);

        if (other.CompareTag("Player") && !didPickupAlready)
        {
            didPickupAlready = true;

            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    pickupSound, transform.position);
            }

            if (LM != null)
            {
                LM.numberOfCoins++;

                if (LM.coinText != null)
                {
                    LM.coinText.SetText("Coins: " + LM.numberOfCoins);
                }
            }
            else
            {
                Debug.LogWarning("ScoreCounter not found!");
            }

            Destroy(gameObject);
        }
    }
}
