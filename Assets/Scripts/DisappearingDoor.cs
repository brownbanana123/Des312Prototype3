using UnityEngine;

public class DisappearingDoor : MonoBehaviour
{
    public void OpenDoor() 
    {
        gameObject.SetActive(false);
    }
}
