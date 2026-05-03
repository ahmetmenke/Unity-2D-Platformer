using UnityEngine;

public class Flag : MonoBehaviour
{
    public GameObject winUI; // Kazandın ekranını buraya sürükleyeceğiz

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Time.timeScale = 0f; // Oyunu dondurur [00:01:00]
            winUI.SetActive(true); // Kazandın ekranını açar [00:01:05]
        }
    }
}