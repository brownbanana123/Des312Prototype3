using UnityEngine;
using System.Collections.Generic;
using Abertay.Analytics;

public class SpeedPickup : MonoBehaviour
{
    public float speedIncrease = 0.12f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            { 
                PlayerMouse player = collision.GetComponent<PlayerMouse>();
            Dictionary<string, object> data = new Dictionary<string, object>()
            {
                {"PosX", (transform.position.x)},
                {"PosY", (transform.position.y)}
            };
            AnalyticsManager.SendCustomEvent("SpeedPickup", data);

            player.SpeedBoost(speedIncrease);

            Destroy(gameObject);
        }
    }
}

