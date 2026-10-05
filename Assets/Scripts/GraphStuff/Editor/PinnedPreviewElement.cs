using GraphProcessor;
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

[System.Serializable]
public class PinnedPreviewElement : PinnedElement
{
   
    private static string PREVIEW_SCENE_TEMPLATE_PREFAB_PATH = "Assets/Node Graph Stuff/Prefabs/PreviewSceneTemplatePrefab.prefab";

    /// <summary>
    /// The scene the preview is taking place in.
    /// </summary>
    private Scene previewScene;

    /// <summary>
    /// The camera rendering the preview scene. We need a reference to it so we can manually tell it to render every frame.
    /// </summary>
    private EditorWindowCamera previewCam;

    private TestSpin TEST_spinningTriangle;

    /// <summary>
    /// Indicates whether the preview scene is currently active.
    /// </summary>
    private bool previewSceneOpen = false;

    private List<IUpdateable> updateables;

    public PinnedPreviewElement(Type editorType) : base(editorType)
    {

    }


    public void StartPreview()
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

        // also, reset editor time tracking
        EditorUpdateUtility.ResetTime();

        // TODO: create pools, add all entities to the list
        updateables = new List<IUpdateable>();

    }

    /// <summary>
    /// Spoofs the OnGUI function for our IMGUIContainer, since it's way harder (impossible?) to render camera rendertexture to a rect in UI Toolkit
    /// </summary>
    public void RenderPreview(VisualElement camContainer)
    {
        // Update editor time
        // TODO: consider restricting editor update to 60fps since it seems to be uncapped rn
        EditorUpdateUtility.UpdateTime();

        // update all updateable entities
        for (int i = updateables.Count - 1; i >= 0; i--)
        {
            // TODO: consider passing editor time into this function!
            updateables[i].DoUpdateBehaviour();
        }

        var rectSize = camContainer.worldBound.size;
        GUILayout.BeginArea(new Rect(0, 0, rectSize.x, rectSize.y));
        var rect = new Rect(Vector2.zero, new Vector2(rectSize.x, rectSize.y));

        rect.position = Vector2.zero;
        GUI.Box(rect, "");

        if (previewSceneOpen)
        {
            // render the camera view
            previewCam.RenderAndDraw(rect);

            // also update the spinning triangle
            if (TEST_spinningTriangle != null)
            {
                TEST_spinningTriangle.TestUpdate();
            }

        }
        else
        {
            // draw some text saying 'preview not active'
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

        Debug.Log("Stopping preview!");

        previewSceneOpen = false;

        // close scene to prevent memory leak - https://docs.unity3d.com/6000.6/Documentation/ScriptReference/SceneManagement.EditorSceneManager.NewPreviewScene.html
        EditorSceneManager.ClosePreviewScene(previewScene);
        previewCam.Destroy();
        previewCam = null;
        TEST_spinningTriangle = null;
    }

    public override void DoCleanup()
    {
        if (previewSceneOpen) StopPreview();
    }
}
