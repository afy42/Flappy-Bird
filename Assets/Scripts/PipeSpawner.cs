using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
  // Inspector'dan sürükleyeceğimiz Boru Prefab'ı.
  public GameObject pipePrefab; 
    public float spawnRate = 2f; 
    
    // **YENİ:** Boru çifti arasındaki sabit boşluk. (Inspector'dan ayarla)
    public float pipeGapSize = 3.5f; 
    
    // **YENİ:** Boru orta noktasının alabileceği minimum ve maksimum Y pozisyonları.
    public float minY = -2f; // Örn: Boruların en alçak olabileceği Y pozisyonu
    public float maxY = 3f;  // Örn: Boruların en yüksek olabileceği Y pozisyonu

    private float nextSpawnTime = 0f; 

    void Update()
    {
        if (Time.time > nextSpawnTime)
        {
            SpawnPipe();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnPipe()
    {
        // 1. minY ve maxY arasında rastgele bir Y pozisyonu seç.
        float randomY = Random.Range(minY, maxY);

        // 2. Boruyu üret ve pozisyonu ata.
        // randomY: Burası boru çiftinin orta noktası (kuşun geçeceği yer) olacak.
        Instantiate(pipePrefab, new Vector3(transform.position.x, randomY, 0), Quaternion.identity);
    }
}
