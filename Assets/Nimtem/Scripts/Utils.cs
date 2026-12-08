using UnityEngine;
using UnityEngine.InputSystem;

public class Utils
{
    public static Vector2 MouseDeltaPosition()
    {
        if (Application.isMobilePlatform) return AndroidDeltaPosition();
        return PCMouseDeltaPosition();
    }
    private static Vector2 PCMouseDeltaPosition() => Mouse.current.delta.ReadValue();
    private static Vector2 AndroidDeltaPosition()
    {
        
        if (Touchscreen.current.touches.Count != 0)
        {
            return Input.GetTouch(0).deltaPosition;
        }
        return Vector2.zero;
    }
    public static bool IsLeftButtonWasReleased()
    {
        if (Application.isMobilePlatform) return AndroidTouchWasReleased();
        return PCMouseLeftButtonWasReleased();
    }
    private static bool PCMouseLeftButtonWasReleased() => Mouse.current.leftButton.wasReleasedThisFrame;
    private static bool AndroidTouchWasReleased()
    {
        
        if (Touchscreen.current.touches.Count != 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == UnityEngine.TouchPhase.Ended || touch.phase == UnityEngine.TouchPhase.Canceled)
            {
                return true;
            }
        }
        return false;
    }
    public static Vector3 MouseCameraPosition() => Camera.main.ScreenToWorldPoint(MousePosition());
    private static Vector2 _androidLastPos;
    public static Vector2 MousePosition()
    {
        if (Application.isMobilePlatform) return AndroidTouchPosition();
        return PCMousePosition();
    }
    private static Vector2 PCMousePosition() => Mouse.current.position.ReadValue();
    private static Vector2 AndroidTouchPosition()
    {
        
        if (Touchscreen.current.touches.Count != 0)
        {
            Vector2 pos = Touchscreen.current.touches[0].position.ReadValue();
            
            _androidLastPos = pos;
            return pos;
        }
        return _androidLastPos;
    }
}