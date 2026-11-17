using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMouse : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 mousePosition;

    public float catchUpSpeed;

    private float normalSpeed;

    public bool speedBoosted = false;
    public float speedTimer = 0f;
    public float speedBoostTime = 4f;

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

            if (speedTimer >= speedBoostTime) 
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

    public void SpeedBoost(float speedIncrease) 
    {
        catchUpSpeed = normalSpeed + speedIncrease;

        speedBoosted = true;
        speedTimer = 0f; 
    }
}
