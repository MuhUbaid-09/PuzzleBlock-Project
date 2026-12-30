using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;
using DG.Tweening;
using UnityEngine.UI;

public class Grid : MonoBehaviour
{
    public ShapeStorage shapeStorage;
    public int columns = 0;
    public int rows = 0;
    public float squaresGap = 0.1f;
    public GameObject gridSquare;
    public Vector2 startPosition = new Vector2(0, 0);
    public float squareScale = 0.5f;
    public float everySquareOffset = 0;
    public SquareTextureData squareTextureData;

    private Vector2 _offset = new Vector2(0, 0);
    private List<GameObject> _gridSquares = new List<GameObject>();
    
    private LineIndicator _lineIndicator;

    private Config.SquareColor currentActiveSquareColor_ = Config.SquareColor.NotSet;
    
    private List<Config.SquareColor> colorsInTheGrid_ = new List<Config.SquareColor>();

    void Start()
    {
        _lineIndicator = GetComponent<LineIndicator>();
        CreateGrid();
        currentActiveSquareColor_ = squareTextureData.activeTextureSquares[0].squareColor;
    }

    void OnEnable() 
    {
        GameEvents.CheckIfShapeCanBePlaced += _CheckIfShapeCanBePlaced;     
        GameEvents.UpdateSquareColor += OnUpdateSquareColor;
        GameEvents.CheckIfPlayerLost += CheckIfPlayerLost;
    }

    void OnDisable()
    {
        GameEvents.CheckIfShapeCanBePlaced -= _CheckIfShapeCanBePlaced;
        GameEvents.UpdateSquareColor -= OnUpdateSquareColor;
        GameEvents.CheckIfPlayerLost -= CheckIfPlayerLost;
    }

    private void OnUpdateSquareColor(Config.SquareColor color)
    {
        currentActiveSquareColor_ = color;
    }

    private List<Config.SquareColor> GetAllSquareColorsInTheGrid()
    {
        var colors = new List<Config.SquareColor>();
        foreach (var square in _gridSquares)
        {
            var gridSquare = square.GetComponent<GridSquare>();
            if(gridSquare.SquareOccupied)
            {
                var color = gridSquare.GetCurrentColor();
                if(colors.Contains(color) == false)
                {
                    colors.Add(color);
                }
            }
        }

        return colors;
    }

    private void CreateGrid()
    {
        SpawnGridSquares();
        SetGridSquaresPositions();
    }

