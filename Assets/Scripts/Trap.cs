using Abertay.Analytics;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    public float slowSpeed = 0.04f;
    private float originalSpeed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Dictionary<string, object> data = new Dictionary<string, object>()
            {
                {"PosX", (transform.position.x)},
                {"PosY", (transform.position.y)}
            };
            AnalyticsManager.SendCustomEvent("TrapHit", data);

            PlayerMouse player = collision.GetComponent<PlayerMouse>();

            originalSpeed = player.catchUpSpeed;
            player.catchUpSpeed = slowSpeed;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        { 
            collision.GetComponent<PlayerMouse>().catchUpSpeed = originalSpeed;
        }
    }
}
