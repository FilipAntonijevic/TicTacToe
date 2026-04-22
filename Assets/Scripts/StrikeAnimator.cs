using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a strike-through line + particle burst on the winning cells.
/// Attach to the Canvas. Call Play(cellA, cellB, cellC) when a win is detected.
/// </summary>
public class StrikeAnimator : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite flareSprite;
    public Sprite[] particleSprites;   // particle1-4

    [Header("Timing")]
    public float lineDuration   = 0.35f;  // how long the line draws
    public float flashDuration  = 0.18f;  // flare flash per winning cell
    public float burstDuration  = 0.55f;  // how long particles fly
    public float holdDuration   = 0.55f;  // how long everything stays visible
    public float fadeDuration   = 0.30f;  // fade out at end

    // ── internal pool ─────────────────────────────────────────────────────────
    GameObject        strikeLineGO;
    Image             strikeLineImg;
    RectTransform     strikeLineRt;

    const int PARTICLE_COUNT = 24;
    GameObject[]      particleGOs   = new GameObject[PARTICLE_COUNT];
    Image[]           particleImgs  = new Image[PARTICLE_COUNT];
    RectTransform[]   particleRts   = new RectTransform[PARTICLE_COUNT];

    GameObject[]      flareGOs      = new GameObject[3];
    Image[]           flareImgs     = new Image[3];
    RectTransform[]   flareRts      = new RectTransform[3];

    Canvas parentCanvas;

    // ── colours ───────────────────────────────────────────────────────────────
    static readonly Color LineColor     = new Color(0.25f, 0.10f, 0.02f, 1f); // dark brown
    static readonly Color ParticleColor = new Color(1f, 0.75f, 0.1f, 1f);
    static readonly Color FlareColor    = new Color(1f, 1f, 0.8f, 1f);

    // ─────────────────────────────────────────────────────────────────────────
    void Awake()
    {
        parentCanvas = GetComponentInParent<Canvas>();
        BuildPool();
    }

    void BuildPool()
    {
        // strike line
        strikeLineGO  = Make("StrikeLine", transform);
        strikeLineImg = strikeLineGO.AddComponent<Image>();
        strikeLineImg.color = LineColor;
        strikeLineRt  = strikeLineGO.GetComponent<RectTransform>();
        strikeLineGO.SetActive(false);

        // flares (one per winning cell)
        for (int i = 0; i < 3; i++)
        {
            flareGOs[i]  = Make($"Flare_{i}", transform);
            flareImgs[i] = flareGOs[i].AddComponent<Image>();
            if (flareSprite) { flareImgs[i].sprite = flareSprite; flareImgs[i].type = Image.Type.Simple; }
            flareImgs[i].color = FlareColor;
            flareRts[i]  = flareGOs[i].GetComponent<RectTransform>();
            flareRts[i].sizeDelta = new Vector2(160, 160);
            flareGOs[i].SetActive(false);
        }

        // particles
        for (int i = 0; i < PARTICLE_COUNT; i++)
        {
            particleGOs[i]  = Make($"Particle_{i}", transform);
            particleImgs[i] = particleGOs[i].AddComponent<Image>();
            Sprite spr = (particleSprites != null && particleSprites.Length > 0)
                ? particleSprites[i % particleSprites.Length] : null;
            if (spr) { particleImgs[i].sprite = spr; particleImgs[i].type = Image.Type.Simple; }
            particleImgs[i].color = ParticleColor;
            particleRts[i]  = particleGOs[i].GetComponent<RectTransform>();
            particleRts[i].sizeDelta = new Vector2(40, 40);
            particleGOs[i].SetActive(false);
        }
    }

    static GameObject Make(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    // ─────────────────────────────────────────────────────────────────────────
    /// <summary>Call this with the three winning GridCell components.</summary>
    public void Play(GridCell a, GridCell b, GridCell c)
    {
        StopAllCoroutines();
        StartCoroutine(Animate(a, b, c));
    }

    IEnumerator Animate(GridCell a, GridCell b, GridCell c)
    {
        Vector2 posA = WorldToCanvas(a.transform.position);
        Vector2 posB = WorldToCanvas(b.transform.position);
        Vector2 posC = WorldToCanvas(c.transform.position);
        Vector2 mid  = (posA + posC) * 0.5f;

        // ── 1. Draw strike line A→C ───────────────────────────────────────
        strikeLineGO.SetActive(true);
        strikeLineGO.transform.SetAsLastSibling();

        Vector2 dir    = posC - posA;
        float   length = dir.magnitude + 80f;   // slight overshoot
        float   angle  = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Pivot the rect at posA so it grows toward posC
        strikeLineRt.pivot            = new Vector2(0f, 0.5f);   // left edge is the start
        strikeLineRt.anchoredPosition = posA;
        strikeLineRt.sizeDelta        = new Vector2(0f, 18f);
        strikeLineRt.localRotation    = Quaternion.Euler(0, 0, angle);

        var lineCol = strikeLineImg.color;
        lineCol.a = 1f;
        strikeLineImg.color = lineCol;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / lineDuration;
            float w = Mathf.Lerp(0f, length, Mathf.SmoothStep(0f, 1f, t));
            strikeLineRt.sizeDelta = new Vector2(w, 18f);
            yield return null;
        }
        strikeLineRt.sizeDelta = new Vector2(length, 18f);

        // ── 2. Flash flare on each winning cell ───────────────────────────
        StartCoroutine(FlashFlare(0, posA));
        StartCoroutine(FlashFlare(1, posB));
        StartCoroutine(FlashFlare(2, posC));

        // ── 3. Burst particles from mid-point ────────────────────────────
        for (int i = 0; i < PARTICLE_COUNT; i++)
            StartCoroutine(BurstParticle(i, mid));

        // ── 4. Hold ───────────────────────────────────────────────────────
        yield return new WaitForSeconds(holdDuration);

        // ── 5. Fade out everything ────────────────────────────────────────
        float ft = 0f;
        while (ft < 1f)
        {
            ft += Time.deltaTime / fadeDuration;
            float alpha = Mathf.Lerp(1f, 0f, ft);
            SetAlpha(strikeLineImg, alpha);
            for (int i = 0; i < 3; i++)    SetAlpha(flareImgs[i],    alpha);
            for (int i = 0; i < PARTICLE_COUNT; i++) SetAlpha(particleImgs[i], alpha);
            yield return null;
        }

        Hide();
    }

    IEnumerator FlashFlare(int idx, Vector2 pos)
    {
        var go  = flareGOs[idx];
        var img = flareImgs[idx];
        var rt  = flareRts[idx];

        go.SetActive(true);
        go.transform.SetAsLastSibling();
        rt.anchoredPosition = pos;
        rt.sizeDelta        = new Vector2(40, 40);
        SetAlpha(img, 1f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / flashDuration;
            float s = Mathf.Lerp(40f, 200f, Mathf.SmoothStep(0f, 1f, t));
            rt.sizeDelta = new Vector2(s, s);
            yield return null;
        }
    }

    IEnumerator BurstParticle(int idx, Vector2 origin)
    {
        var go  = particleGOs[idx];
        var img = particleImgs[idx];
        var rt  = particleRts[idx];

        float angle  = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float speed  = Random.Range(180f, 520f);
        float spin   = Random.Range(-360f, 360f);
        float size   = Random.Range(22f, 58f);

        Vector2 vel = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

        go.SetActive(true);
        go.transform.SetAsLastSibling();
        rt.anchoredPosition = origin;
        rt.sizeDelta        = new Vector2(size, size);
        SetAlpha(img, 1f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / burstDuration;
            float ease   = 1f - t * t;                          // ease out
            rt.anchoredPosition = origin + vel * t * burstDuration;
            rt.localRotation    = Quaternion.Euler(0, 0, spin * t);
            SetAlpha(img, ease);
            yield return null;
        }

        go.SetActive(false);
    }

    void Hide()
    {
        strikeLineGO.SetActive(false);
        for (int i = 0; i < 3; i++)           flareGOs[i].SetActive(false);
        for (int i = 0; i < PARTICLE_COUNT; i++) particleGOs[i].SetActive(false);
    }

    static void SetAlpha(Image img, float a)
    {
        var c = img.color; c.a = a; img.color = c;
    }

    Vector2 WorldToCanvas(Vector3 worldPos)
    {
        if (parentCanvas == null) return worldPos;
        var cam = parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : parentCanvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.GetComponent<RectTransform>(),
            RectTransformUtility.WorldToScreenPoint(cam, worldPos),
            cam, out Vector2 local);
        return local;
    }
}
