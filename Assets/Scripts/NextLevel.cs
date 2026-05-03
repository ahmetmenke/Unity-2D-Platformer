using UnityEngine;
using UnityEngine.SceneManagement; // Bu satırı unutma!

public class NextLevel: MonoBehaviour // Sınıf ismi NextLevel olmalı
{
    // Videoda [01:03] saniyesindeki gibi değişkeni tanımla
    public string nextLevelName; 

    // Videoda [01:12] saniyesindeki gibi fonksiyonu tanımla
    public void LoadNextLevel()
    {
        Time.timeScale = 1f; // Oyunu dondurmaktan kurtarır [02:40]
        SceneManager.LoadScene(nextLevelName); // İsmi yazılan sahneye gider [01:12]
    }
}