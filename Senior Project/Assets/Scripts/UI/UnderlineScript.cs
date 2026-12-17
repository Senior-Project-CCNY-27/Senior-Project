using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnderlineScript : MonoBehaviour
{
    private TextMeshProUGUI buttonText;

    void Awake()
    {
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonText != null)
        {
            buttonText.fontStyle |= FontStyles.Underline;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonText != null)
        {
            buttonText.fontStyle &= ~FontStyles.Underline;
        }
    }
}
