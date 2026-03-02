using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 1;

    public float rotationSpeed;
    void OnTriggerEnter(Collider other){
        if (other.CompareTag("Player")){
            ScoreManager[] scoreManager = FindObjectsByType<ScoreManager>(FindObjectsSortMode.None);
            scoreManager[0].AddScore(coinValue);
            Destroy(gameObject);
        }
    }
    void FixedUpdate(){
        transform.Rotate(0, rotationSpeed, 0);
    }
}
