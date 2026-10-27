using Unity.VisualScripting;
using UnityEngine;

public class LevelComplete : MonoBehaviour
{
    public GameObject LevelCompleteScreen;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        LevelCompleteScreen.SetActive(true);
        Time.timeScale = 0;
    }

}
