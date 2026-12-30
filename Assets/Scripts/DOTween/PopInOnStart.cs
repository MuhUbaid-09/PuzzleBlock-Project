using UnityEngine;
using DG.Tweening;

public class PopInOnStart : MonoBehaviour
{
    [Header("Pop In On Start")]
    public float duration = 0.4f;
    public float delay = 0f;
    public Ease easeType = Ease.OutBack;

    [Header("Pop Out On Exit")]
    public float exitDuration = 0.3f;
    public float exitDelay = 0f;
    public Ease exitEaseType = Ease.InBack; // Slight pull-back before shrinking to zero

    private Vector3 originalScale;
    private Tween popTween;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        PlayPopIn();
    }

    public void PlayPopIn()
    {
        popTween?.Kill();
        transform.localScale = Vector3.zero;
        popTween = transform.DOScale(originalScale, duration)
                            .SetDelay(delay)
                            .SetEase(easeType)
                            .SetLink(gameObject);
    }

    public void PlayPopOut()
    {
        popTween?.Kill();
        popTween = transform.DOScale(Vector3.zero, exitDuration)
                            .SetDelay(exitDelay)
                            .SetEase(exitEaseType)
                            .SetLink(gameObject);
    }

    private void OnDisable()
    {
        popTween?.Kill();
        transform.localScale = originalScale;
    }
}