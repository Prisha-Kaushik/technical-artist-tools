using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Text scoreText;
    public GameObject particlePrefab;
    int score = 0;
    bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        if (scoreText) scoreText.text = $"Score: {score}";
    }

    public void PlayerHit(Vector3 position)
    {
        isGameOver = true;
        if (particlePrefab) Instantiate(particlePrefab, position, Quaternion.identity);
        if (scoreText) scoreText.text += "  — Game Over";
        // Optionally stop spawners, freeze objects
        Time.timeScale = 0.5f;
    }
}