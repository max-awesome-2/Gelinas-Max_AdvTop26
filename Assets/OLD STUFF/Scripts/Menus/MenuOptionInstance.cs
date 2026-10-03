using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MenuOptionInstance : MonoBehaviour
{
    [HideInInspector]
    public MenuOption option;

    [Header("References")]
    [SerializeField] TextMeshProUGUI titleText;
    [SerializeField] TextMeshProUGUI subtitleText;
    [SerializeField] Transform selectArrow;

    [Header("Animations")]
    [SerializeField] float selectArrowTweenDistance = 8;
    [SerializeField] float selectArrowTweenTime = 0.2f;
    [SerializeField] float selectedScale = 1.05f;

    public virtual void Init(MenuOption op)
    {
        option = op;

        titleText.text = op.displayName;
        subtitleText.text = op.description;
    }

    public virtual void OnDismiss()
    {

    }

    public void OnSelected()
    {
        selectArrow.gameObject.SetActive(true);

        LeanTween.value(gameObject, 0, -selectArrowTweenDistance, selectArrowTweenTime / 2f).setOnUpdate((float val) =>
        {
            Vector3 v = selectArrow.localPosition;
            v.x = val;
            selectArrow.localPosition = v;
        }).setIgnoreTimeScale(true)
        .setOnComplete(() =>
        {
            LeanTween.value(gameObject, -selectArrowTweenDistance, 0, selectArrowTweenTime / 2f).setOnUpdate((float val) =>
            {
                Vector3 v = selectArrow.localPosition;
                v.x = val;
                selectArrow.localPosition = v;
            }).setIgnoreTimeScale(true);
        });
        

        LeanTween.value(gameObject, 1, selectedScale, selectArrowTweenTime / 2f).setOnUpdate((float val) =>
        {
            transform.localScale = Vector3.one * val;
        }).setIgnoreTimeScale(true);
    }

    public void OnDeSelected()
    {
        selectArrow.gameObject.SetActive(false);

        LeanTween.value(gameObject, 1, selectedScale, selectArrowTweenTime / 2f).setOnUpdate((float val) =>
        {
            Vector3 v = selectArrow.localPosition;
            v.x = val;
            selectArrow.localPosition = v;
        }).setIgnoreTimeScale(true);

        LeanTween.value(gameObject, selectedScale, 1, selectArrowTweenTime / 2f).setOnUpdate((float val) =>
        {
            transform.localScale = Vector3.one * val;
        }).setIgnoreTimeScale(true);
    }
}
