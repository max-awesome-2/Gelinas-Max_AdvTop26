using UnityEngine;

/// <summary>
/// Parent class for all pickups.
/// </summary>
public class Pickup : MonoBehaviour
{
    public static string PICKUP_TAG = "Pickup";

    [SerializeField] string poolTag;

    /// <summary>
    /// The min and max speed of the launch.
    /// </summary>
    [Header("Launch")]
    [SerializeField] Vector2 launchSpeedRange = new Vector2(5, 7);
    [SerializeField] float launchAngleMax = 25;

    /// <summary>
    /// Min and max time the launch lasts.
    /// </summary>
    [SerializeField] Vector2 launchTimeRange = new Vector2(0.25f, 0.5f);

    private bool launching = false;
    private Vector3 launchVelocity;
    private float launchSpeed;
    private float launchTimer;

    [Header("Magnet")]
    [SerializeField] float magnetRange = 3f;
    [SerializeField] float magnetStrength = 5f;

    [Header("Falling")]
    [SerializeField] float maxFallingSpeed = 5f;
    [SerializeField] float gravity = 1f;
    private float fallingSpeed = 0;

    [Tooltip("If the pickup falls below this Y value in 2D space, it is repooled.")]
    [SerializeField] float repoolFloor = -20;

    private Transform player;

    private float currentScale;
    private float maxScale;

    [SerializeField] float scaleLerpSpeed = 8f;

    private bool initialized = false;

    public void InitPickup()
    {
        initialized = true;

        maxScale = transform.localScale.x;
        currentScale = maxScale;

        // choose a random direction, launch off in that direction, 
        launchSpeed = Random.Range(launchSpeedRange.x, launchSpeedRange.y);

        launchVelocity = Utilities.AngleToVector(180 + Random.Range(-launchAngleMax, launchAngleMax));

        launching = true;

        launchTimer = Time.time + Random.Range(launchTimeRange.x, launchTimeRange.y);

        player = PlayerController.instance.transform;
    }

    private void Update()
    {
        if (!initialized)
        {
            InitPickup();
        }

        float playerDist = Vector3.Distance(transform.position, player.position);
        if (!PlayerController.instance.dead && playerDist <= magnetRange)
        {
            transform.position += (player.position - transform.position).normalized * magnetStrength * Time.deltaTime;

            currentScale = Mathf.Min(Utilities.Map(playerDist, magnetRange, 0, maxScale, 0.1f), currentScale);
            transform.localScale = Vector3.one * currentScale;
        } 
        else if (launching)
        {
            transform.position += launchVelocity * Time.deltaTime * launchSpeed;

            if (Time.time > launchTimer)
            {
                launching = false;
            }
        }

        if (PlayerController.instance.dead || playerDist > magnetRange)
        {
            currentScale = Mathf.Lerp(currentScale, maxScale, scaleLerpSpeed * Time.deltaTime);
            transform.localScale = Vector3.one * currentScale;
        }

        fallingSpeed += gravity * Time.deltaTime;
        fallingSpeed = Mathf.Min(fallingSpeed, maxFallingSpeed);
        transform.position += Vector3.down * fallingSpeed * Time.deltaTime;
        
        if (transform.position.y < repoolFloor)
        {
            Repool();
        }
    }

    /// <summary>
    /// Called when the player picks up this pickup.
    /// </summary>
    public virtual void OnPickup()
    {
        AudioManager.PlaySound("pickup_collected");

        Repool();
    }

    protected void Repool()
    {
        initialized = false;
        transform.localScale = Vector3.one * maxScale;
        Spawner.instance.ReturnToPool(gameObject, poolTag);
    }
}
