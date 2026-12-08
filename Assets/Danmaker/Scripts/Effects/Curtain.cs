using UnityEngine;
using UnityEngine.UI;

public class Curtain : MonoBehaviour
{
    #region Singleton

    public static Curtain instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(backCurtainCanvas);

            LeanTween.reset();

        }
    }

    #endregion

    [SerializeField] private CanvasGroup backCurtain, frontCurtain;
    [SerializeField] GameObject backCurtainCanvas;

    /// <summary>
    /// Fades the curtain in/out over the given time.
    /// </summary>
    public LTDescr DoFrontCurtain(bool on, float time)
    {
        return DoCurtain(frontCurtain, on, time);
    }

    public LTDescr DoBackCurtain(bool on, float time)
    {
        return DoCurtain(backCurtain, on, time);
    }

    private LTDescr DoCurtain(CanvasGroup c, bool on, float time)
    {
        LeanTween.cancel(c.gameObject);

        return LeanTween.value(c.gameObject, on ? 0 : 1, on ? 1 : 0, time).setOnUpdate((float val) =>
        {
            c.alpha = val;
        });
    }

}
