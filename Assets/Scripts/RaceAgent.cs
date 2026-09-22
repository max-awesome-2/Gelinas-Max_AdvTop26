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

    [SerializeField] Transform goalMarker;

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

    /// <summary>
    /// The closest distance to the goal achieved within this episode.
    /// </summary>
    private float closestDistanceReached;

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
        // this is called on the start of a new training 'episode' - an episode represents one 'attempt' of the agent to reach the goal
        base.OnEpisodeBegin();

        // reset everything on begin new episode
        // most important: reset rigidbody linear and angular velocity, rotation for both limbs and sphere
        ResetBodies();

        reachedGoalThisEpisode = false;

        closestDistanceReached = Vector3.Distance(transform.position, goalMarker.position);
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
        // this is called when the ML model sends a action instructions

        #region Agent Movement
        // The two continuous actions set rotation targets for paddle movement
        float leftPaddleTarget = actions.ContinuousActions[0]; // 0 - 1
        float rightPaddleTarget = actions.ContinuousActions[1]; // 0 - 1

        var drive = leftPaddle.xDrive;
        drive.target = Map(leftPaddleTarget, 0, 1, -90, 90);
        leftPaddle.xDrive = drive;

        drive = rightPaddle.xDrive;
        drive.target = Map(rightPaddleTarget, 0, 1, -90, 90);
        rightPaddle.xDrive = drive;
        #endregion

        // give a penalty each step to encourage faster & more efficient movement
        AddReward(-1f / MaxStep);

        float distanceFromGoal = Vector3.Distance(transform.position, goalMarker.position);


        // add a small positive reward every frame that we get closer to the goal
        if (distanceFromGoal < closestDistanceReached)
        {
            AddReward(2f / MaxStep);
            closestDistanceReached = distanceFromGoal;
        }


        // check if agent has reached the goal
        if (distanceFromGoal < goalSuccessDistance)
        {
            OnReachedGoal();
        }
    }

    /// <summary>
    ///  Called when the agent is in proximity to the goal location.
    /// </summary>
    private void OnReachedGoal()
    {
        // this bit is just to make sure this doesn't get called multiple times - probably not necessary...?
        if (reachedGoalThisEpisode) return;

        reachedGoalThisEpisode = true;

        // add a large positive reward
        AddReward(5);

        // end the episode
        EndEpisode();
    }

    /// <summary>
    /// Maps a float value from an input range to an output range.
    /// </summary>
    private float Map(float inValue, float inRangeMin, float inRangeMax, float outRangeMin, float outRangeMax)
    {
        float ratio = Mathf.Clamp01((inValue - inRangeMin) / (inRangeMax - inRangeMin));

        return outRangeMin + (outRangeMax - outRangeMin) * ratio;
    }

    /// <summary>
    /// Called every frame to collect inputs for the agent to compute its next action
    /// </summary>
    public override void CollectObservations(VectorSensor sensor)
    {

        // The # of degrees between our forward vector and the direction from us to the goal (hoping this will suffice for orientation)
        //sensor.AddObservation(Vector3.Angle(transform.forward, (goalMarker.position - transform.position).normalized));
        sensor.AddObservation(transform.localRotation);

        // The distance between us and the goal (hoping the model will train to associate minimizing this value with increased reward)
        sensor.AddObservation((goalMarker.position - transform.position).magnitude); 

        // current orientations of the paddles
        // https://discussions.unity.com/t/what-does-jointvelocity-return/856859/2 
        // jointPosition[0] should contain the current local rotation of the joint.
        sensor.AddObservation(leftPaddle.jointPosition[0]);
        sensor.AddObservation(rightPaddle.jointPosition[0]);

        // our current movement velocity
        // sensor.AddObservation(ab.linearVelocity);


    }

    private void OnDrawGizmos()
    {
        if (goalMarker != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(goalMarker.position, 0.3f);
        }
    }
}
