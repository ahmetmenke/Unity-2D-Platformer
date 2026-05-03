using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f; // Platformun hareket hızı [00:02:31]
    public Transform[] points; // Platformun gideceği noktalar dizisi [00:02:39]
    private int i; // Şu anki hedef noktanın indeksi [00:02:51]

    void Start()
    {
        // Oyun başında platformu ilk noktaya yerleştir [00:02:51]
        transform.position = points[0].position;
    }

    void Update()
    {
        // Platform ile hedef nokta arasındaki mesafeyi kontrol et [00:03:13]
        if (Vector2.Distance(transform.position, points[i].position) < 0.01f)
        {
            i++; // Bir sonraki noktaya geç [00:03:21]
            if (i == points.Length) // Eğer son noktaya ulaşıldıysa başa dön [00:03:21]
            {
                i = 0;
            }
        }

        // Platformu hedef noktaya doğru hareket ettir [00:03:28]
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    // Karakter platforma bindiğinde onu platformun "çocuğu" yap (Böylece beraber hareket ederler) [00:04:22]
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) // Karakterin Tag'inin "Player" olduğundan emin ol [00:04:22]
        {
            collision.transform.SetParent(transform);
        }
    }

    // Karakter platformdan indiğinde bağı kopar [00:04:38]
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}