    private void SpawnGridSquares()
    {
        int square_index = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                _gridSquares.Add(Instantiate(gridSquare) as GameObject);
                GameObject gridObject = _gridSquares[_gridSquares.Count-1];
                gridObject.GetComponent<GridSquare>().SquareIndex = square_index;
                gridObject.transform.SetParent(this.transform);
                gridObject.transform.localScale = new Vector3(squareScale, squareScale, squareScale);
                gridObject.GetComponent<GridSquare>().SetImage(_lineIndicator.GetGridSquareIndex(square_index) % 2 == 0);
                square_index++;
            }
        }
    }

    private void SetGridSquaresPositions()
    {
        int column_number = 0;
        int row_number = 0;
        Vector2 square_gap_number = new Vector2(0, 0);
        bool row_moved = false;

        RectTransform square_rect = _gridSquares[0].GetComponent<RectTransform>();
        _offset.x = square_rect.rect.width * square_rect.transform.localScale.x + everySquareOffset;
        _offset.y = square_rect.rect.height * square_rect.transform.localScale.y + everySquareOffset;
        
        foreach (GameObject square in _gridSquares)
        {
            //Shift down when the row's filled
            if (column_number + 1 > columns)
            {
                square_gap_number.x = 0;

                column_number = 0;
                row_number++;
                row_moved = false;
            }

            float pos_x_offset = _offset.x * column_number + (square_gap_number.x * squaresGap);
            float pos_y_offset = _offset.y * row_number + (square_gap_number.y * squaresGap);

            if (column_number > 0 && column_number % 3 == 0)
            {
                square_gap_number.x++;
                pos_x_offset += squaresGap;
            }

            if(row_number > 0 && row_number % 3 == 0 && row_moved == false)
            {
                row_moved = true;
                square_gap_number.y++;
                pos_y_offset += squaresGap;
            }

            square.GetComponent<RectTransform>().anchoredPosition = new Vector2(startPosition.x + pos_x_offset, startPosition.y - pos_y_offset);

            square.GetComponent<RectTransform>().localPosition = new Vector3(startPosition.x + pos_x_offset, startPosition.y - pos_y_offset, 0);
            column_number++;
        }
    }
    
    private void _CheckIfShapeCanBePlaced()
    {
        List<int> squareIndexes = new List<int>();
        foreach (var square in _gridSquares)
        {
            var gridSquare = square.GetComponent<GridSquare>();
            if(gridSquare.Selected && !gridSquare.SquareOccupied)
            {
                squareIndexes.Add(gridSquare.SquareIndex);
                gridSquare.Selected = false;
                // gridSquare.ActivateSquare();
            }
        }

        var currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if(currentSelectedShape == null) return; //No selected shape

        if(currentSelectedShape.TotalSquareNumber == squareIndexes.Count)
        {
            foreach (var squareIndex in squareIndexes)
            {
                _gridSquares[squareIndex].GetComponent<GridSquare>().PlaceShapeOnBoard(currentActiveSquareColor_);

                foreach (var squareI in squareIndexes)
                {
                    var sq = _gridSquares[squareI];
                    sq.GetComponent<GridSquare>().PlaceShapeOnBoard(currentActiveSquareColor_);

                    // Placement impact punch (reset scale first so rapid drops never drift)
                    sq.transform.DOKill(true);
                    sq.transform.localScale = new Vector3(squareScale, squareScale, squareScale);
                    sq.transform.DOPunchScale(new Vector3(0.12f, -0.09f, 0f), 0.16f, 6, 0.5f);
                }
            }

            int shapeLeft = 0;
            foreach (var shape in shapeStorage.shapeList)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfShapeSquareActive())
                {
                    shapeLeft++;
                }
            }
        
            if(shapeLeft == 0)
            {
                GameEvents.RequestNewShapes();
            }
            else
            {
                GameEvents.SetShapeInactive();
            }
            CheckIfAnyLineIsCompleted();
            AudioManager.Instance?.PlaySFXRandomPitch(AudioManager.Instance.placeClip, 0.9f);
        }
        else
        {
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.invalidDropClip, 0.7f);
            GameEvents.MoveShapeToStartPosition();
        }
    }

    private void CheckIfAnyLineIsCompleted()
    {
        List<int[]> lines = new List<int[]>();

        //columns
        foreach (var column in _lineIndicator.columnIndexes)
        {
            lines.Add(_lineIndicator.GetVerticalLine(column));
        }
        
        //rows
        for (int row = 0; row < 9; row++)
        {
            List<int> data = new List<int>(9);
            for (int index = 0; index < 9; index++)
            {
                data.Add(_lineIndicator.line_data[row, index]);
            }

            lines.Add(data.ToArray());
        }

        //squares
        for (int square = 0; square < 9; square++)
        {
            List<int> data = new List<int>(9);
            for (int index = 0; index < 9; index++)
            {
                data.Add(_lineIndicator.square_data[square, index]);
            }

            lines.Add(data.ToArray());
        }

        //This line needs to becalled before CheckSquares...Completed
        colorsInTheGrid_ = GetAllSquareColorsInTheGrid(); 

        var completedLines = CheckIfSquaresAreCompleted(lines);

        if(completedLines >= 2)
        {
            GameEvents.ShowCongratulationsWriting();
        }

        int totalScores = 10 * completedLines;
        var bonusScores = ShouldPlayColorBonusAnimation();
        GameEvents.AddScores(totalScores + bonusScores);
        GameEvents.CheckIfPlayerLost();
    }

    private int ShouldPlayColorBonusAnimation()
    {
        var colorsInTheGridAfterLineRemoved = GetAllSquareColorsInTheGrid();
        Config.SquareColor colorToPlayBonusFor = Config.SquareColor.NotSet;

        foreach (var squareColor in colorsInTheGrid_)
        {
            if(colorsInTheGridAfterLineRemoved.Contains(squareColor) == false)
            {
                colorToPlayBonusFor = squareColor;   
            }
        }

        if(colorToPlayBonusFor == Config.SquareColor.NotSet)
        {
            // Debug.Log("Cannot find Color for Bonus");
            return 0;
        }

        //Should never play bonus for the current color
        if(colorToPlayBonusFor == currentActiveSquareColor_)
        {
            return 0;
        }

        GameEvents.ShowBonusScreen(colorToPlayBonusFor);

        return 50;
    }

    private int CheckIfSquaresAreCompleted(List<int[]> data)
    {
        List<int[]> completedLines = new List<int[]>();

        int linesCompleted = 0;

        foreach (var line in data)
        {
            bool lineCompleted = true;
            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                if(comp.SquareOccupied == false)
                {
                    lineCompleted = false;
                }
            }

            if(lineCompleted)
            {
                completedLines.Add(line);    
            }
        }

        HashSet<int> clearedIndexes = new HashSet<int>();

        foreach (var line in completedLines)
        {
            bool completed = false;
            int waveStep = 0;

            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();

                if (clearedIndexes.Add(squareIndex))
                {
                    if (ClearedBlockPool.Instance == null)
                    {
                        Debug.LogWarning("ClearedBlockPool.Instance is null! Make sure ClearedBlockPool is active in the scene.");
                    }
                    else
                    {
                        Image img = comp.activeImage != null ? comp.activeImage : comp.GetComponent<Image>();

                        ClearedBlockPool.Instance.SpawnScatterBlock(
                            comp.transform.position,
                            comp.transform.localScale,
                            img != null ? img.sprite : null,
                            img != null ? img.color : Color.white,
                            waveStep * 0.025f
                        );
                        waveStep++;
                    }
                }

                comp.Deactivate();
                completed = true;
            }

            foreach (var squareIndex in line)
            {
                var comp = _gridSquares[squareIndex].GetComponent<GridSquare>();
                comp.ClearOccupied();
            }

            if (completed)
            {
                linesCompleted++;
            }
        }

        // Micro-shake the board scaled by how many lines cleared at once
        if (linesCompleted > 0)
        {
            RectTransform gridRect = GetComponent<RectTransform>();
            if (gridRect != null)
            {
                gridRect.DOKill(true);
                float shakeStrength = Mathf.Clamp(8f + (linesCompleted * 4f), 8f, 22f);
                gridRect.DOShakeAnchorPos(0.22f, shakeStrength, 18);
            }
            float comboPitch = Mathf.Clamp(1f + (linesCompleted - 1) * 0.1f, 1f, 1.4f);
            AudioManager.Instance?.PlaySFX(AudioManager.Instance.lineClearClip, 1f, comboPitch);
        }
        
        return linesCompleted;
    }

    private void CheckIfPlayerLost()
    {
        int validShapes = 0;

        for (int index = 0; index < shapeStorage.shapeList.Count; index++)
        {
            var isShapeActive = shapeStorage.shapeList[index].IsAnyOfShapeSquareActive();
            if(CheckIfShapeCanBePlacedOnGrid(shapeStorage.shapeList[index]) && isShapeActive)
            {
                shapeStorage.shapeList[index]?.ActivateShape();
                validShapes++;
            }
        }

        if(validShapes == 0)
        {
            GameEvents.GameOver(false);
            Debug.Log("GAME OVER!");
        }
    }

    private bool CheckIfShapeCanBePlacedOnGrid(Shape currentShape)
    {
        ShapeData currentShapeData = currentShape.CurrentShapeData;
        int shapeColumns = currentShapeData.columns;
        int shapeRows = currentShapeData.rows;

        //Stored all index of filled up squares
        List<int> originalShapeFilledUpSquares = new List<int>();
        int squareIndex = 0;

        for (int rowIndex = 0; rowIndex < shapeRows; rowIndex++)
        {
            for (int columnIndex = 0; columnIndex < shapeColumns; columnIndex++)
            {
                if(currentShapeData.board[rowIndex].column[columnIndex])
                {
                    originalShapeFilledUpSquares.Add(squareIndex);
                }

                squareIndex++;
            }
        }

        if(currentShape.TotalSquareNumber != originalShapeFilledUpSquares.Count)
            Debug.LogError("Number of filled up squares are not the same as the original shape have.");
        
        var squareList = GetAllSquaresCombination(shapeColumns, shapeRows);

        bool canBePlaced = false;
        foreach (var number in squareList)
        {
            bool shapeCanBePlacedOnTheBoard = true;
            foreach (var squareIndexToCheck in originalShapeFilledUpSquares)
            {
                var comp = _gridSquares[number[squareIndexToCheck]].GetComponent<GridSquare>();
                if(comp.SquareOccupied)
                {
                    shapeCanBePlacedOnTheBoard = false;
                }
            }

            if(shapeCanBePlacedOnTheBoard)
            {
                canBePlaced = true; 
            }
        }

        return canBePlaced;
    }

    private List<int[]> GetAllSquaresCombination(int columns, int rows)
    {
        List<int[]> squareList = new List<int[]>();
        int lastColumnIndex = 0;
        int lastRowIndex = 0;

        int safeIndex = 0;

        while (lastRowIndex + (rows-1) < 9)
        {
            var rowData = new List<int>();
            for (int row = lastRowIndex; row < lastRowIndex + rows; row++)
            {
                for (int column = lastColumnIndex; column < lastColumnIndex + columns; column++)
                {
                    rowData.Add(_lineIndicator.line_data[row, column]);
                }
            }

            squareList.Add(rowData.ToArray());

            lastColumnIndex++;

            if(lastColumnIndex + (columns - 1) >= 9)
            {
                lastRowIndex++;
                lastColumnIndex = 0;
            }

            safeIndex++;
            if(safeIndex > 100)
            {
                break;
            }
        }

        return squareList;
    }
}


