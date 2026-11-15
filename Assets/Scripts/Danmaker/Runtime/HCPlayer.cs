using UnityEngine;

public class HCPlayer : MonoBehaviour
{

    #region Static Accessors

    public float xPosition
    {
        get
        {
            return transform.position.x;
        }
    }

    public float yPosition
    {
        get
        {
            return transform.position.y;
        }
    }

    public Vector2 position
    {
        get
        {
            return transform.position;
        }
    }

    #endregion

    [Tooltip("Ensure this is set to refer to the scene's HCManager.")]
    [SerializeField]
    protected HCManager hcManager;
}
