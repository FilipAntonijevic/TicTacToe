using UnityEngine;

/// <summary>
/// Keeps the HUD bar at a fixed pixel height regardless of screen orientation.
/// Attach to the HUD RectTransform (anchored top-stretch: anchorMin=(0,1), anchorMax=(1,1)).
/// Also repositions the GridArea so it always starts exactly below the HUD.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class HudSizer : MonoBehaviour
{
    [Tooltip("Fixed HUD height in reference pixels (CanvasScaler space)")]
    public float hudHeight = 160f;

    RectTransform rt;
    Canvas        rootCanvas;
    RectTransform gridAreaRt;

    void Awake()
    {
        rt         = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();
        // GridArea is a sibling named "GridArea"
        var gridAreaGO = transform.parent.Find("GridArea");
        if (gridAreaGO) gridAreaRt = gridAreaGO.GetComponent<RectTransform>();
        Apply();
    }

    void Update() => Apply();

    void Apply()
    {
        if (!rootCanvas) return;

        // Anchor HUD to top, fixed height downward
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        rt.offsetMin = new Vector2(0f, -hudHeight);
        rt.offsetMax = new Vector2(0f,  0f);

        // Keep GridArea filling everything below the HUD
        if (gridAreaRt != null)
        {
            gridAreaRt.anchorMin = new Vector2(0f, 0f);
            gridAreaRt.anchorMax = new Vector2(1f, 1f);
            gridAreaRt.offsetMin = new Vector2(0f, 0f);
            gridAreaRt.offsetMax = new Vector2(0f, -hudHeight);
        }
    }
}
