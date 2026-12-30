using UnityEngine;
using DG.Tweening;

public class BonusPopupAnim : MonoBehaviour
{
    [Header("Pop In")]
    public float popInDuration = 0.28f;
    public Ease popInEase = Ease.OutBack;

    [Header("Land Punch")]
    public float tiltPunchAngle = 8f;
    public float punchDuration = 0.25f;

    [Header("Hold & Exit")]
    public float holdDuration = 0.65f;
    public float driftUpDistance = 110f;
    public float exitDuration = 0.3f;
    public Ease exitEase = Ease.InBack;
    public bool disableOnComplete = true;

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Vector3 originalScale;
    private Vector2 originalAnchoredPos;
    private Sequence animSequence;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        originalScale = rect.localScale;
        originalAnchoredPos = rect.anchoredPosition;
    }

    private void OnEnable()
    {
        Play();
    }

    public void Play()
    {
        animSequence?.Kill();

        // Reset to clean starting state
        rect.anchoredPosition = originalAnchoredPos;
        rect.localScale = Vector3.zero;
        rect.localRotation = Quaternion.identity;

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        AudioManager.Instance?.PlaySFX(AudioManager.Instance.bonusClip, 1f);

        animSequence = DOTween.Sequence().SetLink(gameObject);

        // 1. Pop in
        animSequence.Append(rect.DOScale(originalScale, popInDuration).SetEase(popInEase));

        // 2. Quick playful tilt slap as it lands
        animSequence.Join(rect.DOPunchRotation(new Vector3(0f, 0f, tiltPunchAngle), punchDuration, 6, 0.5f));

        // 3. Hold so the player can read it
        animSequence.AppendInterval(holdDuration);

        // 4. Drift up, shrink to nothing, and fade out (if CanvasGroup is attached)
        animSequence.Append(rect.DOAnchorPosY(originalAnchoredPos.y + driftUpDistance, exitDuration).SetEase(Ease.OutQuad));
        animSequence.Join(rect.DOScale(Vector3.zero, exitDuration).SetEase(exitEase));

        if (canvasGroup != null)
        {
            animSequence.Join(canvasGroup.DOFade(0f, exitDuration).SetEase(Ease.InQuad));
        }

        animSequence.OnComplete(() =>
        {
            if (disableOnComplete)
                gameObject.SetActive(false);
        });
    }

    private void OnDisable()
    {
        animSequence?.Kill();

        if (rect != null)
        {
            rect.localScale = originalScale;
            rect.anchoredPosition = originalAnchoredPos;
            rect.localRotation = Quaternion.identity;
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }
}