using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;


public class LivesUIControllers : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text livesText;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button restartButton;


    private void Awake()
    {
        if(gameOverPanel != null)
            gameOverPanel.SetActive(false); // Ensure the game over panel is hidden at the start

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame); // Add listener to the restart button
    }

    private void OnEnable()
    {
        if (LifeSystem.Instance == null) return; 

        LifeSystem.Instance.OnLivesChanged += UpdateLivesText;
        LifeSystem.Instance.OnGameOver += ShowGameOver;

        // Initialize the lives text at the start
        UpdateLivesText(LifeSystem.Instance.CurrentLives);
        if(gameOverPanel != null)
            gameOverPanel.SetActive(LifeSystem.Instance.IsGameOver); 
    }

    private void OnDisable()
    {
        if (LifeSystem.Instance == null) return;

        LifeSystem.Instance.OnLivesChanged -= UpdateLivesText;
        LifeSystem.Instance.OnGameOver -= ShowGameOver;
    }

    private void UpdateLivesText(int lives)
    {
        if (livesText != null)
            livesText.text = $"Lives: {lives}";
    }

    private void ShowGameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true); // Show the game over panel
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        LifeSystem.Instance.ResetGame(); // Reset the life system
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false); // Hide the game over panel
    }
}
