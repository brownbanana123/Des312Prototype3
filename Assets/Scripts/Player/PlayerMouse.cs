using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMouse : MonoBehaviour
{
    public AudioSource timerAudio; 
    public AudioSource bellAudio; //timer and bell for the speed pickup to signify limited time and when it ends

    public AudioClip timerSound;
    public AudioClip bellSound;
    
    Rigidbody2D rb;
    Vector2 mousePosition;

    public float catchUpSpeed; // speed that the player tries to catch up to the mouse essentially CURRENT move speed 

    private float normalSpeed;

    public bool speedBoosted = false; //active for length of speed pickup
    public float speedTimer = 0f; //timer for speedboost 
    public float speedBoostTime = 4f; //total time speed boost lasts

    private SpriteRenderer sprite;
    private Color originalColour;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        normalSpeed = catchUpSpeed;

        sprite = GetComponent<SpriteRenderer>();
        originalColour = sprite.color;
    }

    void Update()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (speedBoosted) 
        {
            speedTimer += Time.deltaTime;

            if (speedTimer >= speedBoostTime) //once timer reaches 4 seconds the speed boost stops 
            {
                catchUpSpeed = normalSpeed;
                speedBoosted = false;
                speedTimer = 0f;

                sprite.color = originalColour;
                timerAudio.Stop();
                bellAudio.PlayOneShot(bellSound); //signify end of speed/invinc
            }
        }
    }

    void FixedUpdate() 
    {
        Vector2 newPosition = Vector2.MoveTowards(rb.position,mousePosition, catchUpSpeed);
        rb.MovePosition(newPosition);
    }

    public void SpeedBoost(float speedIncrease) //function to increase speed when called 
    {
        catchUpSpeed = normalSpeed + speedIncrease;

        speedBoosted = true;
        speedTimer = 0f; //actual timer that adjusts speed

        sprite.color = Color.yellow;

        timerAudio.clip = timerSound; // start timer SOUND when effect starts
        timerAudio.loop = true;
        timerAudio.Play();
    }
}
