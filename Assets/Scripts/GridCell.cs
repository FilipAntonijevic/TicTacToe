using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GridCell : MonoBehaviour
{
    [Header("References")]
    public Button button;
    public Image iconImage;
    public TextMeshProUGUI iconText;

    [Header("Sprites")]
    public Sprite xSprite;
    public Sprite oSprite;

    public int Row { get; private set; }
    public int Col { get; private set; }
    public GameManager.Player Value { get; private set; }

    private GameBoard board;

    public void Init(int row, int col, GameBoard board)
    {
        Row = row;
        Col = col;
        this.board = board;
        Value = GameManager.Player.None;
        button.onClick.AddListener(OnClick);
        Clear();
    }

    private void OnClick()
    {
        if (Value != GameManager.Player.None) return;
        if (GameManager.Instance == null || !GameManager.Instance.GameActive) return;
        board.OnCellClicked(this);
    }

    public void SetValue(GameManager.Player player)
    {
        Value = player;
        button.interactable = false;

        Sprite sprite = player == GameManager.Player.X ? xSprite : oSprite;
        if (sprite != null && iconImage != null)
        {
            iconImage.sprite = sprite;
            iconImage.enabled = true;
            if (iconText) iconText.enabled = false;
        }
        else if (iconText != null)
        {
            iconText.text = player == GameManager.Player.X ? "X" : "O";
            iconText.enabled = true;
        }

        // Pop animation
        transform.localScale = Vector3.zero;
        StartCoroutine(PopIn());
    }

    private System.Collections.IEnumerator PopIn()
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 0.2f;
            float s = Mathf.SmoothStep(0f, 1f, t);
            transform.localScale = Vector3.one * s;
            yield return null;
        }
        transform.localScale = Vector3.one;
    }

    public void Highlight()
    {
        if (iconImage) iconImage.color = Color.yellow;
        if (iconText)  iconText.color  = Color.yellow;
    }

    public void Clear()
    {
        Value = GameManager.Player.None;
        button.interactable = true;
        transform.localScale = Vector3.one;
        if (iconImage) { iconImage.sprite = null; iconImage.enabled = false; iconImage.color = Color.white; }
        if (iconText)  { iconText.text = ""; iconText.enabled = false; iconText.color = Color.white; }
    }
}
