using UnityEngine;
using UnityEditor;

// courtesy of the legend https://discussions.unity.com/t/editorwindow-camera-rendering-does-not-take-all-space-available/916665/4
public class EditorWindowCamera
{
    public GameObject camObject => m_camObject;

    private GameObject m_camObject;

    private Camera m_Camera;
    private Transform m_Transform;
    private RenderTexture m_RenderTexture;
    private Rect m_LastRect;
    public Camera camera => m_Camera;
    public Texture texture => m_RenderTexture;
    public Rect lastRect => m_LastRect;
    public Transform transform => m_Transform;
    public EditorWindowCamera()
    {
        m_camObject = EditorUtility.CreateGameObjectWithHideFlags("TempCam", HideFlags.HideAndDontSave);
        m_Camera = m_camObject.AddComponent<Camera>();
        m_Camera.cameraType = CameraType.Preview;
        m_Transform = m_Camera.transform;
        m_Camera.gameObject.SetActive(true);
        m_Camera.clearFlags = CameraClearFlags.Color;
        m_Camera.backgroundColor = new Color(0, 0, 0, 1);
        m_RenderTexture = new RenderTexture(1, 1, 24);
        m_Camera.targetTexture = m_RenderTexture;
    }
    ~EditorWindowCamera()
    {
        Destroy();
    }
    public void Destroy()
    {
        if (m_Camera != null)
        {
            m_Camera.targetTexture = null;
            UnityEngine.Object.DestroyImmediate(m_Camera.gameObject);
        }
        if (m_RenderTexture != null)
            UnityEngine.Object.DestroyImmediate(m_RenderTexture);
        m_Camera = null;
        m_RenderTexture = null;
        m_Transform = null;
    }
    public void Render(Rect aRect)
    {
        m_LastRect = aRect;
        if (aRect.width != m_RenderTexture.width || aRect.height != m_RenderTexture.height)
        {
            m_RenderTexture.Release();
            m_RenderTexture.width = (int)aRect.width;
            m_RenderTexture.height = (int)aRect.height;
        }
        var r = aRect;
        r.position = Vector2.zero;
        m_Camera.pixelRect = r;
        m_Camera.Render();

    }
    public void RenderAndDraw(Rect aRect)
    {
        if (Event.current.type == EventType.Repaint)
        {
            Render(aRect);
            Graphics.DrawTexture(aRect, m_RenderTexture);
        }
    }
    public bool RaycastNormalized(Vector2 aPos, out RaycastHit aHit)
    {
        aHit = default;
        if (aPos.x < 0f || aPos.y < 0f || aPos.x > 1f || aPos.y > 1f)
            return false;
        Handles.SetCamera(m_Camera);
        var ray = m_Camera.ViewportPointToRay(aPos);
        var obj = HandleUtility.RaySnap(ray);
        if (obj != null && obj is RaycastHit hit)
        {
            aHit = hit;
            return true;
        }
        return false;
    }
    public bool RaycastGUIPoint(Vector2 aPos, out RaycastHit aHit)
    {
        if (m_LastRect.width == 0 || m_LastRect.height == 0)
        {
            aHit = default;
            return false;
        }
        aPos -= m_LastRect.position;
        aPos.x /= m_LastRect.width;
        aPos.y /= m_LastRect.height;
        aPos.y = 1f - aPos.y;
        return RaycastNormalized(aPos, out aHit);
    }
}
