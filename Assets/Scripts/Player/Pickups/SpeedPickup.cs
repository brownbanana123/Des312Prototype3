using UnityEngine;
using System.Collections.Generic;
using Abertay.Analytics;

public class SpeedPickup : MonoBehaviour
{
    public PlayerMouse PlayerMouse; 
    public float speedIncrease = 0.12f; // the amount that the speed pickup increased your health (in this case doubling speed as default is 0.12)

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

            Debug.Log("SPEED PICKED UP");
            player.SpeedBoost(speedIncrease); //calls function SpeedBoost from PlayerMouse

            Destroy(gameObject);
        }
    }
}

