using UnityEngine;
using DG.Tweening;

public class BlockScatter : MonoBehaviour
{
    [Header("Light Bump")]
    public float minSideSpread = 60f;
    public float maxSideSpread = 160f;
    public float hopHeight = 45f;        // Small upward hop when bumped
    public float maxRotation = 120f;     // Gentle tumble angle

    [Header("Gravity Fall")]
    public float fallDistance = 900f;    // How far down off the screen it drops
    public float hopDuration = 0.14f;
    public float fallDuration = 0.5f;
    public float delay = 0f;

    [Header("Optional")]
    public bool fadeOutAtEnd = true;

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Vector2 startPos;
    private Vector3 startScale;
    private Quaternion startRot;
    private Sequence scatterSeq;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        startPos = rect.anchoredPosition;
        startScale = transform.localScale;
        startRot = transform.localRotation;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Scatter()
    {
        // Stop FloatingEffect on the same object so Y position doesn't fight
        FloatingEffect floater = GetComponent<FloatingEffect>();
        if (floater != null) floater.StopFloating();

        scatterSeq?.Kill();
        scatterSeq = DOTween.Sequence();
        scatterSeq.SetDelay(delay);
        scatterSeq.SetLink(gameObject);

        float totalDuration = hopDuration + fallDuration;

        // Slight random push left or right
        float sideDir = Random.value > 0.5f ? 1f : -1f;
        float targetX = startPos.x + sideDir * Random.Range(minSideSpread, maxSideSpread);
        float spinAngle = Random.Range(-maxRotation, maxRotation);

        // 1. Horizontal drift (smooth, light push)
        scatterSeq.Insert(0f, rect.DOAnchorPosX(targetX, totalDuration).SetEase(Ease.OutQuad));

        // 2. Small hop up, then fall down like gravity
        scatterSeq.Insert(0f, rect.DOAnchorPosY(startPos.y + hopHeight, hopDuration).SetEase(Ease.OutQuad));
        scatterSeq.Insert(hopDuration, rect.DOAnchorPosY(startPos.y - fallDistance, fallDuration).SetEase(Ease.InQuad));

        // 3. Gentle tumble
        scatterSeq.Insert(0f, transform.DORotate(new Vector3(0f, 0f, spinAngle), totalDuration, RotateMode.FastBeyond360)
                                      .SetEase(Ease.InQuad));

        // 4. Optional fade near the end
        if (fadeOutAtEnd)
        {
            scatterSeq.Insert(totalDuration * 0.55f, canvasGroup.DOFade(0f, totalDuration * 0.45f).SetEase(Ease.InQuad));
        }
    }

    public void ResetBlock()
    {
        scatterSeq?.Kill();
        rect.anchoredPosition = startPos;
        transform.localScale = startScale;
        transform.localRotation = startRot;
        canvasGroup.alpha = 1f;
    }

    private void OnDisable()
    {
        scatterSeq?.Kill();
    }
}