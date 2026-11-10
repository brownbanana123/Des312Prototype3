using UnityEngine;

public class Trap : MonoBehaviour
{
    public float slowSpeed = 0.04f;
    private float originalSpeed;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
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
