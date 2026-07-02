using UnityEngine;

public class spike : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Jika yang menabrak duri adalah Player
        if (other.CompareTag("Player"))
        {
            // Suruh Player untuk menjalankan fungsi Die()
            other.GetComponent<PlayerHealth>().Die();
        }
    }
}