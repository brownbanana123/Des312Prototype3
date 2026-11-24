using UnityEngine;

public class DisappearingDoor : MonoBehaviour
{
    public void OpenDoor() //self explanatory i reckon
    {
        gameObject.SetActive(false);
    }
}
