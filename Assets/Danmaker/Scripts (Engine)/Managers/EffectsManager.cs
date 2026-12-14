using UnityEngine;
using Unity.Cinemachine;
using System;

public class EffectsManager : MonoBehaviour
{

    #region Singleton
    public static EffectsManager instance;

    void Awake()
    {
        instance = this;
    }
    #endregion

    [Header("Screen Shake")]
    [SerializeField] CinemachineImpulseSource bossDeathShake;

    [Header("Background Curtain")]
    [SerializeField] SpriteRenderer backgroundCurtain;
    [SerializeField] float curtainFlashTime = 1.5f, curtainFlashFadeTime = 2;
    [SerializeField] float backgroundCurtainMaxAlpha = 0.3f;

    [SerializeField] float curtainFlashColorChangeTime = 0.3f;
    [SerializeField] float curtainFlashStartAlpha = 0.7f;
    


    public void DoBossDeathShake()
    {
        bossDeathShake.GenerateImpulse();
    }

    public void SetBackgroundCurtainVisible(bool visible)
    {
        LeanTween.cancel(backgroundCurtain.gameObject);
        Color c = backgroundCurtain.color;
        c.a = visible ? backgroundCurtainMaxAlpha : 0;
        backgroundCurtain.color = c;
    }

    public void FadeBackgroundCurtain(float to, float time)
    {
        LeanTween.value(backgroundCurtain.gameObject, backgroundCurtain.color.a, to, time).setOnUpdate((float val) =>
        {
            Color c = backgroundCurtain.color;
            c.a = val;
            backgroundCurtain.color = c;
        }).setEaseOutQuad();
    }

    public void FlashBackgroundCurtain()
    {
        LeanTween.cancel(backgroundCurtain.gameObject);
        
        Color startColor = Color.white;
        startColor.a = curtainFlashStartAlpha;
        backgroundCurtain.color = startColor;
        Color target = Color.black;
        target.a = backgroundCurtainMaxAlpha;

        LeanTween.value(backgroundCurtain.gameObject, 0, 1, curtainFlashColorChangeTime).setOnUpdate((float val) =>
        {
           backgroundCurtain.color = Color.Lerp(startColor, target, val); 
        }).setEaseOutQuad();

        Utilities.Wait(backgroundCurtain.gameObject, curtainFlashTime).setOnComplete(() =>
        {
           FadeBackgroundCurtain(0, curtainFlashFadeTime); 
        });
    }
}
