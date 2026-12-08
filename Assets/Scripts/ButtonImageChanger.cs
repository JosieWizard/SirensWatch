using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonImageChanger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Image targetImage;
    public Sprite normalSprite;
    public Sprite pressedSprite;

    private void Awake()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        if (normalSprite == null && targetImage != null)
            normalSprite = targetImage.sprite;
    }

    // Triggers the moment the button is pressed down
    public void OnPointerDown(PointerEventData eventData)
    {
        if (targetImage != null && pressedSprite != null)
            targetImage.sprite = pressedSprite;
    }

    // Triggers the moment the button is released
    public void OnPointerUp(PointerEventData eventData)
    {
        if (targetImage != null && normalSprite != null)
            targetImage.sprite = normalSprite;
    }
}
