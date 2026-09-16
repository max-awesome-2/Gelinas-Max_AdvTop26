using UnityEngine;
using GraphProcessor;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEditor;

public class PinnedPreviewView : PinnedElementView
{
    private static string PREVIEW_SCENE_TEMPLATE_PREFAB_PATH = "Assets/Node Graph Stuff/Prefabs/PreviewSceneTemplatePrefab.prefab";

    private Scene previewScene;
    private EditorWindowCamera previewCam;

    private TestSpin TEST_spinningTriangle;

    private bool previewSceneOpen = false;

    private VisualElement camContainer;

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

        content.style.flexDirection = FlexDirection.Column;
        content.style.flexGrow = 1;
        content.style.flexShrink = 0;

        // add IMGUI to render camera
        camContainer = new IMGUIContainer(RenderPreview);
        camContainer.style.flexDirection = FlexDirection.Column;
        camContainer.style.flexGrow = 1;
        camContainer.style.flexShrink = 0;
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
        GameObject prefabInstance = GameObject.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PREVIEW_SCENE_TEMPLATE_PREFAB_PATH));

        TEST_spinningTriangle = prefabInstance.GetComponentInChildren<TestSpin>();

        EditorSceneManager.MoveGameObjectToScene(prefabInstance, previewScene);

        // create the camera, move the gameobject to the scene, set its render scene to the preview scene
        previewCam = new EditorWindowCamera();
        EditorSceneManager.MoveGameObjectToScene(previewCam.camObject, previewScene);

        // set camera's scene 
        previewCam.camera.scene = previewScene;

    }

    /// <summary>
    /// Spoofs the OnGUI function for our IMGUIContainer, since it's way harder (impossible?) to render camera rendertexture to a rect in UI Toolkit
    /// </summary>
    void RenderPreview()
    {
        var rectSize = camContainer.worldBound.size;
        //Vector2 rectSize = new Vector2(200, 200);
        GUILayout.BeginArea(new Rect(0, 0, rectSize.x, rectSize.y));
        var rect = new Rect(Vector2.zero, new Vector2(rectSize.x, rectSize.y));

        rect.position = Vector2.zero;
        GUI.Box(rect, "");
        //rect = new RectOffset(20, 20, 20, 20).Remove(rect); // bizarre border syntax?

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


