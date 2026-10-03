using UnityEngine;
using UnityEngine.InputSystem;

public class PlayAreaManager : MonoBehaviour
{
    #region Singleton

    public static PlayAreaManager instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    /// <summary>
    /// The play area sprite.
    /// Later we can use stencil masking to have this be an invisible sprite that cuts a hole in the UI.
    /// </summary>
    [SerializeField] private SpriteRenderer playAreaSprite;
    [SerializeField] private PolygonCollider2D playAreaCollider;
    private Bounds playAreaBounds;

    public static Vector2 size
    {
        get
        {
            return new Vector2(width, height);
        }
    }

    public static float width
    {
        get
        {
            return instance.GetBounds().extents.x * 2; 
        }
    }

    public static float height
    {
        get
        {
            return instance.GetBounds().extents.y * 2;
        }
    }

    public static float leftBound
    {
        get
        {
            return instance.GetBounds().min.x;
        }
    }

    public static float rightBound
    {
        get
        {
            return instance.GetBounds().max.x;
        }
    }

    public static float bottomBound
    {
        get
        {
            return instance.GetBounds().min.y;
        }
    }

    public static float topBound
    {
        get
        {
            return instance.GetBounds().max.y;
        }
    }

    private void Start()
    {
        playAreaBounds = playAreaSprite.bounds;
        playAreaCollider = playAreaSprite.GetComponent<PolygonCollider2D>();

    }

    public bool PointWithinPlayArea(Vector3 point)
    {

        return playAreaCollider.OverlapPoint(point);

    }

    public Vector3 ConstrainWithinPlayArea(Vector3 point)
    {
        if (PointWithinPlayArea(point))
        {
            return point;
        }


        return GetClosestPoint(point, playAreaCollider);
    }

    private Vector2 GetClosestPoint(Vector2 point, PolygonCollider2D col)
    {
        var outline = playAreaCollider.GetPath(0);

        Vector2 minPoint = point;
        float minDistance = Mathf.Infinity;

        for (int i = 0; i < outline.Length; i++)
        {
            Vector2 p1 = outline[i], p2 = i == outline.Length - 1 ? outline[0]  : outline[i + 1];
            p1 = ScaleByTransform(p1, playAreaCollider.transform);
            p2 = ScaleByTransform(p2, playAreaCollider.transform);

            Vector2 closest = GetClosestPoint(point, p1, p2);

            float dist = Vector2.Distance(point, closest);
            if (dist < minDistance)
            {
                minPoint = closest;
                minDistance = dist;
            }
        }

        return minPoint;

    }

    private Vector2 GetClosestPoint(Vector2 p, Vector2 a, Vector2 b)
    {
        /*
        // closest point to P will be intercept between line that has perpindicular slope to p1-p2 + p is on it
        float rise = p2.y - p1.y;
        float run = p2.x - p1.x;
        float slope = run == 0 ? 1 :  rise / run;
        float yIntercept = p1.y - slope * p1.x;

        float recip = rise == 0 ? 1 : -run / rise;
        float yIntercept2 = point.y - recip * point.x;


        float intersectionX = (yIntercept2 - yIntercept) / (slope - recip);
        float intersectionY = slope * intersectionX + yIntercept;

        return new Vector2(intersectionX, intersectionY);
        */

        //https://stackoverflow.com/questions/3120357/get-closest-point-to-a-line

        Vector2 aToP = p - a;
        Vector2 aToB = b - a;

        float atb2 = aToB.magnitude * aToB.magnitude;

        float atp_dot_atb = Vector2.Dot(aToP, aToB);

        float t = atp_dot_atb / atb2;

        float dist = Vector2.Distance(a, b);
        Vector2 v = a + aToB * Mathf.Clamp(t, 0, 1);

        return v;
    }

    private Vector2 ScaleByTransform(Vector2 p, Transform t)
    {
        return (p * t.localScale) + (Vector2)t.position;
    }

    public float GetXPositionByRatio(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);

        float width = playAreaBounds.extents.x * 2;
        float x = -playAreaBounds.extents.x + width * ratio;
        return x;
    }


    public float GetYPositionByRatio(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);

        float height = playAreaBounds.extents.y * 2;
        float y = -playAreaBounds.extents.y + height * ratio;
        return y;
    }

    public Bounds GetBounds()
    {
        return playAreaBounds;
    }

    private void OnDrawGizmos()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePos.z = 0;

        Vector2 point = ConstrainWithinPlayArea(mousePos);
 
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(point, 0.5f);
    }
}
