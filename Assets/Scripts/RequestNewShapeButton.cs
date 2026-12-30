using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RequestNewShapeButton : MonoBehaviour
{
    public int numberOfRequest = 3;
    public TextMeshProUGUI numberText;

    private int _currentNumberOfRequest;
    private Button _button;
    private bool _isLocked;

    void Start()
    {
        _currentNumberOfRequest = numberOfRequest;
        numberText.text = _currentNumberOfRequest.ToString();
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnButtonDown);
        Unlock();
    }

    private void OnButtonDown()
    {
        if(_isLocked == false)
        {
            _currentNumberOfRequest--;
            GameEvents.RequestNewShapes();
            GameEvents.CheckIfPlayerLost();
            if(_currentNumberOfRequest <= 0)
            {
                Lock();
            }
        }

        numberText.text = _currentNumberOfRequest.ToString();
    }

    private void Lock()
    {
        _isLocked = true;
        _button.interactable = false;
        numberText.text = _currentNumberOfRequest.ToString();
    }

    private void Unlock()
    {
        _isLocked = false;
        _button.interactable = true;
    }
}
