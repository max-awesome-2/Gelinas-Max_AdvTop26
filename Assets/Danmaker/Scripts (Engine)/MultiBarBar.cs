using UnityEngine;
using UnityEngine.UI;

public class MultiBarBar : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private RectTransform rt;

    [SerializeField] private Slider slider;

    [SerializeField] private Image fillImage;
    [SerializeField] private Image fillCurtain;

    [HideInInspector]
    public bool curtainUp = false;

    private float totalWidth;
    private float barWidth;
    private int barIndex;

    public void InitBar(float totalWidth, float barWidth, int barIndex, Color c, bool last) {
        this.totalWidth = totalWidth;
        this.barWidth = barWidth;
        this.barIndex = barIndex;
        
        fillImage.color = c;

        // first, calculate left based on totalwidth - barIndex * barwidth
        float left = barIndex * barWidth;

        rt.offsetMin = new Vector2(left, rt.offsetMin.y);

        // then calculate fill ratio to hit barWidth
        float fillRatio = barWidth / (totalWidth - left);

        //SetFill(last ? 1 : fillRatio);
        SetFill(fillRatio);
    }

    public void SetFill(float r) {
        slider.SetValueWithoutNotify(Mathf.Clamp01(r));
    }

    public void ResetOffsets()
    {
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public LTDescr TweenCurtainAlpha(float to, float time)
    {

        return LeanTween.value(fillCurtain.color.a, to, time).setOnUpdate((float val) =>
        {
            SetCurtainAlpha(val);
        });
    }

    public void SetCurtainAlpha(float a)
    {
        Color c = fillCurtain.color;
        c.a = a;
        fillCurtain.color = c;

        curtainUp = a > 0.001f;
    }

    public float GetBarFill()
    {
        return slider.value;
    }
}
