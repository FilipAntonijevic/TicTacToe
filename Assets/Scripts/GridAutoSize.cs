using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Automatically sizes the GridLayoutGroup cells so the 3×3 grid
/// always fits within its RectTransform — works for both portrait and landscape.
/// </summary>
[RequireComponent(typeof(GridLayoutGroup))]
public class GridAutoSize : MonoBehaviour
{
    GridLayoutGroup glg;
    RectTransform   rt;

    void Awake()
    {
        glg = GetComponent<GridLayoutGroup>();
        rt  = GetComponent<RectTransform>();
    }

    void Update()
    {
        float w = rt.rect.width;
        float h = rt.rect.height;
        if (w <= 0 || h <= 0) return;

        // spacing between 3 columns / 3 rows
        float spacingX = glg.spacing.x * 2f;
        float spacingY = glg.spacing.y * 2f;

        float cellW = (w - spacingX) / 3f;
        float cellH = (h - spacingY) / 3f;
        float cell  = Mathf.Min(cellW, cellH);          // keep cells square

        if (Mathf.Abs(glg.cellSize.x - cell) > 0.5f)
            glg.cellSize = new Vector2(cell, cell);
    }
}
