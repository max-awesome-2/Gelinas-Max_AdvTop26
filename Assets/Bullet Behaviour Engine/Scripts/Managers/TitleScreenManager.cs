using UnityEngine;

public class TitleScreenManager : MonoBehaviour
{
    [SerializeField] Menu startMenu;


    private void Start()
    {
        // fade curtain in and open menu
        Curtain.instance.DoBackCurtain(false, 0.01f).setIgnoreTimeScale(true); // reset the back curtain too
        Curtain.instance.DoFrontCurtain(false, 1.5f).setEaseInQuad().setOnComplete(() =>
        {
            
            MenuManager.instance.OnPauseGame(startMenu);
        }).setIgnoreTimeScale(true);
    }
}
