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

    /// <summary>
    /// Put any code necessary to setup the player object in here.
    /// </summary>
    public virtual void PlayerSetup()
    {

    }

    /// <summary>
    /// This is called when the player initially spawns or respawns.
    /// doInvuln indicates whether the player should spawn invulnerable.
    /// </summary>
    public virtual void RespawnPlayer(bool doInvuln)
    {

    }
}
