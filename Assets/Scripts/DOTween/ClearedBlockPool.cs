using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ClearedBlockPool : MonoBehaviour
{
    public static ClearedBlockPool Instance { get; private set; }

    [Header("Pool Setup")]
    public GameObject blockPrefab;     // UI Image prefab (no collider, Raycast Target OFF)
    public int initialPoolSize = 27;

    [Header("Lego Scatter Feel")]
    public float minSideSpread = 60f;
    public float maxSideSpread = 160f;
    public float hopHeight = 55f;
    public float maxRotation = 150f;
    public float fallDistance = 900f;
    public float hopDuration = 0.14f;
    public float fallDuration = 0.5f;

    private Queue<RectTransform> pool = new Queue<RectTransform>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        for (int i = 0; i < initialPoolSize; i++)
        {
            CreatePoolItem();
        }
    }

    private RectTransform CreatePoolItem()
    {
        GameObject obj = Instantiate(blockPrefab, transform);
        obj.SetActive(false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        pool.Enqueue(rect);
        return rect;
    }

    public void SpawnScatterBlock(Vector3 worldPosition, Vector3 matchScale, Sprite sprite, Color color, float delay = 0f)
    {
        RectTransform rect = pool.Count > 0 ? pool.Dequeue() : CreatePoolItem();
        Image img = rect.GetComponent<Image>();

        // Render pool container in front of the Grid
        transform.SetAsLastSibling();

        rect.gameObject.SetActive(true);
        rect.SetAsLastSibling();
        rect.position = worldPosition;
        rect.localScale = matchScale;
        rect.localRotation = Quaternion.identity;

        if (img != null)
        {
            if (sprite != null) img.sprite = sprite;

            // Match exact color and restore full alpha for reused pooled blocks
            color.a = 1f;
            img.color = color;
        }

        float totalDuration = hopDuration + fallDuration;
        float sideDir = Random.value > 0.5f ? 1f : -1f;
        float targetX = rect.anchoredPosition.x + sideDir * Random.Range(minSideSpread, maxSideSpread);
        float targetY = rect.anchoredPosition.y;
        float spinAngle = Random.Range(-maxRotation, maxRotation);

        Sequence seq = DOTween.Sequence();
        seq.SetDelay(delay);
        seq.SetLink(rect.gameObject);

        seq.Insert(0f, rect.DOAnchorPosX(targetX, totalDuration).SetEase(Ease.OutQuad));
        seq.Insert(0f, rect.DOAnchorPosY(targetY + hopHeight, hopDuration).SetEase(Ease.OutQuad));
        seq.Insert(hopDuration, rect.DOAnchorPosY(targetY - fallDistance, fallDuration).SetEase(Ease.InQuad));
        seq.Insert(0f, rect.DORotate(new Vector3(0f, 0f, spinAngle), totalDuration, RotateMode.FastBeyond360)
                           .SetEase(Ease.InQuad));

        if (img != null)
        {
            seq.Insert(totalDuration * 0.55f, img.DOFade(0f, totalDuration * 0.45f).SetEase(Ease.InQuad));
        }

        seq.OnComplete(() =>
        {
            rect.gameObject.SetActive(false);
            pool.Enqueue(rect);
        });
    }
}