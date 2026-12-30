using UnityEngine;
using DG.Tweening;

public class SlideInOnStart : MonoBehaviour
{
    [Header("Enter From Off-Screen")]
    public Vector2 enterOffset = new Vector2(0f, -600f);
    public float enterDuration = 0.45f;
    public float enterDelay = 0f;
    public Ease enterEase = Ease.OutBack;

    [Header("Exit On Scene Change")]
    public Vector2 exitOffset = new Vector2(0f, -600f);
    public float exitDuration = 0.35f;
    public float exitDelay = 0f;
    public Ease exitEase = Ease.InBack;

    public Vector2 TargetPosition { get; private set; }

    private RectTransform rect;
    private FloatingEffect floater;
    private Tween moveTween;
    private bool isTargetCached;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        floater = GetComponent<FloatingEffect>();
        CacheTargetPosition();
    }

    public void CacheTargetPosition()
    {
        if (isTargetCached) return;

        if (rect == null)
            rect = GetComponent<RectTransform>();

        Canvas.ForceUpdateCanvases();
        TargetPosition = rect.anchoredPosition;
        isTargetCached = true;
    }

    private void OnEnable()
    {
        CacheTargetPosition();
        PlayEnter();
    }

    public void PlayEnter()
    {
        if (floater != null) floater.StopFloating();

        moveTween?.Kill();
        rect.anchoredPosition = TargetPosition + enterOffset;
        moveTween = rect.DOAnchorPos(TargetPosition, enterDuration)
                        .SetDelay(enterDelay)
                        .SetEase(enterEase)
                        .SetLink(gameObject)
                        .OnComplete(() =>
                        {
                            // Start floating only after the slide finishes
                            if (floater != null) floater.StartFloating();
                        });
    }

    public void PlayExit()
    {
        if (floater != null) floater.StopFloating();

        moveTween?.Kill();
        moveTween = rect.DOAnchorPos(TargetPosition + exitOffset, exitDuration)
                        .SetDelay(exitDelay)
                        .SetEase(exitEase)
                        .SetLink(gameObject);
    }

    private void OnDisable()
    {
        moveTween?.Kill();

        if (isTargetCached && rect != null)
            rect.anchoredPosition = TargetPosition;
    }
}