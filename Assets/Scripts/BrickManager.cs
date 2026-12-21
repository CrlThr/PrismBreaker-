using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;

public class BrickManager : MonoBehaviour
{
    public static BrickManager Instance { get; private set; }

    [Header("Setup")]
    [SerializeField] private BrickController brickPrefab;
    [SerializeField] private Transform bricksContainer; 
    [SerializeField] private Vector2 startPosition = new Vector2(-5.5f, 3.5f);
    [SerializeField] private Vector2 spacing = new Vector2(1.45f, 0.65f);

    [Header("Generation mode")]
    [SerializeField] private bool useRandomColors = false;
    [SerializeField]
    private Color[] palette =
    {
        Color.cyan,
        Color.green,
        Color.yellow,
        new Color(1f,0.45f,0.1f),
        Color.red
    };


    [Header("Level Pattern('.' = empty, '1' -'3' = hits, 'R' = random)")]
    [SerializeField] private string[] levelPattern =
    {
        "1122332211",
        "1223333221",
        "1112222111",

    };

    public event Action OnAllBricksCleared; // Event triggered when all bricks are cleared

    private readonly List<BrickController> _activeBricks = new List<BrickController>();
    private bool _levelClearedInvoked;
    public int RemainingBricks => _activeBricks.Count;

    private void Awake()
    {
        // Singleton pattern to ensure only one instance of BrickManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    private void OnEnable()
    {
        BrickController.OnBrickDestroyed += HandleBrickDestroyed;
    }

    private void OnDisable()
    {
        BrickController.OnBrickDestroyed -= HandleBrickDestroyed;
    }


    private void Start()
    {
        BuildLevel(); 
    }

    public void BuildLevel()
    {
        ClearExistingBricks(); // Clear any existing bricks before building a new level
        _levelClearedInvoked = false;

        if (brickPrefab == null || levelPattern == null || levelPattern.Length == 0)
            return;
        Transform parent = bricksContainer != null ? bricksContainer : transform; // Use bricksContainer if assigned, otherwise use the current transform

        for (int row = 0; row < levelPattern.Length; row++)
        {
            string line = levelPattern[row];
            for (int col = 0; col < line.Length; col++)
            {
                char symbol = line[col];
                if (symbol == '.' || symbol == ' ') continue; // Skip empty spaces

                int hits = ParseHits(symbol);
                Vector3 pos = new Vector3
                    (startPosition.x + col * spacing.x,
                    startPosition.y - row * spacing.y,
                    0f
                );

                BrickController brick = Instantiate(brickPrefab, pos, Quaternion.identity, parent);
                Color chosenColor = PickColor(hits);
                brick.Initialize(hits, chosenColor);
                _activeBricks.Add(brick);

            }
        }
    }

    private int ParseHits(char symbol)
    {
        if (symbol == 'R') return UnityEngine.Random.Range(1, 4);
        if (char.IsDigit(symbol)) return Mathf.Clamp(symbol - '0', 1, 5);
        return 1;
    }

    private Color PickColor(int hits)
    {
        if (palette == null || palette.Length == 0) return Color.white;
        if (useRandomColors) return palette[UnityEngine.Random.Range(0, palette.Length)];
        return palette[Mathf.Clamp(hits - 1, 0, palette.Length - 1)];
    }

    private void HandleBrickDestroyed(BrickController brick, int points)
    {
        _activeBricks.Remove(brick);

        if (_activeBricks.Count <= 0 && !_levelClearedInvoked)
        {
            _levelClearedInvoked = true;
            OnAllBricksCleared?.Invoke();
        }
    }

    private void ClearExistingBricks()
    {
        Transform parent = bricksContainer != null ? bricksContainer : transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
        _activeBricks.Clear();
    }


}



