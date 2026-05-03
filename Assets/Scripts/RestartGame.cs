using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartGame : MonoBehaviour
{
    public void LoadCurrentScene()
    {
        Time.timeScale = 1f; // Oyunu tekrar hareketlendirir [00:02:40]
        SceneManager.LoadScene("Demo"); // Sahnenin isminin "Demo" olduğundan emin ol! [00:02:45]
    }
}