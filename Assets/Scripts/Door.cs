using UnityEngine;
using UnityEngine.AI;
using UnityPipeline.Microsoft.CodeAnalysis.CSharp.Syntax;

public class Door : MonoBehaviour
{
    public float distance = 0;
    public float speed = 0;

    public bool stayOpen = false;
    public float closeDelay = 0;

    private Vector3 closedPosition;
    private Vector3 openedPosition;
    
    private bool isOpen = false;
    private float closeTimer = 0f;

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
            if (!stayOpen && Vector3.Distance(transform.position, openedPosition) < 0.01f)
            {
                closeTimer += Time.deltaTime;
                
                if (closeTimer >= closeDelay)
                {
                    isOpen = false;
                    closeTimer = 0f;
                    obstacle.enabled = true;

                }
            }
        }
        else 
        {
            transform.position = Vector3.MoveTowards(transform.position, closedPosition, speed * Time.deltaTime);
        }
    }

    public void OpenDoor()
    { 
        isOpen = true;
        closeTimer = 0f;
        obstacle.enabled = false;
    }
}
