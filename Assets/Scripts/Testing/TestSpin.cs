using UnityEditor;
using UnityEngine;

/// <summary>
/// For testing - will show if the preview scene is updating correctly
/// </summary>
public class TestSpin : MonoBehaviour, IUpdateable
{

    [SerializeField] float spinSpeed = 300;

    /// <summary>
    /// This is a remote update function for testing whether I can update things on command in the preview window. 
    /// </summary>
    public void DoUpdateBehaviour(float deltaTime, float timeSinceStart)
    {
        // spin around
        transform.Rotate(Vector3.forward * spinSpeed * deltaTime);
    }

}
