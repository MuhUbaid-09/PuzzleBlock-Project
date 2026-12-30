using UnityEngine;
using DG.Tweening;

public class FloatingEffect : MonoBehaviour
{
    public float moveDistance = 10f;
    public float duration = 1.6f;
    public float startDelay = 0f;

    private RectTransform rect;
    private SlideInOnStart slideScript;
    private float startY;
    private Tween floatTween;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        slideScript = GetComponent<SlideInOnStart>();
        startY = rect.anchoredPosition.y;
    }

    private void OnEnable()
    {
        // If SlideInOnStart is on this object, let it trigger StartFloating() after entering
        if (slideScript != null) return;

        StartFloating();
    }

    public void StartFloating()
    {
        if (rect == null)
            rect = GetComponent<RectTransform>();

        if (slideScript != null)
            startY = slideScript.TargetPosition.y;

        floatTween?.Kill();
        floatTween = rect.DOAnchorPosY(startY + moveDistance, duration)
                         .SetDelay(startDelay)
                         .SetEase(Ease.InOutSine)
                         .SetLoops(-1, LoopType.Yoyo)
                         .SetLink(gameObject);
    }

    public void StopFloating()
    {
        floatTween?.Kill();
    }

    private void OnDisable()
    {
        floatTween?.Kill();
    }
}