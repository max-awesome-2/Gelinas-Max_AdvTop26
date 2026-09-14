using UnityEngine;
using GraphProcessor;
using UnityEngine.Audio;
using UnityEngine.UIElements;

using UnityEditor.Experimental.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

public class PinnedPreviewView : PinnedElementView
{
    private static string PREVIEW_SCENE_TEMPLATE_PREFAB_PATH = "Assets/Node Graph Stuff/Prefabs/PreviewSceneTemplatePrefab.prefab";

    private Scene previewScene;
    private EditorWindowCamera previewCam;

    private TestSpin TEST_spinningTriangle;

    private bool previewSceneOpen = false;

    public PinnedPreviewView()
    {
        title = "Preview";
    }

    protected override void Initialize(BaseGraphView graphView)
    {

        Button b = new Button(StartPreview) { name = "ActionButton", text = "Start Preview" };
        content.Add(b);

        b = new Button(StopPreview) { name = "ActionButton", text = "Stop Preview" };
        content.Add(b);

        // add IMGUI to render camera
        IMGUIContainer camContainer = new IMGUIContainer(IMGUICode);
        content.Add(camContainer);
    }

    void StartPreview()
    {
        if (previewSceneOpen)
        {
            Debug.Log("Preview scene is already open.");
            return;
        }

        Debug.Log("Starting preview!");

        previewSceneOpen = true;

        previewScene = EditorSceneManager.NewPreviewScene();
        previewScene.name = "TEST PREVIEW SCENE";

        // retrieve template prefab and load an instance into the preview scene

        PrefabUtility.LoadPrefabContentsIntoPreviewScene(PREVIEW_SCENE_TEMPLATE_PREFAB_PATH, previewScene);

        //GameObject prefabInstance = GameObject.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PREVIEW_SCENE_TEMPLATE_PREFAB_PATH));

        //TEST_spinningTriangle = prefabInstance.GetComponentInChildren<TestSpin>();

        //EditorSceneManager.MoveGameObjectToScene(prefabInstance, previewScene);
        // IT WORKS

        // create camera
        /*
        GameObject camObject = EditorUtility.CreateGameObjectWithHideFlags("Preview Scene Camera", HideFlags.HideAndDontSave);
        Camera c = camObject.AddComponent<Camera>();
        c.cameraType = CameraType.Preview;
        
        // might be able to c.enabled = false and use .render to render manually... keep that in mind for later

        // move the camera into the scene
        EditorSceneManager.MoveGameObjectToScene(camObject, previewScene);
        */
        previewCam = new EditorWindowCamera();
        EditorSceneManager.MoveGameObjectToScene(previewCam.camObject, previewScene);
        Debug.Log(EditorSceneManager.IsPreviewSceneObject(previewCam.camObject));

    }

    /// <summary>
    /// Spoofs the OnGUI function for our IMGUIContainer, since it's way harder (impossible?) to render camera rendertexture in 
    /// </summary>
    void IMGUICode()
    {
        GUILayout.BeginArea(new Rect(0, 0, 200, 200));
        var rect = new Rect(Vector2.zero, new Vector2(200, 200));
        rect.position = Vector2.zero;
        GUI.Box(rect, "");
        rect = new RectOffset(20, 20, 20, 20).Remove(rect);

        if (previewSceneOpen)
        {
            // render the camera view
            previewCam.RenderAndDraw(rect);

            // also update the spinning triangle
            if (TEST_spinningTriangle != null)
            {
                TEST_spinningTriangle.TestUpdate();
            }

        } else
        {
            // draw some text saying 'preview not active'
        }

        GUILayout.EndArea();
    }

    void StopPreview()
    {
        if (!previewSceneOpen)
        {
            Debug.Log("Preview scene is not open.");
            return;
        }

        Debug.Log("Stopping preview!");

        previewSceneOpen = false;

        // close scene to prevent memory leak - https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SceneManagement.EditorSceneManager.NewPreviewScene.html
        EditorSceneManager.ClosePreviewScene(previewScene);
        previewCam.Destroy();
        previewCam = null;
        TEST_spinningTriangle = null;
    }

    

}


