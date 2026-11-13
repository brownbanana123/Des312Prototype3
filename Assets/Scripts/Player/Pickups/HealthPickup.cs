using Abertay.Analytics;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public float healAmount = 40f;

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

            AnalyticsManager.SendCustomEvent("Health Pickup", data);
            if (playerHealth != null)
            {
                playerHealth.health += healAmount;

                if (playerHealth.health > playerHealth.maxHealth)
                {
                    playerHealth.health = playerHealth.maxHealth;
                }
            }

            playerHealth.healthBar.value = playerHealth.health;
            Destroy(gameObject);
        }   
    }
}
