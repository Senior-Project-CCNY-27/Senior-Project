using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UnderlineScript : MonoBehaviour
{
    private TMP_Text buttonText;
    private RectTransform rectTransform;
    private Canvas parentCanvas;
    private bool isHovering = false;

    private void Awake()
    {
        buttonText = GetComponentInChildren<TMP_Text>();
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
    }

    private void Update()
    {
        if (buttonText == null || rectTransform == null) return;

        // 1. Get the current mouse screen position (New Input System)
        Vector2 mousePos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        // NOTE: If you use the Legacy Input Manager instead, comment out the line above and use:
        // Vector2 mousePos = Input.mousePosition;

        // 2. Get the right camera (must be null for Screen Space - Overlay)
        Camera uiCamera = (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? parentCanvas.worldCamera
            : null;

        // 3. Check if the mouse is inside the button's rectangle
        bool hoveringNow = RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePos, uiCamera);

        // 4. Only update the text style when the hover state changes
        if (hoveringNow != isHovering)
        {
            isHovering = hoveringNow;
            if (isHovering)
                buttonText.fontStyle |= FontStyles.Underline;
            else
                buttonText.fontStyle &= ~FontStyles.Underline;
        }
    }

    private void OnDisable()
    {
        isHovering = false;
        if (buttonText != null)
            buttonText.fontStyle &= ~FontStyles.Underline;
    }
}
