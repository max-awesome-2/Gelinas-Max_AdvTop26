using System.Collections.Generic;
using UnityEngine;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class ResourceLoader : MonoBehaviour
{
    #region Singleton
    public static ResourceLoader instance;
    #endregion

    private Dictionary<string, Sprite> spriteDict;

    private Dictionary<string, MicroAnim> microAnimDict;

    private void Awake()
    {
        LeanTween.reset();

        instance = this;

        // load sprites
        spriteDict = new Dictionary<string, Sprite>();

        Sprite[] allSprites = Resources.LoadAll<Sprite>("Sprites");

        foreach (Sprite s in allSprites)
        {
            string spriteName = s.name;
            // for now just trim the underscore segment
            spriteName = spriteName.Split("_")[0];
            spriteDict.Add(spriteName, s);
        }

        microAnimDict = new Dictionary<string, MicroAnim>();

        MicroAnim[] allAnims = Resources.LoadAll<MicroAnim>("MicroAnims");

        foreach (MicroAnim m in allAnims)
        {
            string animName = m.name;

            microAnimDict.Add(animName, m);
        }
    }


    public Sprite GetSprite(string spriteName)
    {
        if (spriteDict.ContainsKey(spriteName))
        {
            return spriteDict[spriteName];
        }
        else
        {
            Debug.LogError($"No sprite found with name '{spriteName}'!");
            return null;
        }
    }

    public MicroAnim GetMicroAnim(string animName)
    {
        if (microAnimDict.ContainsKey(animName))
        {
            return microAnimDict[animName];
        }
        else
        {
            Debug.LogError($"No MicroAnim found with name '{animName}'!");
            return null;
        }
    }

}
