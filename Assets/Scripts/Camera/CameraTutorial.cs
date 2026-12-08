using TMPro;
using UnityEngine;

public class CameraTutorial : MonoBehaviour
{
    public GameObject startPlate;
    public TMP_Text tutorialText;
    public bool pressedA;
    public bool pressedW;
    public bool pressedS;
    public bool pressedD; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPlate.SetActive(false);

        tutorialText.text = ("Try Use WASD to move the camera!");
    }
    private void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            pressedW = true;
        }
        if (Input.GetKey(KeyCode.A))
        {
            pressedA = true;
        }
        if (Input.GetKey(KeyCode.S))
        {
            pressedS = true;
        }
        if (Input.GetKey(KeyCode.D))
        {
            pressedD = true;
        }
        if (pressedA && pressedS && pressedD && pressedW)
        { 
            startPlate.SetActive (true);

            tutorialText.text = ("Interact with the Pressure Plate to begin the Game!");

            enabled = true;
        }
    }
    
}
