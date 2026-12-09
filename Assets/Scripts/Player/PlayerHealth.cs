using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Abertay.Analytics;

public class PlayerHealth : MonoBehaviour
{
    private SpriteRenderer sprite;
    public float damageFlickerSpeed = 5f;

    public GameObject DeathScreen;

    public AudioSource damageAudio;
    public AudioClip damageSound;
    public AudioSource deathAudio;
    public AudioClip deathSound;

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

        sprite = GetComponent<SpriteRenderer>();
    }
    void Update()
    {
        if (invincible)
        {
            invincibleTimer += Time.deltaTime;

            if (!GetComponent<PlayerMouse>().speedBoosted)
            {
               if (Mathf.PingPong(invincibleTimer * damageFlickerSpeed, 1f) > 0.5f) //using the PingPong implemented into my game from Ketra Games tutorial https://www.youtube.com/watch?v=DVSBkN37MR0&t=7s
                {
                    sprite.color = new Color(1f, 0.4f, 0.4f);             //Color.red;
                    }
               else
                    {
                        sprite.color = Color.white; //should flicker between default white and red when in that taken damage period
                    }
                
            }


            if (invincibleTimer > invincibilityTime) 
                {
                    invincible = false;
                    invincibleTimer = 0;

                if (!GetComponent<PlayerMouse>().speedBoosted) //just to make sure that it ends on white 
                {
                    sprite.color = Color.white;
                }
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
        damageAudio.PlayOneShot(damageSound); //THIS IS THE ONE ONE SEPERATE GAME OBJECT IN DEATHSTUFF 
        healthBar.value = health;
        invincible = true;

        if (health <= 0)
        {
            deathAudio.PlayOneShot(deathSound);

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
