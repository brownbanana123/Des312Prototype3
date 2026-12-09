using Abertay.Analytics;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public float healAmount = 40f;

    public AudioClip healSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Heart");
        if (collision.CompareTag("Player"))
        { 
            PlayerHealth playerHealth = collision.GetComponentInParent<PlayerHealth>();

            float healthBeforePickup = playerHealth.health;

            Dictionary<string, object> data = new Dictionary<string, object>()
            {
                {"Health Before Pickup", healthBeforePickup},
                {"PosX", (transform.position.x)},
                {"PosY", (transform.position.y)}
            };

            AnalyticsManager.SendCustomEvent("HealthPickup", data);
            if (playerHealth != null)
            {
                playerHealth.health += healAmount;

                if (playerHealth.health > playerHealth.maxHealth)
                {
                    playerHealth.health = playerHealth.maxHealth;
                }
            }

            playerHealth.healthBar.value = playerHealth.health;

            collision.GetComponent<AudioSource>().PlayOneShot(healSound); //uses players existing audio sources as health pickup is prefab

            Destroy(gameObject);
        }   
    }
}
