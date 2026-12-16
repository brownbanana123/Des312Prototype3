using UnityEngine;
using UnityEngine.AI;

public class Door : MonoBehaviour
{
    public Enemy enemy;

    public float distance = 0;
    public float speed = 0;

    public AudioSource audioSource;
    public AudioClip doorSound;

    public bool stayOpen = false;   //for deciding if the door is to close after amount of time
    public float closeDelay = 0;    //delay before door starts closing IF stayOpen is false

    private Vector3 closedPosition; 
    private Vector3 openedPosition;
    
    private bool isOpen = false; //for the function of door opening 
    private float closeTimer = 0f; 

    private NavMeshObstacle obstacle;

    private bool checkHasOpened = false; //for making sure doors only increase speed once
    void Start()
    {
        obstacle = GetComponent<NavMeshObstacle>(); //this is a component of nav mesh that makes the enemy see anything marked as an obstacle like a tilemap collision wall

        closedPosition = transform.position; //where the door starts
        openedPosition = closedPosition + transform.up * distance; //where door ends up
    }

    // Update is called once per frame
    void Update()
    {
        if (isOpen)
        {
            transform.position = Vector3.MoveTowards(transform.position, openedPosition, speed * Time.deltaTime);
            if (!stayOpen && Vector3.Distance(transform.position, openedPosition) < 0.01f) //this is so the door doesnt start shutting again before its fully open 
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
        if (!isOpen) 
        {
            if (audioSource != null && doorSound != null) //addded due to issue with final build not opening final doors haha. 
            {
                audioSource.PlayOneShot(doorSound);
            }
            if (!checkHasOpened)
            {
                if (enemy != null) //this shouldnt need the enemy!= null but just incase something goes wrong and it somehow turns off a failsafe
                {
                    enemy.SpeedIncrease();
                }
                checkHasOpened = true;
            }
        }
        isOpen = true;
        closeTimer = 0f;
        obstacle.enabled = false;
    }
}
