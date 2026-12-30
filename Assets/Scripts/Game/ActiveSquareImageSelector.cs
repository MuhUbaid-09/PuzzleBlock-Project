using UnityEngine;
using UnityEngine.UI;

public class ActiveSquareImageSelector : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public bool updateImageOnReachedThreshold = false;

    void OnEnable()
    {
        UpdateSquareColorBaseOnCurrentPoints();

        if(updateImageOnReachedThreshold)
            GameEvents.UpdateSquareColor += UpdateSquareColor;
    }

    void OnDisable()
    {
        if(updateImageOnReachedThreshold)
            GameEvents.UpdateSquareColor -= UpdateSquareColor;
    }

    private void UpdateSquareColorBaseOnCurrentPoints()
    {
        foreach (var squareTexture in squareTextureData.activeTextureSquares)
        {
            if(squareTextureData.currentColor == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
            }
        }
    }

    private void UpdateSquareColor(Config.SquareColor color)
    {
        foreach (var squareTexture in squareTextureData.activeTextureSquares)
        {
            if(color == squareTexture.squareColor)
            {
                GetComponent<Image>().sprite = squareTexture.texture;
            }
        }
    }
}
