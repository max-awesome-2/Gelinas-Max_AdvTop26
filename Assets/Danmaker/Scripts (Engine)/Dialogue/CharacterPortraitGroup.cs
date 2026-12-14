using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Represents a UI object containing a character portrait + character name / subtitle text.
/// </summary>
public class CharacterPortraitGroup : MonoBehaviour
{

    [Header("References")]
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] Image portrait;
    [SerializeField] Sprite defaultPortrait;
    [SerializeField] TextMeshProUGUI charNameText, charSubtitleText;

    [Header("Tweening")]
    [SerializeField] float fadeTime = 0.5f;
    [SerializeField] LeanTweenType fadeEaseIn = LeanTweenType.easeOutSine, fadeEaseOut = LeanTweenType.easeInSine;

    private void Start()
    {
        portrait.sprite = defaultPortrait;
    }

    public void FadeInPortrait()
    {
        LeanTween.cancel(canvasGroup.gameObject);
        LeanTween.alphaCanvas(canvasGroup, 1, fadeTime).setEase(fadeEaseIn);
    }

    public void SetInfo(string charName, string charDesc, string spriteName)
    {
        Sprite p = Resources.Load<Sprite>($"CharacterPortraits/{spriteName}");

        portrait.sprite = p ?? defaultPortrait;

        charNameText.text = charName;
        charSubtitleText.text = charDesc;
    }

    public void FadeOutPortrait()
    {
        LeanTween.cancel(canvasGroup.gameObject);
        LeanTween.alphaCanvas(canvasGroup, 0, fadeTime).setEase(fadeEaseOut);
    }
}
