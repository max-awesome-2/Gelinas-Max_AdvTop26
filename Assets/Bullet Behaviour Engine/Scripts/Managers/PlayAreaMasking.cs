using UnityEngine;
using UnityEngine.UI;

public class PlayAreaMasking : MonoBehaviour
{
    [SerializeField] private RectTransform maskTransform, maskedTransform;
    [SerializeField] private Image editModeBG;
    [SerializeField] private SpriteRenderer playAreaSprite;
    [SerializeField] RectTransform playAreaCenterIndicator;

    [SerializeField] float viewportCenterOffset = -0.31f;
    [SerializeField] Camera displayCamera;

    private Bounds playAreaBounds;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnValidate()
    {
        {
            playAreaBounds = playAreaSprite.bounds;

            maskedTransform.SetParent(transform);

            Vector2 centerPos = Camera.main.ViewportToScreenPoint(new Vector2(0.5f, 0.5f));
            Vector2 topRight = Camera.main.WorldToScreenPoint(playAreaBounds.max);
            Vector2 bottomLeft = Camera.main.WorldToScreenPoint(playAreaBounds.min);

            maskTransform.GetComponent<Image>().sprite = playAreaSprite.sprite;

            editModeBG.enabled = false;
            maskedTransform.GetComponent<Image>().sprite = editModeBG.sprite;

            maskTransform.position = centerPos;
            maskTransform.sizeDelta = new Vector2(topRight.x - bottomLeft.x, topRight.y - bottomLeft.y);

            maskedTransform.SetParent(maskTransform);

            playAreaCenterIndicator.position = centerPos;
            playAreaCenterIndicator.sizeDelta = new Vector2(topRight.x - bottomLeft.x, topRight.y - bottomLeft.y);

        }
    }

}
