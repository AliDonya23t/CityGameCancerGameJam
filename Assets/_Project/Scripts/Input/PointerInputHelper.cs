using UnityEngine;
using UnityEngine.InputSystem;

namespace CancerGame.Input
{
    /// <summary>
    /// Unified pointer input wrapper built on Unity's New Input System (Pointer.current).
    /// Works identically with Android touchscreens and Unity Editor mouse without legacy Input calls.
    /// </summary>
    public static class PointerInputHelper
    {
        public static bool IsPointerAvailable => Pointer.current != null;

        public static bool IsPressed =>
            Pointer.current != null && Pointer.current.press.isPressed;

        public static bool WasPressedThisFrame =>
            Pointer.current != null && Pointer.current.press.wasPressedThisFrame;

        public static bool WasReleasedThisFrame =>
            Pointer.current != null && Pointer.current.press.wasReleasedThisFrame;

        public static Vector2 ScreenPosition =>
            Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;

        public static Vector2 ScreenDelta =>
            Pointer.current != null ? Pointer.current.delta.ReadValue() : Vector2.zero;

        public static Vector3 GetWorldPosition(Camera cam)
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return Vector3.zero;

            Vector2 screenPos = ScreenPosition;
            float zDist = Mathf.Abs(cam.transform.position.z);
            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, zDist));
            world.z = 0f;
            return world;
        }
    }
}
