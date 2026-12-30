using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class GameOverPopUp : MonoBehaviour
{
    [Header("Core References")]
    public GameObject gameOverPopUp;
    public GameObject losePopUp;
    public GameObject newbestScorePopUp;

    [Header("Juice References")]
    public Image darkenPanel;
    public RectTransform popupCard;
    public RectTransform tryAgainButton;

    [Header("Animation Settings")]
    public float fadeDuration = 0.25f;
    public float popupDuration = 0.35f;
    public float buttonDelay = 0.15f;

    private Vector3 _cardOriginalScale;
    private Vector3 _buttonOriginalScale;
    private float _darkenTargetAlpha = 0.6f;
    private Sequence _popupSequence;

    void Awake()
    {
        if (popupCard != null)
            _cardOriginalScale = popupCard.localScale;

        if (tryAgainButton != null)
            _buttonOriginalScale = tryAgainButton.localScale;

        if (darkenPanel != null)
            _darkenTargetAlpha = darkenPanel.color.a > 0f ? darkenPanel.color.a : 0.6f;
    }

    void Start()
    {
        gameOverPopUp.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.GameOver += _GameOver;
    }

    void OnDisable()
    {
        GameEvents.GameOver -= _GameOver;
        _popupSequence?.Kill();
    }

    private void _GameOver(bool newBestScore)
    {
        gameOverPopUp.SetActive(true);
        losePopUp.SetActive(!newBestScore);
        newbestScorePopUp.SetActive(newBestScore);
        AudioClip endClip = newBestScore ? AudioManager.Instance?.newBestScoreClip : AudioManager.Instance?.gameOverClip;
        AudioManager.Instance?.PlaySFX(endClip, 0.9f);
        PlayOpenAnimation(newBestScore);
    }

    private void PlayOpenAnimation(bool newBestScore)
    {
        _popupSequence?.Kill();
        _popupSequence = DOTween.Sequence().SetLink(gameObject);

        // Reset starting states so repeated opens never drift
        if (darkenPanel != null)
        {
            Color c = darkenPanel.color;
            c.a = 0f;
            darkenPanel.color = c;
            _popupSequence.Insert(0f, darkenPanel.DOFade(_darkenTargetAlpha, fadeDuration).SetEase(Ease.OutQuad));
        }

        if (popupCard != null)
        {
            popupCard.localScale = Vector3.zero;
            _popupSequence.Insert(0f, popupCard.DOScale(_cardOriginalScale, popupDuration).SetEase(Ease.OutBack));
        }

        if (tryAgainButton != null)
        {
            tryAgainButton.localScale = Vector3.zero;
            _popupSequence.Insert(buttonDelay, tryAgainButton.DOScale(_buttonOriginalScale, 0.25f).SetEase(Ease.OutBack));
        }

        // Punch the active header once the card settles
        Transform activeHeader = newBestScore ? newbestScorePopUp?.transform : losePopUp?.transform;
        if (activeHeader != null)
        {
            activeHeader.DOKill(true);
            _popupSequence.Insert(popupDuration * 0.7f, activeHeader.DOPunchScale(new Vector3(0.15f, 0.15f, 0f), 0.28f, 6, 0.5f));
        }
    }
}