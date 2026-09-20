using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using UnityEngine.InputSystem;
using Unity.MLAgents.Sensors;

public class RaceAgent : Agent
{
    [Header("Scene References")]
    [SerializeField] ArticulationBody leftPaddle;
    [SerializeField] ArticulationBody rightPaddle;

    [SerializeField] Transform goalTransform;

    [Header("Parameters")]

    
    [SerializeField]
    /// <summary>
    /// If we enter within this distance of the goal point, this training episode is considered a success.
    /// </summary>
    float goalSuccessDistance = 0.5f;

    #region Cached Variables
    /// <summary>
    /// The articulation body belonging to the sphere.
    /// </summary>
    private ArticulationBody ab;

    /// <summary>
    /// Cached start position.
    /// </summary>
    private Vector3 startPosition;

    /// <summary>
    /// Cached start rotation.
    /// </summary>
    private Quaternion startRotation;
    #endregion

    private bool reachedGoalThisEpisode = false;

    public override void Initialize()
    {
        // called once when agent is created, handles setup
        base.Initialize();

        ab = GetComponent<ArticulationBody>();

        // cache starting position and rotation
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public override void OnEpisodeBegin()
    {
        base.OnEpisodeBegin();

        // reset everything on begin new episode
        // most important: reset rigidbody linear and angular velocity, rotation for both limbs and sphere
        ResetBodies();
    }

    private void Update()
    {
        /*
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            // for testing purposes
            ResetBodies();
        }

        print(leftPaddle.jointPosition[0]);
        */

      
    }

    /// <summary>
    /// Resets the position, rotation and drive parameters of all connected bodies
    /// </summary>
    private void ResetBodies()
    {
        ab.TeleportRoot(startPosition, startRotation);
        ab.jointPosition = new ArticulationReducedSpace(0f, 0f, 0f);
        ab.jointForce = new ArticulationReducedSpace(0f, 0f, 0f);
        ab.jointVelocity = new ArticulationReducedSpace(0f, 0f, 0f);
        ab.linearVelocity = Vector3.zero;
        ab.angularVelocity = Vector3.zero;

        ResetChildBody(leftPaddle);
        ResetChildBody(rightPaddle);
    }

    private void ResetChildBody(ArticulationBody body) 
    {
        body.jointPosition = new ArticulationReducedSpace(0f, 0f, 0f);
        body.jointForce = new ArticulationReducedSpace(0f, 0f, 0f);
        body.jointVelocity = new ArticulationReducedSpace(0f, 0f, 0f);

        var drive = body.xDrive;
        drive.target = 0f;
        body.xDrive = drive;
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // Continuous actions set rotation targets for paddle movement
        float leftPaddleTarget = actions.ContinuousActions[0]; // 0 - 1
        float rightPaddleTarget = actions.ContinuousActions[1]; // 0 - 1

        var drive = leftPaddle.xDrive;
        drive.target = Map(leftPaddleTarget, 0, 1, -90, 90);
        leftPaddle.xDrive = drive;

        drive = rightPaddle.xDrive;
        drive.target = Map(rightPaddleTarget, 0, 1, -90, 90);
        rightPaddle.xDrive = drive;
    }

    private float Map(float inValue, float inRangeMin, float inRangeMax, float outRangeMin, float outRangeMax)
    {
        float ratio = Mathf.Clamp01((inValue - inRangeMin) / (inRangeMax / inRangeMin));

        return outRangeMin + (outRangeMax - outRangeMin) * ratio;
    }

    /// <summary>
    /// Called every frame to collect inputs for the agent to compute its next action
    /// </summary>
    public override void CollectObservations(VectorSensor sensor)
    {

        // our current forward vector, and the direction from us to the target position
        // I'm hoping this will allow the agent to align itself
        sensor.AddObservation(transform.forward);
        sensor.AddObservation(goalTransform.position - transform.position);

        // current orientations of the paddles
        // https://discussions.unity.com/t/what-does-jointvelocity-return/856859/2 
        // jointPosition[0] should contain the current local rotation of the joint.
        sensor.AddObservation(leftPaddle.jointPosition[0]);
        sensor.AddObservation(rightPaddle.jointPosition[0]);

        // our current movement velocity
        sensor.AddObservation(ab.linearVelocity);


    }

    private void OnDrawGizmos()
    {
        if (goalTransform != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(goalTransform.position, 0.3f);
        }
    }
}
