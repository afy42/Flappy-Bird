using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
   // Singleton deseni (Skor Tetikleyicisi'nin kolay erişimi için)
    public static GameManager Instance;

    // SKOR YÖNETİMİ
    private int score = 0;
    public TextMeshProUGUI scoreText; // Inspector'dan UI Text'i sürükleyin.
    

// GAME OVER UI REFERANSLARI
    public GameObject gameOverPanel;         // Inspector'dan GameOverPanel'i sürükleyin.
    public TextMeshProUGUI finalScoreText;  // Inspector'dan FinalScoreText'i sürükleyin.
// ...
    // BORU ÜRETİMİ
    public GameObject pipePrefab; 
    public float spawnRate = 2f; 
    public float minY = -2.5f; // Boru orta noktası min Y pozisyonu
    public float maxY = 4.0f;  // Boru orta noktası max Y pozisyonu
    private float nextSpawnTime = 0f; 
    
    // OYUN DURUMU
    private bool isGameOver = false;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Oyunu başlatırken puanı sıfırla ve ekranda göster
        UpdateScoreDisplay();
    }

    void Update()
    {
        if (isGameOver) return; // Oyun bittiyse Update döngüsünü durdur.
        
        // BORU ÜRETİMİ KONTROLÜ
        if (Time.time > nextSpawnTime)
        {
            SpawnPipe();
            nextSpawnTime = Time.time + spawnRate;
        }
    }
public void GameOver()
{
  if (isGameOver) return; 
    
    isGameOver = true;
    Time.timeScale = 0f; 

    // Kontrol: Eğer panel atandıysa (null değilse), aktif hale getir!
    if (gameOverPanel != null)
    {
        gameOverPanel.SetActive(true); // Panel açılıyor
    }
    
    // 3. Son Skoru Güncelle
    if (finalScoreText != null)
    {
        finalScoreText.text = "SKORUN: " + score.ToString();
    }
    
    Debug.Log("Game Over! Son Skor: " + score);
}
public void RestartGame()
{
    // Time.timeScale'i normale döndür
    Time.timeScale = 1f; 
    
    // Sahneyi Yeniden Yükle: Mevcut sahnenin adını kullanır.
    // UnityEngine.SceneManagement kütüphanesini eklemeyi unutmayın!
    UnityEngine.SceneManagement.SceneManager.LoadScene(
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
    );
}
    // Başka scriptlerden (ScoreZoneTrigger) çağrılacak metot
    public void IncreaseScore()
    {
        if (isGameOver) return;
        
        score++;
        UpdateScoreDisplay();
        Debug.Log("Puan: " + score);
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    // ... Diğer GameManager metodları (Örn: GameOver metodu buraya gelecek)
    
    // BORU ÜRETME METODU
    void SpawnPipe()
    {
        float randomY = Random.Range(minY, maxY);
        Instantiate(pipePrefab, new Vector3(transform.position.x, randomY, 0), Quaternion.identity);
    }
}
