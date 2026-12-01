using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Abertay.Analytics;

public class PlayerHealth : MonoBehaviour
{
    public GameObject DeathScreen;

    public float health = 100;
    public float maxHealth = 100;

    public Slider healthBar;

    private bool invincible = false; //if player is invincible
    private float invincibleTimer; //how long elapsed player has been invincible for
    public float invincibilityTime = 1.5f; //customise time player stays invincible

    void Start()
    {
        health = maxHealth;

        healthBar.maxValue = maxHealth;
        healthBar.value = health;
    }
    void Update()
    {
        if (invincible)
        {
            invincibleTimer += Time.deltaTime;

            if (invincibleTimer > invincibilityTime) 
            {
                invincible = false;
                invincibleTimer = 0;
            }
        }
    }
    public void TakeDamage(float damage)
    {
        if (invincible) //stops damage being taken if invincible is true  
            return;

        if (GetComponent<PlayerMouse>().speedBoosted)
            return;

        Dictionary<string, object> data = new Dictionary<string, object>()
            {
                {"PosX", (transform.position.x)},
                {"PosY", (transform.position.y)}
            };
        AnalyticsManager.SendCustomEvent("EnemyHitPosition", data);

        health -= damage;
        healthBar.value = health;

        invincible = true;

        if (health <= 0)
        {
            DeathScreen.SetActive(true);
            Time.timeScale = 0;
            Destroy(gameObject);
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
     

            TakeDamage(20);
        }

    }
}
