using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    public List<ShapeData> shapeDatas;
    public List<Shape> shapeList;
    
    void Start()
    {
        _RequestNewShapes();   
    }

    void OnEnable()
    {
        GameEvents.RequestNewShapes += _RequestNewShapes;
    }

    void OnDisable()
    {
        GameEvents.RequestNewShapes -= _RequestNewShapes;
    }

    private void _RequestNewShapes()
    {
        foreach (var shape in shapeList)
        {
            var shapeIndex = Random.Range(0, shapeDatas.Count);
            shape.RequestNewShape(shapeDatas[shapeIndex]);
        } 
    }

    public Shape GetCurrentSelectedShape()
    {
        foreach (var shape in shapeList)
        {
            if(shape.IsOnStartPosition() == false && shape.IsAnyOfShapeSquareActive())
                return shape;
        }

        Debug.LogError("There is no shape selected");
        return null;
    }
}
