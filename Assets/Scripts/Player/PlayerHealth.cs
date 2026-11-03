using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float health = 100;
    public float maxHealth = 100;

    public Slider healthBar;

    private bool invincible = false;
    private float invincibleTimer;
    public float invincibility = 1.5f;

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

            if (invincibleTimer > invincibility) 
            {
                invincible = false;
                invincibleTimer = 0;
            }
        }
    }
    public void TakeDamage(float damage)
    {
        if (invincible)
            return;

        health -= damage;
        healthBar.value = health;

        invincible = true;

        if (health <= 0)
        {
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
