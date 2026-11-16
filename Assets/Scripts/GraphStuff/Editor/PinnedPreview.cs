
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PinnedPreview
{
    /// <summary>
    /// The path in the assets folder to the prefab that we'll load into our preview scene as our starting template.
    /// </summary>
    private static string PREVIEW_SCENE_TEMPLATE_PREFAB_PATH = "Assets/Node Graph Stuff/Prefabs/PreviewSceneTemplatePrefab.prefab";

    /// <summary>
    /// The scene the preview is taking place in.
    /// </summary>
    private Scene previewScene;

    /// <summary>
    /// The camera rendering the preview scene. We need a reference to it so we can manually tell it to render every frame.
    /// </summary>
    private EditorWindowCamera previewCam;

    /// <summary>
    /// Indicates whether the preview scene is currently active.
    /// </summary>
    private bool previewSceneOpen = false;

    private List<IUpdateable> updateables;

    private EditorUpdateUtility timer;

    private GameObject previewTemplateSceneInstance;


    public void StartPreview()
    {
        if (previewSceneOpen)
        {
            Debug.Log("Preview scene is already open.");
            return;
        }

        // create new timer
        timer = new EditorUpdateUtility();
        timer.ResetTime();

        previewSceneOpen = true;

        previewScene = EditorSceneManager.NewPreviewScene();
        previewScene.name = "TEST PREVIEW SCENE";

        // retrieve template prefab and load an instance into the preview scene
        previewTemplateSceneInstance = GameObject.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PREVIEW_SCENE_TEMPLATE_PREFAB_PATH));

        // move the instance to the scene
        EditorSceneManager.MoveGameObjectToScene(previewTemplateSceneInstance, previewScene);

        // create the camera, move the gameobject to the scene, set its render scene to the preview scene
        previewCam = new EditorWindowCamera();
        EditorSceneManager.MoveGameObjectToScene(previewCam.camObject, previewScene);
        previewCam.camera.scene = previewScene;
        previewCam.transform.position = new Vector3(0, 0, -10);

        // create updateables list
        updateables = new List<IUpdateable>();

        // grab spawner and give it a reference to the updateables list
        Spawner spawner = previewTemplateSceneInstance.transform.Find("OffsetParent/Managers/Spawner").GetComponent<Spawner>();
        spawner.SetEditorUpdateablesList(updateables);

        // grab the hcManager
        HCManager manager = previewTemplateSceneInstance.transform.Find("OffsetParent/Managers/HCManager").GetComponent<HCManager>();

        // set its graph to our graph
        // TODO: figure out how to get a reference to the graph in here

        // manually start the game
        manager.ManualStart();
    }



    /// <summary>
    /// Spoofs the OnGUI function for our IMGUIContainer, since it's way harder (impossible?) to render camera rendertexture to a rect in UI Toolkit
    /// </summary>
    public void RenderPreview(VisualElement camContainer)
    {
        var rectSize = camContainer.worldBound.size;
        GUILayout.BeginArea(new Rect(0, 0, rectSize.x, rectSize.y));
        var rect = new Rect(Vector2.zero, new Vector2(rectSize.x, rectSize.y));

        rect.position = Vector2.zero;
        GUI.Box(rect, "");

        if (previewSceneOpen)
        {
            // Update editor time
            timer.UpdateTime((float deltaTime, float timeSinceStart) =>
            {
                Debug.Log("dt: " + deltaTime);

                // update all updateable entities
                for (int i = updateables.Count - 1; i >= 0; i--)
                {
                    Debug.Log("UPDATING UPDATEABLE: " + i);
                    updateables[i].DoUpdateBehaviour(deltaTime, timeSinceStart);
                }

            });

            // render the camera view
            previewCam.RenderAndDraw(rect);

        }
        else
        {
            // TODO: draw some text saying 'preview not active'
        }

        GUILayout.EndArea();
    }


    public void StopPreview()
    {
        if (!previewSceneOpen)
        {
            Debug.Log("Attempted to stop preview, but preview scene is not open.");
            return;
        }

        previewSceneOpen = false;

        // close scene to prevent memory leak - https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SceneManagement.EditorSceneManager.NewPreviewScene.html
        GameObject.DestroyImmediate(previewTemplateSceneInstance);
        previewTemplateSceneInstance = null;
        previewCam.Destroy();
        previewCam = null;
        EditorSceneManager.ClosePreviewScene(previewScene);

    }

    public void DoCleanup()
    {
        if (previewSceneOpen) StopPreview();
    }
}
