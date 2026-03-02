using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{

    public static int score = 0;
    public Text scoreText;

    public GameObject winText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScoreText();
    }
    public void AddScore(int amount){
        score += amount;
        UpdateScoreText();
    }
    void UpdateScoreText(){
        scoreText.text = "Score: " + score;
        CheckWinCondition();
    }

    public void CheckWinCondition(){
        if (score >= 1){
            winText.SetActive(true);
        }
    }
}
