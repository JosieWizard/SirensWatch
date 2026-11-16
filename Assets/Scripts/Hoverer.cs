using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Hoverer : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    public TextMeshProUGUI text;
    public string normalText;
    public string hoverText;

    public void OnMouseEnter()
    {
        
    }

    public void OnMouseExit()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        text.SetText(hoverText);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        text.SetText(normalText);
    }
}
