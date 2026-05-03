using UnityEngine;
using TMPro; // UI yazılarını kontrol etmek için gerekli [00:01:25]

public class Coin : MonoBehaviour
{
    // Bu altının kaç puan vereceği (Inspector'dan Bronz/Gümüş için değiştirebilirsin) [00:04:37]
    public int coinsToGive = 1; 

    // Puanın yazılacağı UI metni
    private TextMeshProUGUI coinText;

    void Start()
    {
        // Sahnedeki "coin text" etiketli objeyi bul ve içindeki yazı bileşenini al [00:02:01]
        GameObject coinTextObject = GameObject.FindWithTag("coin text");
        
        if (coinTextObject != null)
        {
            coinText = coinTextObject.GetComponent<TextMeshProUGUI>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Eğer çarpan şey oyuncu ise
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();

            if (player != null)
            {
                // Oyuncunun altın sayısını artır [00:04:46]
                player.coins += coinsToGive;

                // Ekrandaki yazıyı güncelle [00:01:41]
                if (coinText != null)
                {
                    coinText.text = player.coins.ToString();
                }
            }

            // Altını sahneden sil
            Destroy(gameObject);
        }
    }
}