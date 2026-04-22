using UnityEngine;

/// <summary>
/// Sizes a popup so it always looks like a popup (not full-screen)
/// regardless of screen orientation or resolution.
/// Attach to a center-pivoted, center-anchored RectTransform.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class PopupSizer : MonoBehaviour
{
    RectTransform rt;
    Canvas        rootCanvas;

    void Awake()
    {
        rt          = GetComponent<RectTransform>();
        rootCanvas  = GetComponentInParent<Canvas>();
        Apply();
    }

    void Update() => Apply();

    void Apply()
    {
        if (!rootCanvas) return;
        var crt = rootCanvas.GetComponent<RectTransform>();
        float cw = crt.rect.width;
        float ch = crt.rect.height;
        if (cw <= 0f || ch <= 0f) return;

        bool landscape = cw > ch;

        // Portrait:  88% wide, 53% tall
        // Landscape: 72% wide, 91% tall  (narrower so it doesn't fill the wide screen)
        float w = landscape ? cw * 0.72f : cw * 0.88f;
        float h = landscape ? ch * 0.91f : ch * 0.53f;

        if (Mathf.Abs(rt.sizeDelta.x - w) > 0.5f || Mathf.Abs(rt.sizeDelta.y - h) > 0.5f)
            rt.sizeDelta = new Vector2(w, h);
    }
}
