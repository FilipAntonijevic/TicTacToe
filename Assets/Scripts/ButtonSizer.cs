using UnityEngine;

/// <summary>
/// Keeps a center-anchored RectTransform at a fixed pixel size,
/// regardless of screen orientation or resolution.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class ButtonSizer : MonoBehaviour
{
    public float width  = 90f;
    public float height = 90f;

    RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        Apply();
    }

    void Update() => Apply();

    void Apply()
    {
        if (Mathf.Abs(rt.sizeDelta.x - width)  > 0.5f ||
            Mathf.Abs(rt.sizeDelta.y - height) > 0.5f)
        {
            rt.sizeDelta = new Vector2(width, height);
        }
    }
}
