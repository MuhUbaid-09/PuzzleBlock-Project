using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ButtonBounce : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public float pressedScale = 0.9f;
    public float duration = 0.1f;

    private Vector3 originalScale;
    private Tween bounceTween;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        AudioManager.Instance?.PlaySFXRandomPitch(AudioManager.Instance.buttonClickClip, 0.8f);
        bounceTween?.Kill();
        bounceTween = transform.DOScale(originalScale * pressedScale, duration)
                               .SetEase(Ease.OutQuad)
                               .SetLink(gameObject);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        bounceTween?.Kill();
        bounceTween = transform.DOScale(originalScale, 0.2f)
                               .SetEase(Ease.OutBack)
                               .SetLink(gameObject);
    }

    private void OnDisable()
    {
        bounceTween?.Kill();
    }
}