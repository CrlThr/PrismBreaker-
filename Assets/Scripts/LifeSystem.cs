using System;
using UnityEngine;

public class LifeSystem : MonoBehaviour
{
    public static LifeSystem Instance { get; private set; }

    [Header("Lives")]
    [SerializeField] private int startingLives = 3; // initial number of lives

    public int CurrentLives { get; private set; } // current number of lives
    public bool IsGameOver { get; private set; } // flag to indicate if the game is over

    public event Action<int> OnLivesChanged; // event triggered when lives change
    public event Action OnGameOver; // event triggered when the game is over


    private void Awake()
    {
        // Singleton pattern to ensure only one instance of LifeSystem exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
       
    }

    private void Start()
    {
        ResetGame(); 
    }

    public void ResetGame()
    {
        CurrentLives = startingLives;
        IsGameOver = false;
        OnLivesChanged?.Invoke(CurrentLives);
        Debug.Log($"Lives : {CurrentLives}");
    }

    public void LoseLife()
    {
        if (IsGameOver) return;
        
        CurrentLives = Mathf.Max(0, CurrentLives - 1);
        OnLivesChanged?.Invoke(CurrentLives);
        Debug.Log($"Life lost ! Remaining lives: {CurrentLives}");

        if ( CurrentLives <= 0)
        {
            IsGameOver = true;
            Debug.Log("Game Over !");
            OnGameOver?.Invoke();
        }
    }
}
