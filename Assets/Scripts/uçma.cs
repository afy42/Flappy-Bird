using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class uçma : MonoBehaviour
{
   // Zıplama gücümüzü Unity Inspector'dan kolayca ayarlayabileceğimiz değişken.
    // Başlangıç değeri 5.0f olarak ayarlandı, siz test ederek değiştirebilirsiniz.
    public float jumpForce = 5.0f;

    // Kuşun fizik motoru bileşeni (Rigidbody2D)
    private Rigidbody2D rb;

    void Start()
    {
        // Başlangıçta Rigidbody2D bileşenini alıyoruz.
        // Bu, koda her seferinde GetComponent() çağırmamak için daha verimli bir yöntemdir.
        rb = GetComponent<Rigidbody2D>();

        // Oyun başlar başlamaz kuşa hafifçe ileri doğru bir hız verebiliriz.
        // İsteğe bağlıdır, borular hareket ediyorsa buna gerek kalmayabilir.
        // rb.velocity = new Vector2(2f, 0f);
    }

    void Update()
    {
        // Kullanıcının ekrana tıkladığını veya boşluk tuşuna bastığını kontrol et.
        // (Input.GetMouseButtonDown(0) sol fare tıklamasıdır, mobil için ekrana dokunmaktır.)
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    void Jump()
    {
        // 1. Mevcut düşüş hızını sıfırla. Bu, zıplamanın her zaman aynı güçte olmasını sağlar.
        rb.velocity = Vector2.zero; 

        // 2. Kuşa yukarı yönde bir kuvvet uygula.
        // Vector2.up (0, 1) demektir. jumpForce ile çarpınca (0, jumpForce) kuvveti uygulanır.
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    // Oyun bittiğinde çağrılacak metod (ileride kullanmak için bir taslak)
    public void Die()
    {
        Debug.Log("Kuş Çarptı! Oyun Bitti.");
        // Burada kuşu dondurabilir veya sahneyi yeniden başlatabiliriz.
         //Time.timeScale = 0; // Oyunu durdurma
         GameManager.Instance.GameOver();
    }

    // Kuş bir nesneye çarptığında çalışır (Collider2D bileşeni gereklidir).
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Zemine veya borulara çarpınca Die() metodunu çağırabiliriz.
        // Ancak bu, oyunun bitmesi için boru/zemin collider'ına bağlıdır.
        Die(); 
    }
}
