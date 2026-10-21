using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMouse : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 mousePosition;
    public float catchUpSpeed = 0.12f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition); 
    }

    void FixedUpdate() 
    {
        Vector2 newPosition = Vector2.MoveTowards(rb.position,mousePosition, catchUpSpeed);
        rb.MovePosition(newPosition);
    }
    
}
