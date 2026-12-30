using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
[System.Serializable]
public class SquareTextureData : ScriptableObject
{
    [System.Serializable]
    public class TextureData
    {
        public Sprite texture;
        public Config.SquareColor squareColor;
    }

    public int tresholdVal = 10;
    private const int StartTresholdVal = 100;
    public List<TextureData> activeTextureSquares;

    public Config.SquareColor currentColor;
    private Config.SquareColor _nextColor;

    public int GetCurrentColorIndex()
    {
        int currentIndex = 0;

        for (int index = 0; index < activeTextureSquares.Count; index++)
        {
            if(activeTextureSquares[index].squareColor == currentColor)
            {
                currentIndex = index;
            }
        }

        return currentIndex;
    }

    public void UpdateColor(int current_score)
    {
        currentColor = _nextColor;
        int currentColorIndex = GetCurrentColorIndex();

        if(currentColorIndex == activeTextureSquares.Count - 1)
        {
            _nextColor = activeTextureSquares[0].squareColor;
        }
        else
        {
            _nextColor = activeTextureSquares[currentColorIndex + 1].squareColor;
        }

        tresholdVal = StartTresholdVal + current_score;
    }

    public void SetStartColor()
    {
        tresholdVal = StartTresholdVal;
        currentColor = activeTextureSquares[0].squareColor;
        _nextColor = activeTextureSquares[1].squareColor;
    }

    void Awake()
    {
        SetStartColor();
    }

    void OnEnable()
    {
        SetStartColor();
    }
}
