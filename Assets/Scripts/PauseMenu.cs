using UnityEngine;
using UnityEngine.SceneManagement; // Sahne geçişi için gerekli [00:02:35]

public class PauseMenu : MonoBehaviour
{
    // Videoda [00:01:40] saniyesinde tanımlanan değişken
    public GameObject container; 

    void Update()
    {
        // Klavyeden Escape tuşuna basıldığında [00:01:48]
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        container.SetActive(true); // Menüyü gösterir [00:02:00]
        Time.timeScale = 0f;       // Oyunu durdurur [00:02:01]
    }

    // Resume (Devam Et) butonu için fonksiyon [00:02:08]
    public void ResumeButton()
    {
        container.SetActive(false); // Menüyü kapatır [00:02:16]
        Time.timeScale = 1f;        // Oyunu devam ettirir [00:02:17]
    }

    // Ana Menü butonu için fonksiyon [00:02:29]
    public void MainMenuButton()
    {
        // Ana menü sahnesinin adını tırnak içine yazmalısın [00:02:40]
        SceneManager.LoadScene("MainMenu"); 
    }
}