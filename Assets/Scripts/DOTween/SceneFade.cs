using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SceneFade : MonoBehaviour
{
    public static SceneFade Instance { get; private set; }

    public CanvasGroup fadeImage;
    public float exitWaitTime = 0.55f; // Wait for UI exits and block drops before switching
    public float fadeDuration = 0.25f;

    private Tween fadeTween;
    private Tween delayTween;
    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        fadeTween?.Kill();
        delayTween?.Kill();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isTransitioning = false;

        if (fadeImage == null) return;

        fadeTween?.Kill();
        fadeImage.alpha = 1f;
        fadeImage.blocksRaycasts = true;

        fadeTween = fadeImage.DOFade(0f, fadeDuration)
                             .SetEase(Ease.OutQuad)
                             .OnComplete(() => fadeImage.blocksRaycasts = false);
    }

    public void LoadSceneWithFade(string sceneName)
    {
        if (isTransitioning) return;
        isTransitioning = true;

        // Exit all SlideInOnStart UI elements
        SlideInOnStart[] slideItems = FindObjectsByType<SlideInOnStart>(FindObjectsSortMode.InstanceID);
        foreach (var item in slideItems)
        {
            item.PlayExit();
        }

        // Pop out all PopInOnStart UI elements into nothing
        PopInOnStart[] popItems = FindObjectsByType<PopInOnStart>(FindObjectsSortMode.InstanceID);
        foreach (var item in popItems)
        {
            item.PlayPopOut();
        }

        // Drop all BlockScatter pieces
        BlockScatter[] scatterBlocks = FindObjectsByType<BlockScatter>(FindObjectsSortMode.InstanceID);
        foreach (var block in scatterBlocks)
        {
            block.Scatter();
        }

        delayTween?.Kill();
        delayTween = DOVirtual.DelayedCall(exitWaitTime, () =>
        {
            if (fadeImage == null)
            {
                SceneManager.LoadScene(sceneName);
                return;
            }

            fadeTween?.Kill();
            fadeImage.blocksRaycasts = true;
            fadeTween = fadeImage.DOFade(1f, fadeDuration)
                                 .SetEase(Ease.InQuad)
                                 .OnComplete(() => SceneManager.LoadScene(sceneName));
        });
    }
}