using UnityEngine;
using TMPro;
using UnityEditor.ShaderGraph.Internal;

public class DialogueManager : MonoBehaviour
{
    #region Static Variables

    public static float DIALOGUE_MAX_WAIT_TIME = 10f;

    #endregion

    #region Singleton
    public static DialogueManager instance;

    private void Awake()
    {
        instance = this;
    }

    #endregion

    [Header("Scene References")]
    [SerializeField] TextMeshProUGUI characterNameText;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] CanvasGroup cg;
    [SerializeField] CharacterPortraitGroup leftPortrait, rightPortrait;

    [Header("Animation / Tweening")]
    [SerializeField] Transform dialogueWindowParent;
    [SerializeField] float offscreenY;
    [SerializeField] float alphaFadeTime = 0.2f;
    [SerializeField] LeanTweenType alphaFadeInEase;
    [SerializeField] LeanTweenType alphaFadeOutEase;

    [SerializeField] float screenSlideTime = 0.1f;
    [SerializeField] LeanTweenType screenSlideInEase;
    [SerializeField] LeanTweenType screenSlideOutEase;

    [SerializeField] float typeWriterTimePerLetter = 0.05f;
    [SerializeField] bool doTypewriter = false;


    private bool windowOpen = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector3 p = dialogueWindowParent.localPosition;
        p.y = offscreenY;
        dialogueWindowParent.localPosition = p;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DoDialogue(string dialogue, bool left = true, bool doPortrait = true)
    {
        dialogueText.text = "";
        //characterNameText.text = characterName;

        LeanTween.cancel(gameObject);
        if (!windowOpen)
        {
            windowOpen = true;
            LeanTween.cancel(dialogueWindowParent.gameObject);
            LTDescr open = LeanTween.value(dialogueWindowParent.gameObject, offscreenY, 0, screenSlideTime).setOnUpdate((float val) =>
            {
                Vector3 p = dialogueWindowParent.localPosition;
                p.y = val;
                dialogueWindowParent.localPosition = p;
            }).setEase(screenSlideInEase).setOnComplete(() =>
            {

            });

            if (doTypewriter)
            {
                open.setOnComplete(() =>
                {
                    ShowDialogue(dialogue, left, doPortrait);
                });
            }
            else
            {
                ShowDialogue(dialogue, left, doPortrait);
            }


            LeanTween.alphaCanvas(cg, 1, alphaFadeTime);

        }
        else
        {
            ShowDialogue(dialogue, left, doPortrait);
        }

    }

    private void ShowDialogue(string dialogue, bool left, bool  doPortrait)
    {
        if (doPortrait)
        {
            (left ? leftPortrait : rightPortrait).FadeInPortrait();
            (left ? rightPortrait : leftPortrait).FadeOutPortrait();
        }
        else
        {
            leftPortrait.FadeOutPortrait();
            rightPortrait.FadeOutPortrait();
        }

        if (doTypewriter)
        {
            Utilities.TypeWriter(dialogueText, dialogue, typeWriterTimePerLetter);
        } else
        {
            dialogueText.text = dialogue;
        }
    }

    public void CloseDialogueBox()
    {

        LeanTween.alphaCanvas(cg, 1, alphaFadeTime).setEase(alphaFadeOutEase);

        leftPortrait.FadeOutPortrait();
        rightPortrait.FadeOutPortrait();


        windowOpen = true;
        LeanTween.cancel(dialogueWindowParent.gameObject);
        LeanTween.value(dialogueWindowParent.gameObject, 0, offscreenY, screenSlideTime).setOnUpdate((float val) =>
        {
            Vector3 p = dialogueWindowParent.localPosition;
            p.y = val;
            dialogueWindowParent.localPosition = p;
        }).setEase(screenSlideOutEase);
    }

    public void SetPortraitInfo(bool left, string charName, string charDesc, string spriteName)
    {
        (left ? leftPortrait : rightPortrait).SetInfo(charName, charDesc, spriteName);
    }
}
