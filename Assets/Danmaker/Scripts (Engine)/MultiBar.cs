using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class MultiBar : MonoBehaviour
{
    #region Singleton
    public static MultiBar instance;

    void Awake()
    {
        instance = this;
    }
    #endregion


    [Header("Bar Settings")]
    int barCount;
    [SerializeField] Color[] colorsOrder = new Color[] { Color.red, Color.orange, Color.yellow, Color.green, Color.blue, Color.pink };

    [SerializeField] float miniBarWidth = 20f;

    private MultiBarBar[] generatedBars;

    [Header("Animation Parameters")]
    [Tooltip("Delay between a health bar breaking and the new health bar expanding in.")]
    [SerializeField] float newBarExpandDelay = 0.5f;

    [Tooltip("Time it takes for a health bar to expand in.")]
    [SerializeField] float barExpandTime = 0.5f;

    [Tooltip("Delay between health bar expanding and white bar expanding in.")]
    [SerializeField] float whiteBarDelay = 0.25f;

    [Tooltip("Time it takes for the white bar to expand in.")]
    [SerializeField] float whiteBarExpandTime = 0.25f;

    [SerializeField] float barFadeTime = 0.5f;

    [SerializeField] float barCurtainMaxAlpha = 0.5f;
    [SerializeField] float barCurtainFadeTime = 0.5f;

    [SerializeField] float maxBounceIntensity = 50f;
    [SerializeField] float bounceTime = 0.5f;
    [SerializeField] float bounceFrequency = 10f;

    /// <summary>
    /// Delay between the phase's health bar fully expanding in and the phase's attack actually starting.
    /// </summary>
    [SerializeField] float barFadeInAttackStartDelay = 0.15f;


    [Header("References")]
    [SerializeField] Transform bounceParent;
    [SerializeField] MultiBarBar whiteBarVerticalSlider;
    [SerializeField] MultiBarBar whiteBarHorizontalSlider;
    [SerializeField] Transform barsParentTransform;
    [SerializeField] CanvasGroup barsCanvasGroup;

    [SerializeField] TextMeshProUGUI timerText;

    [SerializeField] float timerTextFadeTime = 0.5f;

    [SerializeField] GameObject barPrefab;

    /// <summary>
    /// Is true while there is currently a boss battle going on and the health bar is visible on screen.
    /// </summary>
    private bool active;

    /// <summary>
    /// Represents the current health bar.
    /// </summary>
    private int currentClearStage = 0;

    public MultiBarBar currentBarSlider;

    private bool lastBarWhite = false;

    [Header("Text")]
    [SerializeField] TextMeshProUGUI bossNameText;
    [SerializeField] TextMeshProUGUI phaseNameText;
    [SerializeField] float textFadeInTime = 0.5f, textFadeOutTime = 0.5f;
    [SerializeField] float textFadeInDistance = 50f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        barsCanvasGroup.alpha = 0;
    }

    public void InitBossHealthBar(string bossName, int barCount) {

        bossNameText.text = bossName;

        SetTimerText("");
        this.barCount = barCount;

        active = true;
        currentClearStage = barCount;
        lastBarWhite = false;

        whiteBarHorizontalSlider.transform.SetParent(transform);
        whiteBarVerticalSlider.transform.SetParent(transform);
        for (int i = barsParentTransform.childCount - 1; i >= 0; i--)
        {
            Destroy(barsParentTransform.GetChild(i).gameObject);
        }

        generatedBars = new MultiBarBar[barCount];

        // TODO: instantiate a mini bar thing for each of the bar guys
        for (int i = barCount - 1;  i >= 0; i--)
        {
            GameObject bar = Instantiate(barPrefab, barsParentTransform);
            
            generatedBars[i] = bar.GetComponent<MultiBarBar>();
            generatedBars[i].InitBar(GetComponent<RectTransform>().sizeDelta.x, miniBarWidth, i, colorsOrder[i], i == barCount - 1);
        }

        // tween canvasgroup alpha to 1
        LeanTween.alphaCanvas(barsCanvasGroup, 1, barFadeTime).setEaseInOutSine();
    }

    public void OnBossEnd() {
        // tween canvasgroup alpha to 0
        LeanTween.alphaCanvas(barsCanvasGroup, 0, barFadeTime).setEaseInOutSine();

    }

    public void SetBarRatio(float r) {
        currentBarSlider.SetFill(Mathf.Clamp01(r));

        /*
        if (r <= 0) {
            // TODO: set invuln timer, notify bosshealth component
            if (BossHealth.instance != null)
            {
                BossHealth.instance.OnHealthBarDepleted();
            } else
            {
                Debug.LogError("Health bar depleted, but BossHealth instance is null!");
            }
        }
        */
    }

    /// <summary>
    /// Initializes new bar with the given health. 
    /// </summary>
    public void InitNewBar(string phaseName, out float waitTime)
    {
        bool isWhiteBar = phaseName == "";

        SetTimerText("");

        FadeInPhaseNameText(phaseName);

        BossHealth bh = BossHealth.instance;
        if (bh != null)
        {
            bh.invulnerable = true;
        }

        // if last bar was not white (i.e. a health bar was destroyed last phase):
        if (!lastBarWhite)
        {
            currentClearStage--;
            
            waitTime = newBarExpandDelay + barExpandTime + (isWhiteBar ? whiteBarExpandTime + whiteBarDelay : 0) + barFadeInAttackStartDelay;
            // wait for delay, expand new health bar in, and expand nonspell bar in (if there is a nonspell)
            Utilities.Wait(gameObject, newBarExpandDelay).setOnComplete(() =>
            {

                // set current bar to correct bar in the array
                currentBarSlider = generatedBars[currentClearStage];

                // expand health bar in
                LeanTween.value(gameObject, currentBarSlider.GetBarFill(), 1, barExpandTime).setOnUpdate((float val) =>
                {
                    currentBarSlider.SetFill(val);
                }).setEaseOutSine().setOnComplete(() =>
                {
                    if (isWhiteBar)
                    {
                        BringDownWhiteBar();
                    } else
                    {
                        BossHealth.instance.invulnerable = false;
                    }
                });
            });
        } 
        else
        {
            waitTime = newBarExpandDelay + (isWhiteBar ? whiteBarExpandTime + whiteBarDelay : barCurtainFadeTime) + barFadeInAttackStartDelay;

            Utilities.Wait(gameObject, newBarExpandDelay).setOnComplete(() => {
                if (isWhiteBar)
                {
                    // if nonspell this phase:

                    // bring white bar down from top
                    // then make current bar equal to white bar
                    BringDownWhiteBar();
                } else
                {
                    // if spell this phase,                 

                    // make current bar equal to current bar
                    currentBarSlider = generatedBars[currentClearStage];

                    if (currentBarSlider.curtainUp)
                    {
                        // TODO: use shaders and stuff to make this look real cool

                        currentBarSlider.TweenCurtainAlpha(0, barCurtainFadeTime).setOnComplete(() =>
                        {
                            BossHealth.instance.invulnerable = false;
                        }).setEaseOutSine();
                    }
                    else
                    {
                        BossHealth.instance.invulnerable = false;
                    }

                }
            });
        }

        lastBarWhite =  isWhiteBar;
    }

    private void BringDownWhiteBar()
    {
        Utilities.Wait(gameObject, whiteBarDelay).setOnComplete(() =>
        {
            Transform barParent = generatedBars[currentClearStage].transform;

            whiteBarVerticalSlider.transform.SetParent(barParent);
            whiteBarHorizontalSlider.transform.SetParent(barParent);

            whiteBarVerticalSlider.ResetOffsets();
            whiteBarHorizontalSlider.ResetOffsets();

            // bring white bar down and set it as current bar 
            LeanTween.value(gameObject, 0, 1, whiteBarExpandTime).setOnUpdate((float val) =>
            {
                whiteBarVerticalSlider.SetFill(val);
            }).setOnComplete(() =>
            {
                generatedBars[currentClearStage].SetCurtainAlpha(barCurtainMaxAlpha);

                whiteBarVerticalSlider.SetFill(0);
                currentBarSlider = whiteBarHorizontalSlider; 
                currentBarSlider.SetFill(1);

                BossHealth.instance.invulnerable = false;

            });
        });
    }

    public void SetTimerText(string timeText)
    {
        if (timeText != "")
        {
            if (timerText.text == "")
            {
                Utilities.FadeText(timerText, 1, timerTextFadeTime).setEaseOutQuad();
            }

            timerText.text = timeText;

            
        } else
        {
            Utilities.FadeText(timerText, 0, timerTextFadeTime).setEaseInOutQuad().setOnComplete(() =>
            {
                timerText.text = "";
            });
        }
    }

    public void OnBarComplete() {

        FadeOutPhaseNameText();

        // bounce bar
        LeanTween.value(gameObject, maxBounceIntensity, 0, bounceTime).setOnUpdate((float val) =>
        {
            bounceParent.transform.localPosition = new Vector3(0, Mathf.Sin(Time.time * bounceFrequency) * val, 0);
        }).setEaseOutQuad();

        if (currentClearStage <= 0 && !lastBarWhite) {
            OnBossEnd();
        } else
        {
            // TODO: do different sounds for a white bar breaking and a regular bar breaking
            if (lastBarWhite)
            {
                
            }

            AudioManager.PlaySound("boss_phase_killed");

        }
    }

    public float GetWaitTime()
    {
        if (lastBarWhite) return whiteBarDelay + whiteBarExpandTime + barFadeInAttackStartDelay;
        else return newBarExpandDelay + barExpandTime + barFadeInAttackStartDelay;
    }

    private void FadeOutPhaseNameText()
    {
        if (phaseNameText.text != "")
        {
            LeanTween.value(1, 0, textFadeOutTime).setOnUpdate((float val) =>
            {
                Color c = phaseNameText.color;
                c.a = val;
                phaseNameText.color = c;
            }).setEaseOutSine();
        }
    }

    private void FadeInPhaseNameText(string phaseName)
    {
        phaseNameText.text = phaseName;

        if (phaseName != "")
        {
            Vector2 origin = Vector2.down * textFadeInDistance;
            RectTransform rt = phaseNameText.GetComponent<RectTransform>();
            LeanTween.value(0, 1, textFadeInTime).setOnUpdate((float val) =>
            {
                rt.anchoredPosition = Vector2.Lerp(origin, Vector2.zero, val);
                Color c = phaseNameText.color;
                c.a = val;
                phaseNameText.color = c;
            }).setEaseOutQuad();

            
        } 
    }
}
