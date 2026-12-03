using UnityEditor.Build.Content;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("Launch Settings")]
    [SerializeField] private float launchSpeed = 10f; // speed at which the ball is launched
    [SerializeField] private float maxBounceAngle = 70f; // maximum angle bounce at the vertical (70° = ricochet down on the wall) 
    

    [Header("References")]
    [SerializeField] private Transform ballAnchor; // reference to the ball's anchor point


    // --- Internal variables --- 

    private GameInputActions inputActions; 
    private Rigidbody2D rb;
    private bool isLaunched; // false if the ball is still attached to the paddle, true if it has been launched

    private void Awake()
    {
        inputActions = new GameInputActions();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        inputActions.Gameplay.Enable();
    }

    private void OnDisable()
    {
        inputActions.Gameplay.Disable();
    }

    private void Start()
    {
        ResetToAnchor(); // Ensure the ball starts at the anchor position
    }

    private void Update()
    {
        // Check if the ball is not launched and the launch button is pressed
        if (!isLaunched && inputActions.Gameplay.Launch.WasPressedThisFrame())
        {
            LaunchBall();
        }
    }

    private void FixedUpdate()
    {
       if (!isLaunched)
       {
         // if the ball is not launched, she follow ballAnchor
         if(ballAnchor != null)
            {
                rb.MovePosition(ballAnchor.position); 
            }
            rb.linearVelocity = Vector2.zero; // keep the ball stationary while attached to the paddle
            return;
        }

        // Ensure the ball maintains a consistent speed after launch
        // Collision and physics interactions may cause the ball to slow down, so we normalize its velocity and multiply by launchSpeed to maintain consistent speed
        if (rb.linearVelocity.sqrMagnitude > 0.0001f)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * launchSpeed;
        }
    }

    private void LaunchBall()
    {
        isLaunched = true;

        // Launch the ball in a diagonal direction (upwards and to the right) with a normalized vector
        // The direction vector is normalized to ensure consistent speed regardless of the angle
        Vector2 dir = new Vector2(0.25f, 1f).normalized;
        rb.linearVelocity = dir * launchSpeed;
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isLaunched) return; // Ignore collisions if the ball is not launched

        if(collision.gameObject.CompareTag("Paddle") || collision.gameObject.name == "Paddle")
        {
            if (collision.contacts.Length > 0 && collision.contacts[0].normal.y < -0.5f) // Check if the collision normal is pointing downwards (indicating a collision from below)
                return;
            float paddleCenterX =collision.transform.position.x; // get the center x position of the paddle
            float PaddleHalfWidth = collision.collider.bounds.extents.x; // get half the width of the paddle
             
            // Value between -1 (left edge of the paddle) to 1 (right edge of the paddle)
            float hitFactor = Mathf.Clamp((transform.position.x -paddleCenterX) / PaddleHalfWidth, -1f, 1f);

            // Convert the hit factor to an angle in radians, where -1 corresponds to -maxBounceAngle and 1 corresponds to maxBounceAngle
            float bounceAngleRad = hitFactor * maxBounceAngle * Mathf.Deg2Rad;

            // sin(angle) gives the x component and cos(angle) gives the y (always upward direction) 
            Vector2 newDirection = new Vector2(Mathf.Sin(bounceAngleRad), Mathf.Cos(bounceAngleRad)).normalized; 
            rb.linearVelocity = newDirection * launchSpeed;

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!isLaunched) return; 
        if (collision.CompareTag("DeadZone") || collision.gameObject.name.Contains("DeadZone"))
        {
            if(LifeSystem.Instance != null)
            {
                LifeSystem.Instance.LoseLife(); // Notify the LifeSystem that a life has been lost
                if (LifeSystem.Instance.IsGameOver)
                {
                    isLaunched = false;
                    rb.linearVelocity = Vector2.zero;
                    gameObject.SetActive(false);
                    return;
                }
            }
            ResetToAnchor();
        }
    }
    private void ResetToAnchor()
    {
        isLaunched = false;
        rb.linearVelocity = Vector2.zero; // stop the ball's movement

        if (ballAnchor != null)
        {
            // Reset the ball's position to the anchor point
            rb.position = ballAnchor.position;
            transform.position = ballAnchor.position;
        }   
    }
}
