using UnityEditor;
using UnityEngine;

/// <summary>
/// For testing - will show if the preview scene is updating correctly
/// </summary>
public class TestSpin : MonoBehaviour
{

    private float lastEditorTime;
    private bool initialEditorTimeSet = false;

    private float deltaTime => GetDeltaTime();

    [SerializeField] float spinSpeed = 300;

    void Update()
    {
        transform.Rotate(Vector3.forward * spinSpeed * deltaTime);
    }

    public void TestUpdate()
    {
        print("SPINNING!!! " + deltaTime);
        //transform.Rotate(Vector3.forward * spinSpeed * deltaTime);

        //transform.position = new Vector3(Mathf.Sin((float)EditorApplication.timeSinceStartup), 0, 0);

        transform.localPosition = Random.insideUnitSphere * 10;
        print("new position: " + transform.localPosition);
    }

    private float GetDeltaTime()
    {
#if UNITY_EDITOR

        float currentEditorTime = (float)EditorApplication.timeSinceStartup;

        if (!initialEditorTimeSet)
        {
            initialEditorTimeSet = true;
            lastEditorTime = currentEditorTime;
        }

        float delta = currentEditorTime - lastEditorTime;

        lastEditorTime = currentEditorTime;

        return delta;
#else
    return Time.deltaTime;
#endif

    }
}
