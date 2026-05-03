using UnityEngine;
using UnityEngine.SceneManagement; // Sahneleri yüklemek için şart [00:02:25]

public class MainMenu : MonoBehaviour
{
    // Videoda [00:02:32] saniyesinde oluşturulan Başlat fonksiyonu
    public void StartGame()
    {
        // "Demo" senin ilk sahnenin adı olmalı. 
        // Videoda "game scene" diyor ama sen kendi sahne adını yazmalısın [00:02:54]
        SceneManager.LoadScene("Demo"); 
    }

    // Videoda [00:02:35] saniyesinde oluşturulan Çıkış fonksiyonu
    public void QuitGame()
    {
        Debug.Log("Oyundan çıkıldı!"); // Unity içinde çalıştığını anlamak için [00:03:08]
        Application.Quit(); // Gerçek oyunda uygulamayı kapatır
    }
}