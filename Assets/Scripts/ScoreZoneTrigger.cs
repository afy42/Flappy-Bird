using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreZoneTrigger : MonoBehaviour
{
   private bool hasScored = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Bir Çarpışma Oldu: " + other.gameObject.name); // Hangi objenin çarptığını gör.
        // Kuşun Tag'i "Player" ise ve daha önce puan alınmadıysa
        if (other.CompareTag("Player") && !hasScored)
        {
            // GameManager'daki puan artırma metodunu çağır.
            GameManager.Instance.IncreaseScore();
            hasScored = true;
        }
    }
}
