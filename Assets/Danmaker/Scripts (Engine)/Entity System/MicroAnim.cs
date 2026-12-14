using UnityEngine;

[CreateAssetMenu(fileName = "MicroAnim", menuName = "Scriptable Objects/MicroAnim")]
public class MicroAnim : ScriptableObject
{
    public Sprite[] sprites;

    public int loopToIndex = 0;

    public float oneFrameTime = 0.25f;
}
