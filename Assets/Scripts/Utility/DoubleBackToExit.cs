using UnityEngine;
using UnityEngine.InputSystem;

public class DoubleBackToExit : MonoBehaviour
{
    public float exitTimeWindow = 2f;
    private float _lastBackPressTime = -1f;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Time.unscaledTime - _lastBackPressTime <= exitTimeWindow)
            {
                Application.Quit();
            }
            else
            {
                _lastBackPressTime = Time.unscaledTime;
            }
        }
    }
}