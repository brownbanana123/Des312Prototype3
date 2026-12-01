using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelRestart : MonoBehaviour
{
    public TMP_Text timerText;
    public bool levelCompleted;
    public void Start()
    {
        float time = Time.timeSinceLevelLoad;

        int minutes = (int)(time / 60);
        int seconds = (int)(time % 60);

        if (levelCompleted)
        {
            timerText.text = string.Format("You escaped in {0:00}:{1:00}", minutes, seconds);
        }
        else
        { 
            timerText.text = string.Format("You survived for {0:00}:{1:00}", minutes, seconds);
        }

    }
    public void Restart()
    { 
        Time.timeScale = 1f;  

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Exit()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR //From GDT Solutions tutorials for exiting the game
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
