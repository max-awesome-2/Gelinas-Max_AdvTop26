using UnityEngine;
using System.Collections.Generic;

public class ScrollingBackgroundManager : MonoBehaviour
{

    [Tooltip("The transform to which all scrolling objects are parented.")]
    [SerializeField] Transform scrollingObjectsParent;

    [Tooltip("Speed (units/sec) at which the background scrolls.")]
    [SerializeField] float scrollSpeed = 10f;

    [Tooltip("Scrolling objects are respawned ahead of the player once their Y value hits this Y value.")]
    [SerializeField] float scrollResetY = -10f;

    [Tooltip("The amount by which ")]
    [SerializeField] float scrollTileSize = 32f;

    private List<Transform> transformsToScroll;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transformsToScroll = new List<Transform>();
        for (int i = 0; i < scrollingObjectsParent.childCount; i++)
        {
            transformsToScroll.Add(scrollingObjectsParent.GetChild(i));
        }
    }

    // Update is called once per frame
    void Update()
    {
        // scroll ze transforms
        foreach (Transform t in transformsToScroll)
        {
            t.position += Vector3.down * scrollSpeed * Time.deltaTime;

            if (t.position.y <= scrollResetY)
            {
                t.position += Vector3.up * scrollTileSize;
            }
        }
    }
}
