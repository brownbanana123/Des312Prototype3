using UnityEngine;
using TMPro;

public class PressurePlate : MonoBehaviour
{
    public Door door;
    public TMP_Text doorText;

    public float textTime;

    private float timer;
    private bool showText;

    void Update()
    {
        if (showText)
        {
            timer += Time.deltaTime;

            if (timer >= textTime)
            { 
                doorText.gameObject.SetActive(false);
                showText = false;
                timer = 0;  
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        door.OpenDoor();

        doorText.gameObject.SetActive(true);

        showText = true;
        timer = 0;
    }

}
