using UnityEngine;
using System.Linq;

/// <summary>
/// This uses a line renderer to make the edges of the play area visible.
/// Mainly relevant for the preview window.
/// </summary>
public class PlayAreaOutline : MonoBehaviour
{
    /// <summary>
    /// The play area collider.
    /// </summary>
    [SerializeField] PolygonCollider2D playArea;
    [SerializeField] LineRenderer lineRen;

    public void InitOutline()
    {
        if (lineRen != null && playArea != null)
        {
            var path = playArea.GetPath(0);
            lineRen.positionCount = path.Length + 1;

            // convert path points from Vector2 to Vector3
            Vector3[] points = new Vector3[path.Length + 1];
            for (int i = 0; i < path.Length; i++)
            {
                points[i] = playArea.transform.TransformPoint(path[i]);
            }

            points[points.Length - 1] = points[0];

            lineRen.SetPositions(points);

            print("yep: " + lineRen.positionCount);
        }
    }

}
