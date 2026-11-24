using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMouse : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 mousePosition;

    public float catchUpSpeed; // speed that the player tries to catch up to the mouse essentially CURRENT move speed 

    private float normalSpeed;

    public bool speedBoosted = false; //active for length of speed pickup
    public float speedTimer = 0f; //timer for speedboost 
    public float speedBoostTime = 4f; //total time speed boost lasts

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        normalSpeed = catchUpSpeed;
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
        speedTimer = 0f; 
    }
}
