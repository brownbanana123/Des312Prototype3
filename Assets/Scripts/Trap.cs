using Abertay.Analytics;
using System.Collections.Generic;
using UnityEngine;

public class Trap : MonoBehaviour
{
    public float slowSpeed = 0.04f;
    private float originalSpeed;

    private bool trapOn = false; //for use when speed pick up is on and goes over the trap 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerMouse player = collision.GetComponent<PlayerMouse>();

            if (player.speedBoosted) //so that the trap doesnt effect when speedboosted 
                return; 

            Dictionary<string, object> data = new Dictionary<string, object>()
            {
                {"PosX", (transform.position.x)},
                {"PosY", (transform.position.y)}
            };
            AnalyticsManager.SendCustomEvent("TrapHit", data);

            originalSpeed = player.catchUpSpeed;
            player.catchUpSpeed = slowSpeed;

            trapOn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (trapOn)
        {
            if (collision.CompareTag("Player"))
            { 
                collision.GetComponent<PlayerMouse>().catchUpSpeed = originalSpeed;

                trapOn = false;
            }
        }
    }
}
