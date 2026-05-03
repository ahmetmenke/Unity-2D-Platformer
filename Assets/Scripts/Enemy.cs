using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 1f; // Düşmanın hızı [00:02:56]
    public Transform[] Points; // Devriye noktaları
    private int i; // Şu anki hedef noktanın indeksi

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>(); // [00:02:22]
        
        // İlk noktaya yerleştir
        if (Points.Length > 0)
        {
            transform.position = Points[0].position;
        }
    }

    void Update()
    {
        // Hedefe yaklaştığında bir sonraki noktaya geç [00:02:04]
        if (Vector2.Distance(transform.position,Points[i].position) < 0.25f)
        {
            i++;
            if (i == Points.Length)
            {
                i = 0;
            }
        }

        // Düşmanı hareket ettir [00:02:40]
        transform.position = Vector2.MoveTowards(transform.position, Points[i].position, speed * Time.deltaTime);

        // --- Yön Çevirme (Flip) --- [00:02:29]
        // Hedef noktanın konumuna göre sprite'ı otomatik çevirir
        spriteRenderer.flipX = transform.position.x - Points[i].position.x < 0;
    }
}