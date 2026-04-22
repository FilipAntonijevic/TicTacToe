using UnityEngine;

/// <summary>
/// Keeps this RectTransform square, sized to the shortest side of its parent.
/// Attach to a center-pivoted, center-anchored RectTransform.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SquareAspect : MonoBehaviour
{
    [Range(0.1f, 1f)] public float fill = 1.0f;

    RectTransform rt;
    RectTransform parentRt;

    void Awake()
    {
        rt       = GetComponent<RectTransform>();
        parentRt = transform.parent as RectTransform;
        Apply();
    }

    void Update() => Apply();

    void Apply()
    {
        if (!parentRt) return;
        float s = Mathf.Min(parentRt.rect.width, parentRt.rect.height) * fill;
        if (s <= 0f) return;
        if (Mathf.Abs(rt.sizeDelta.x - s) > 0.5f)
            rt.sizeDelta = new Vector2(s, s);
    }
}
