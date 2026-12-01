using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;

/// <summary>
/// 
/// MADE BY CLAUDE
/// 
/// </summary>

//Goes on the PARENT object of the cursor image
public class VirtualMouseScale : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRectTransform;
    [SerializeField] private VirtualMouseInput virtualMouseInput;

    [Header("Resolution Scaling")]
    [Tooltip("Resolution the cursor size is designed for (scale = baseScale)")]
    [SerializeField] private Vector2 referenceResolution = new Vector2(1920, 1080);

    [Tooltip("0 = scale with width, 1 = scale with height, 0.5 = blend of both (same as the CanvasScaler)")]
    [Range(0f, 1f)]
    [SerializeField] private float matchWidthOrHeight = 0.5f;

    [Tooltip("Cursor scale at the reference resolution")]
    [SerializeField] private float baseScale = 1f;

    private RectTransform rectTransform;
    private int lastScreenWidth;
    private int lastScreenHeight;

    void Awake()
    {
        rectTransform = (RectTransform)transform;

        //VirtualMouseInput sets the cursor position in screen pixels (anchoredPosition),
        //so this parent has to start at the bottom-left corner
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.zero;
        rectTransform.pivot = Vector2.zero;
        rectTransform.anchoredPosition = Vector2.zero;

        //The cursor also has to be anchored at the bottom-left,
        //otherwise its anchoredPosition doesn't match the position in pixels
        if (virtualMouseInput != null && virtualMouseInput.cursorTransform != null)
        {
            virtualMouseInput.cursorTransform.anchorMin = Vector2.zero;
            virtualMouseInput.cursorTransform.anchorMax = Vector2.zero;
        }

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
    }

    void LateUpdate()
    {
        if (canvasRectTransform == null || virtualMouseInput == null)
            return;

        //1) Parent: cancels the canvas scale so that 1 unit = 1 screen pixel
        float canvasScale = canvasRectTransform.localScale.x;
        if (canvasScale > 0f)
        {
            transform.localScale = Vector3.one / canvasScale;
        }

        RectTransform cursor = virtualMouseInput.cursorTransform;

        //2) Cursor image: scaled according to the current resolution (the one set by BtnManager.ChangeRes)
        if (cursor != null)
        {
            cursor.localScale = Vector3.one * baseScale * GetResolutionFactor();
        }

        //3) Keep the virtual mouse (and its image) inside the screen
        KeepVirtualMouseOnScreen(cursor);
    }

    private float GetResolutionFactor()
    {
        if (referenceResolution.x <= 0f || referenceResolution.y <= 0f)
            return 1f;

        //Same calculation as the CanvasScaler in "Scale With Screen Size" mode
        float logWidth = Mathf.Log(Screen.width / referenceResolution.x, 2);
        float logHeight = Mathf.Log(Screen.height / referenceResolution.y, 2);
        return Mathf.Pow(2, Mathf.Lerp(logWidth, logHeight, matchWidthOrHeight));
    }

    private void KeepVirtualMouseOnScreen(RectTransform cursor)
    {
        var mouse = virtualMouseInput.virtualMouse;
        if (mouse == null)
            return;

        Vector2 pos = mouse.position.ReadValue();

        //If the resolution changed, move the mouse to the same relative point on the screen
        //(e.g. if it was centered at 1920x1080, it stays centered at 1280x720)
        if ((Screen.width != lastScreenWidth || Screen.height != lastScreenHeight) &&
            lastScreenWidth > 0 && lastScreenHeight > 0)
        {
            pos.x *= (float)Screen.width / lastScreenWidth;
            pos.y *= (float)Screen.height / lastScreenHeight;
        }

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        pos.x = Mathf.Clamp(pos.x, 0f, Screen.width);
        pos.y = Mathf.Clamp(pos.y, 0f, Screen.height);

        if (pos != mouse.position.ReadValue())
        {
            InputState.Change(mouse.position, pos);
        }

        //VirtualMouseInput only moves the image when the stick/mouse moves,
        //so it has to be synced manually or it stays where it was (off screen)
        if (cursor != null)
        {
            cursor.anchoredPosition = pos;
        }
    }
}
