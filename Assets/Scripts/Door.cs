using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour
{
    public float distance = 0;
    public float speed = 0;

    private Vector3 closedPosition;
    private Vector3 openedPosition;
    private bool isOpen = false;

    private NavMeshObstacle obstacle;


    
    void Start()
    {
        obstacle = GetComponent<NavMeshObstacle>();

        closedPosition = transform.position;
        openedPosition = closedPosition + transform.up * distance;
    }

    // Update is called once per frame
    void Update()
    {
        if (isOpen)
        { 
            transform.position = Vector3.MoveTowards(transform.position, openedPosition, speed * Time.deltaTime);
        }
    }

    public void OpenDoor()
    { 
        isOpen = true;
        obstacle.enabled = false;
    }
}
