using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    // Start is called before the first frame update// Boruların sola hareket hızı
    public float moveSpeed = 3f;

    void Update()
    {
        // Boruyu her frame'de sola doğru hareket ettir.
        // Time.deltaTime, hareketin bilgisayar hızından bağımsız, saniyede belirlenen hızda olmasını sağlar.
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Boru ekranın solundan tamamen çıktığında yok et.
        // Bu, performansı korumak için önemlidir. (Örn: -10 biriminden küçükse yok et)
        if (transform.position.x < -10f) 
        {
            Destroy(gameObject);
        }
    }
}
