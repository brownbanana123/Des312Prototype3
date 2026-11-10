using System.Net.NetworkInformation;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    private Vector3 CameraPosition;
    
    [Header("Camera Settings")]
    
    public float CameraSpeed;

    private Camera mainCamera;

    private Bounds cameraBounds;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    void Start()
    {
        CameraPosition = this.transform.position;
        var height = mainCamera.orthographicSize;
        var width = height * mainCamera.aspect;

        var minX = Globals.WorldBounds.min.x + width;
        var maxX = Globals.WorldBounds.max.x - width;

        var minY = Globals.WorldBounds.min.y + height;
        var maxY = Globals.WorldBounds.max.y - height;
/*
 *      for when camera isnt going within bounds of the tilemap sprite
        Debug.Log("World Min: " + Globals.WorldBounds.min);
        Debug.Log("World Max: " + Globals.WorldBounds.max);

        Debug.Log("Cam MinX: " + minX + " MaxX: " + maxX);
        Debug.Log("Cam MinY: " + minY + " MaxY: " + maxY);
*/
        cameraBounds = new Bounds();
        cameraBounds.SetMinMax(
            new Vector3(minX, minY, 0.0f),
            new Vector3(maxX, maxY, 0.0f)

            );
    }


    void LateUpdate() //was made late update to help with player jittering when camera was moving and helped slightly
    {
        if (Input.GetKey(KeyCode.W))
        {
            CameraPosition.y += CameraSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S)) 
        {
            CameraPosition.y -= CameraSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            CameraPosition.x += CameraSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.A))
        {
            CameraPosition.x -= CameraSpeed * Time.deltaTime;
        }

        CameraPosition.x = Mathf.Clamp(CameraPosition.x, cameraBounds.min.x, cameraBounds.max.x);
        CameraPosition.y = Mathf.Clamp(CameraPosition.y, cameraBounds.min.y, cameraBounds.max.y);

        this.transform.position = CameraPosition;
    }

}
