using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class MenuManager : MonoBehaviour
{
    #region Singleton
    public static MenuManager instance;

    void Awake()
    {
        instance = this;

    }
    #endregion
    [SerializeField] bool manualPauseAllowed = true;

    [Header("Scene References")]
    [SerializeField] HCManager hcManager;

    [SerializeField] Transform optionInstancesParent;
    [SerializeField] GameObject optionInstancePrefab, keybindOptionInstancePrefab, sliderOptionInstancePrefab;
    [SerializeField] TextMeshProUGUI menuTitleText, menuSubtitleText;
    [SerializeField] CanvasGroup titleCanvasGroup;
    [SerializeField] GameObject menusParent;

    [Header("Animation Vars")]
    [SerializeField] float curtainTime = 0.25f;
    [SerializeField] float optionSlideInTime = 0.3f;
    [SerializeField] float optionSlideOffsetTime = 0.1f;
    [SerializeField] float slideInStartX = -100f;
    [SerializeField] string instanceChildSlidingPartName = "MovingBit";
    [SerializeField] Transform menuTitleTransform;
    [SerializeField] float menuTitleOffscreenX, menuTitleOnscreenX;
    [SerializeField] AnimationCurve optionEaseCurve;
    [SerializeField] float optionSwingInSoundOffset = -0.2f; // we might want to use the ease that slingshots the options forward then back again a little bit, but in that case we would want the sound to play a little BEFORE the actual tween finish - this offset represents that little bit
    [SerializeField] AnimationCurve optionAlphaCurve;

    [Header("Pause Menu")]
    [SerializeField] Menu pauseMenu;

    [Header("Selection Input")]
    [SerializeField] float optionSwitchWait = 0.2f;
    private float optionSwitchTimer;

    [Header("SliderInput")]
    [SerializeField] float sliderInputThreshold = 0.5f;
    [SerializeField] float sliderInputSensitivity = 1f;

    
    private Menu currentMenu;
    private int currentOptionIndex;
    private List<MenuOptionInstance> activeOptionInstances = new List<MenuOptionInstance>();
    public bool inputLockout = false;

    [HideInInspector]
    public bool paused;

    // CONTROLS
    private Vector2 directionalInput;

    // stores previous menus so we can go back to the previous one
    private Stack<Menu> menuStack = new Stack<Menu>();

    // cached for simplicity
    SliderMenuOptionInstance currentSliderOption;

    // use this for the sliding sound effect later
    private bool sliding;


    private void Start()
    {
        Vector3 pos = menuTitleTransform.localPosition;
        pos.x = menuTitleOffscreenX;
        menuTitleTransform.transform.localPosition = pos;
    }

    private void Update()
    {

        if (inputLockout)
        {
            return;
        }
        if (paused)
        {
            float y = directionalInput.y;

            if (y == 0) optionSwitchTimer = 0;

            // this section handles changing the currently selected option
            if (Time.unscaledTime > optionSwitchTimer)
            {

                if (y < 0)
                {
                    AudioManager.PlaySound("ui_switch_option");

                    activeOptionInstances[currentOptionIndex].OnDeSelected();

                    currentOptionIndex++;
                    currentOptionIndex %= currentMenu.options.Length;

                    OnSelectNewOption(activeOptionInstances[currentOptionIndex]);
                    optionSwitchTimer = Time.unscaledTime + optionSwitchWait;
                }
                else if (y > 0)
                {
                    AudioManager.PlaySound("ui_switch_option");

                    activeOptionInstances[currentOptionIndex].OnDeSelected();

                    currentOptionIndex--;
                    if (currentOptionIndex < 0) currentOptionIndex += currentMenu.options.Length;

                    OnSelectNewOption(activeOptionInstances[currentOptionIndex]);
                    optionSwitchTimer = Time.unscaledTime + optionSwitchWait;
                }
            }

            float x = directionalInput.x;

            if (currentSliderOption != null && Mathf.Abs(x) > sliderInputThreshold)
            {
                float change = Utilities.Map(Mathf.Abs(x), sliderInputThreshold, 1, 0, 1) * Mathf.Sign(x) * Time.unscaledDeltaTime * sliderInputSensitivity;
                currentSliderOption.ReceiveSliderInput(change);

                if (!sliding)
                {
                    // play audiosource + set pitch 
                }

                sliding = true;
            } else
            {
                if (sliding)
                {
                    // stop audio source
                }

                sliding = false;
            }
        }
    }

    /// <summary>
    /// Called after option selection is changed.
    /// </summary>
    /// <param name="optionInst">The newly selected option instance.</param>
    private void OnSelectNewOption(MenuOptionInstance optionInst)
    {
        activeOptionInstances[currentOptionIndex].OnSelected();

        if (optionInst.option.action == MenuOptionAction.Slider)
        {
            currentSliderOption = (SliderMenuOptionInstance)optionInst;
        } else
        {
            currentSliderOption = null;
        }

    }



    public void OnPauseGame(Menu initialMenu)
    {

        Time.timeScale = 0;

        paused = true;

        // destroy all active option instances;
        for (int i = activeOptionInstances.Count - 1; i >= 0; i--)
        {
            Destroy(activeOptionInstances[i].gameObject);
        }

        activeOptionInstances.Clear();

        inputLockout = true;

        if (manualPauseAllowed)
        {
            Curtain.instance.DoBackCurtain(true, curtainTime).setOnComplete(() =>
            {
                inputLockout = false;

                OnOpenMenu(initialMenu);
            }).setIgnoreTimeScale(true);
        }
        else
        {
            inputLockout = false;

            OnOpenMenu(initialMenu);
        }
    }

    private void OnUnpauseGame(bool tweenText = true)
    {

        inputLockout = true;

        if (tweenText)
        {
            TweenTextOffscreen().setOnComplete(() =>
            {
                ClosePauseMenu();
            });
        } else
        {
            ClosePauseMenu();
        }

        /*
        LeanTween.cancel(menusParent);
        LeanTween.value(menusParent, menuParentOnscreenX, menuParentOffscreenX, menuSlideTime).setOnUpdate((float val) =>
        {
            Vector3 pos = menusParent.transform.localPosition;
            pos.x = val;
            menusParent.transform.localPosition = pos;
        }).setIgnoreTimeScale(true);
        */


    }

    private void ClosePauseMenu()
    {
        Curtain.instance.DoBackCurtain(false, curtainTime).setOnComplete(() =>
        {
            inputLockout = false;
            Time.timeScale = 1;
            paused = false;
        }).setIgnoreTimeScale(true);
    }

    void OnOpenMenu(Menu m, bool addToStack = true)
    {

        inputLockout = true;
        currentMenu = m;

        // set title and subtitle
        menuTitleText.text = currentMenu.menuTitle;
        menuSubtitleText.text = currentMenu.menuSubtitle;

        if (addToStack) menuStack.Push(m);

        currentOptionIndex = 0;

        // destroy all active option instances;
        for (int i = activeOptionInstances.Count - 1; i >= 0; i--)
        {
            Destroy(activeOptionInstances[i].gameObject);
        }

        activeOptionInstances.Clear();
            
        // tween menu title on screen
        LeanTween.value(menuTitleOffscreenX, menuTitleOnscreenX, optionSlideInTime).setOnUpdate((float val) =>
        {
            Vector3 v = menuTitleTransform.localPosition;
            v.x = val;
            menuTitleTransform.localPosition = v;
        }).setIgnoreTimeScale(true).setEaseOutSine();

        LeanTween.value(0, 1, optionSlideInTime).setOnUpdate((float val) =>
        {
            titleCanvasGroup.alpha = val;
        }).setEase(optionAlphaCurve).setIgnoreTimeScale(true);


        // instantiate an option instance for each of the new options
        for (int i = 0; i < currentMenu.options.Length; i++)
        {
            var option = currentMenu.options[i];
            GameObject prefab = optionInstancePrefab;

            if (option.action == MenuOptionAction.Keybind) prefab = keybindOptionInstancePrefab;
            else if (option.action == MenuOptionAction.Slider) prefab = sliderOptionInstancePrefab;

            GameObject inst = Instantiate(prefab);
            MenuOptionInstance mInst = inst.GetComponent<MenuOptionInstance>();
            mInst.Init(option);
            inst.transform.SetParent(optionInstancesParent);

            activeOptionInstances.Add(mInst);

            // set its position off to the left of the screen
            Transform movingBit = inst.transform.Find(instanceChildSlidingPartName);
            Vector3 v = movingBit.localPosition;
            v.x = slideInStartX;
            movingBit.localPosition = v;


            LTDescr wait = Utilities.Wait(gameObject, (i + 1) * optionSlideOffsetTime).setOnComplete(() =>
            {
                LeanTween.value(slideInStartX, 0, optionSlideInTime).setOnUpdate((float val) =>
                {
                    Vector3 v = movingBit.localPosition;
                    v.x = val;
                    movingBit.localPosition = v;


                }).setIgnoreTimeScale(true).setEase(optionEaseCurve);

                CanvasGroup cg = inst.GetComponent<CanvasGroup>();
                LeanTween.value(0, 1, optionSlideInTime).setOnUpdate((float val) =>
                {
                    cg.alpha = val;
                }).setEase(optionAlphaCurve).setIgnoreTimeScale(true);
            }).setIgnoreTimeScale(true);
            
            // play sound a little before the tween completes
            Utilities.Wait(gameObject, i * optionSlideOffsetTime + optionSlideInTime + optionSwingInSoundOffset).setOnComplete(() =>
            {
                AudioManager.PlaySound("menu_option_swing_in");

            }).setIgnoreTimeScale(true);


            if (i == 0)
            {
                Utilities.Wait(gameObject, optionSlideInTime).setOnComplete(() =>
                {
                    mInst.OnSelected();
                }).setIgnoreTimeScale(true);
            }
            if (i == currentMenu.options.Length - 1)
            {
                Utilities.Wait(gameObject, i * optionSlideOffsetTime + optionSlideInTime).setOnComplete(() =>
                {
                    inputLockout = false;
                }).setIgnoreTimeScale(true);
            }
        }

    }

    void OnOptionConfirmed()
    {

        var o = activeOptionInstances[currentOptionIndex];

        // slider has no action associated with it so don't do anything
        if (o.option.action == MenuOptionAction.Slider) return;

        bool tweenOffFirst = true;

        if (o.option.action == MenuOptionAction.Keybind || o.option.action == MenuOptionAction.ResetKeybinds) tweenOffFirst = false;

        if (tweenOffFirst)
        {
            inputLockout = true;
            TweenTextOffscreen().setOnComplete(() =>
            {
                PerformOptionAction(o);
            });
        } else
        {
            PerformOptionAction(o);
        }
    }

    private LTDescr TweenTextOffscreen()
    {
        currentSliderOption = null;

       // tween menu text offscreen
       LeanTween.value(menuTitleOnscreenX, menuTitleOffscreenX, optionSlideInTime).setOnUpdate((float val) =>
        {
            Vector3 v = menuTitleTransform.localPosition;
            v.x = val;
            menuTitleTransform.localPosition = v;
        }).setIgnoreTimeScale(true).setEaseInQuad();;

        LeanTween.value(1, 0, optionSlideInTime).setOnUpdate((float val) =>
        {
            titleCanvasGroup.alpha = optionAlphaCurve.Evaluate(val);
        }).setIgnoreTimeScale(true);

        // tween active option instances back off screen one by one
        for (int i = 1; i <= currentMenu.options.Length; i++)
        {
            var optionInst = activeOptionInstances[i - 1];

            optionInst.OnDismiss();

            GameObject g = optionInst.gameObject;
            Transform movingBit = g.transform.Find(instanceChildSlidingPartName);


            Utilities.Wait(g, i * optionSlideOffsetTime).setOnComplete(() =>
            {
                LeanTween.value(0, slideInStartX, optionSlideInTime).setOnUpdate((float val) =>
                {
                    Vector3 v = movingBit.localPosition;
                    v.x = val;
                    movingBit.localPosition = v;
                }).setIgnoreTimeScale(true).setEaseInSine();

                CanvasGroup cg = g.GetComponent<CanvasGroup>();
                LeanTween.value(1, 0, optionSlideInTime).setOnUpdate((float val) =>
                {
                    cg.alpha = val;
                }).setEase(optionAlphaCurve).setIgnoreTimeScale(true);
            }).setIgnoreTimeScale(true);

        }

        // once last one is done, perform option action
        return Utilities.Wait(gameObject, (currentMenu.options.Length) * optionSlideOffsetTime + optionSlideInTime + 0.05f).setIgnoreTimeScale(true);
    }

    void PerformOptionAction(MenuOptionInstance inst)
    {
        var o = inst.option;

        if (o.action == MenuOptionAction.SubMenu)
        {
            if (o.subMenu != null)
            {
                OnOpenMenu(o.subMenu);
            } else
            {
                Debug.LogError($"Option in menu {currentMenu.name} has action type SubMenu, but its menu variable is null!");
            }
        }
        else
        {
            switch (o.action)
            {
                case MenuOptionAction.ReturnToGame:
                    OnUnpauseGame(false);
                    break;

                case MenuOptionAction.ExitToTitle:
                    //...
                    Curtain.instance.DoFrontCurtain(true, 1.5f).setEaseOutQuad().setOnComplete(() =>
                    {
                        // TODO: goto fake loading screen
                        SceneManager.LoadSceneAsync("TitleScreen");
                    }).setIgnoreTimeScale(true);
                    break;

                case MenuOptionAction.Keybind:
                    KeybindMenuOptionInstance k = (KeybindMenuOptionInstance) inst;
                    SettingsManager.instance.InitiateRebind(k);
                    break;

                case MenuOptionAction.ResetKeybinds:
                    SettingsManager.instance.ResetAllBindings();
                    break;

                case MenuOptionAction.StartGame:
                    Curtain.instance.DoFrontCurtain(true, 1.5f).setEaseOutQuad().setOnComplete(() =>
                    {
                        // TODO: goto fake loading screen
                        Time.timeScale = 1;
                        SceneManager.LoadSceneAsync("MainScene");
                      
                    }).setIgnoreTimeScale(true);
                    break;

                case MenuOptionAction.ExitGame:
                    Application.Quit();
                    break;

                case MenuOptionAction.UseContinue:

                    // uhh?
                    PlayerResourcesManager.instance.OnUseContinue();
                    HCSamplePlayerController.instance.OnUseContinue();
                    OnUnpauseGame(false);

                    break;

                case MenuOptionAction.StartFromBeginning:
                    OnUnpauseGame(false);
                    hcManager.RestartGame();
                    break;
            }
        }
    }

    #region Player Inputs
    public void OnMove(InputAction.CallbackContext ct)
    {
        directionalInput = ct.ReadValue<Vector2>();
    }

    public void OnConfirm(InputAction.CallbackContext ct)
    {
        if (inputLockout)
        {
            return;
        }

        // confirm
        if (ct.phase == InputActionPhase.Performed)
        {
            if (paused)
            {
                // select option
                OnOptionConfirmed();

                AudioManager.PlaySound("ui_select_option");
            }
        }
    }

    public void OnBack(InputAction.CallbackContext ct)
    {
        if (inputLockout)
        {
            return;
        }

        // back / cancel
        if (ct.phase == InputActionPhase.Performed)
        {
            if (paused)
            {
                // go to the previous menu - if there's no previous menu, unpause
                menuStack.Pop();

                AudioManager.PlaySound("menu_back");


                if (menuStack.Count > 0)
                {
                    inputLockout = true;
                    TweenTextOffscreen().setOnComplete(() =>
                    {
                        inputLockout = false;
                        OnOpenMenu(menuStack.Peek(), false);
                    });
                } else if (manualPauseAllowed)
                {
                    paused = false;

                    OnUnpauseGame();
                }
            }
        }
    }

    public void OnPause(InputAction.CallbackContext ct)
    {
        if (inputLockout)
        {
            return;
        }

        // pause / unpause
        if (ct.phase == InputActionPhase.Performed && manualPauseAllowed)
        {
            if (!paused)
            {
                paused = true;
                OnPauseGame(pauseMenu);
                AudioManager.PlaySound("pause");
            } else
            {
                paused = false;
                AudioManager.PlaySound("menu_back");
                OnUnpauseGame();

                menuStack.Clear();
            }
        }
    }

    #endregion
}
