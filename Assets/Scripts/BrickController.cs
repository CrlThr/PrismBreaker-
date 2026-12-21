using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))] // Ensure the GameObject has a BoxCollider2D and SpriteRenderer
public class BrickController : MonoBehaviour
{
    [Header("Brick Settings")]
    [SerializeField] private int maxHits = 1;
    [SerializeField] private int points = 100;

    [Header("Visual Feedback Settings")]
    [SerializeField] private Color[] hitColors;
    [SerializeField] private float minBrightness = 0.45f; 
    [SerializeField] private float flashDuration= 0.08f; 

    public static event Action<BrickController, int> OnBrickDestroyed; // Event triggered when a brick is destroyed, passing the brick and points

    private int currentHits;
    private SpriteRenderer spriteRenderer;
    private bool isDestroyed;
    private Color baseColor = Color.white;
    private Coroutine flashRoutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHits = Mathf.Max(1, maxHits);
        baseColor = spriteRenderer.color; 
        UpdateVisual();

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed) return; // Ignore collisions if the brick is already destroyed

        bool isBall = collision.gameObject.CompareTag("Ball") || collision.gameObject.name == "Ball"; 
        if (!isBall) return;

        currentHits--;

        if (currentHits <= 0)
        {
            isDestroyed = true;
            OnBrickDestroyed?.Invoke(this, points); // Trigger the event with the brick and points
            Destroy(gameObject);
            return;
        }

        UpdateVisual(); // Update the brick's visual representation based on the current hits
        TriggerHitFlash(); // Trigger the flash effect to indicate a hit

    }

    private void UpdateVisual()
    {
        if (spriteRenderer == null || hitColors == null || hitColors.Length == 0)
            return;

        if (hitColors != null && hitColors.Length > 0)
        {
            int index = Mathf.Clamp(currentHits - 1, 0, hitColors.Length - 1);
            spriteRenderer.color = hitColors[index];
            return;
        }
        // If no hitColors are defined, adjust the brightness of the base color based on the current hits
        float ratio = maxHits > 1 ? (float)currentHits / maxHits : 1f;
        float brightness = Mathf.Lerp(minBrightness, 1f, ratio);

        Color shaded = baseColor * brightness;
        shaded.a = baseColor.a;
        spriteRenderer.color = shaded;
    }

    private void TriggerHitFlash() // Trigger a brief flash effect to indicate the brick was hit
    {
        if (!gameObject.activeInHierarchy || spriteRenderer == null)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine() // Coroutine to handle the flash effect when the brick is hit
    {
        Color previous = spriteRenderer.color;
        spriteRenderer.color = Color.Lerp(previous, Color.white, 0.65f);
        yield return new WaitForSeconds(flashDuration);
        UpdateVisual();
        flashRoutine = null;
    }

    public void Initialize(int hits, Color color)
    {
        maxHits = Mathf.Max(1, hits);
        currentHits = maxHits;
        isDestroyed = false;
        baseColor = color;

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = color;

        UpdateVisual(); 
    }

}
