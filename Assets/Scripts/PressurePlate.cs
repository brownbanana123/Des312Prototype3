using UnityEngine;
using TMPro;
using System.Collections.Generic;
using Abertay.Analytics;

public class PressurePlate : MonoBehaviour
{
    public EnemySpawn EnemySpawnPoints; //passing in from enemyspawn to do with the starting plate


    public GameObject tutorialText;

    public Door[] doors; //for normal sliding doors 
    public DisappearingDoor[] disappearingDoors; //for start doors 
    public TMP_Text doorText;

    public AudioSource audioSource;
    public AudioClip plateSound;

    public GameObject enemy;

    public float textTime;

    private float timer; //text on screen timer
    private bool showText;
    private bool hasBeenPressed; //for starting plate
    public bool onlyOnce; //for the starting plate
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


        if (onlyOnce && hasBeenPressed) //janky fix for the start plate being pressed and needing it to work different than other fixes
            return;

        if (onlyOnce)
            tutorialText.gameObject.SetActive(false);
            hasBeenPressed = true;

        audioSource.PlayOneShot(plateSound); //Audio is here so that the start plate one can only play once. used GameDevBeginner tutorial for audio as have not really used audio in unity https://www.youtube.com/watch?v=p8KswsmGlpc

        if (!onlyOnce) //so that multiple logs of starting plate cant be activated and logged in spreadsheet
        {
                Dictionary<string, object> data = new Dictionary<string, object>()
            {
                {"Plate", gameObject.name},
            };
                AnalyticsManager.SendCustomEvent("PlateActivated", data);
        }

        foreach (Door door in doors) //for my main opening doors that open and COULD close again
        {
            door.OpenDoor();
        }
        foreach (DisappearingDoor door in disappearingDoors) //for spawn doors that disappear upon pressing start plate
        {
            door.OpenDoor();
        }
        if (enemy != null && EnemySpawnPoints != null) //for activating enemy (works for the starting plate as you need to press that to leave start room)
        {
            EnemySpawnPoints.EnemySpawnpoint(); //calls the enemy to spawn on one of 5 assigned points at random
            enemy.SetActive(true); //turn on enemy at start of ggame 
        }


        



        doorText.gameObject.SetActive(true);

        showText = true;
        timer = 0;
    }

}
