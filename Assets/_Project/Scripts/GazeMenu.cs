using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.EventSystems;
using UnityEngine.SpatialTracking;

// World space for stereo rendering. Standard UI raycasting remains available on desktop.
[RequireComponent(typeof(Canvas))]
public sealed class GazeMenu : MonoBehaviour
{
    public bool positionAtLaunch;
    public Image progress;
    private Camera eye;
    private Canvas canvas;
    private Button[] buttons;
    private Button focus;
    private float elapsed;
    private bool triggered, positioned, pressed;

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        eye = canvas.worldCamera ? canvas.worldCamera : Camera.main;
        canvas.worldCamera = eye;
        // Only the two menu cameras use a fixed viewpoint. Keep rotation for gaze selection.
        if (positionAtLaunch && eye && eye.TryGetComponent(out TrackedPoseDriver driver))
            driver.trackingType = TrackedPoseDriver.TrackingType.RotationOnly;
    }

    private void Start()
    {
        buttons = GetComponentsInChildren<Button>(true);
        // An XR loader can be running before the simulator publishes its first pose.
        if (positionAtLaunch && !Application.isMobilePlatform && !Application.isBatchMode &&
            !XRSettings.enabled && !XRSettings.isDeviceActive)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1440, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
    }

    private static bool Trigger(XRNode hand)
    {
        return InputDevices.GetDeviceAtXRNode(hand).TryGetFeatureValue(CommonUsages.triggerButton, out bool down) && down;
    }

    private void LateUpdate()
    {
        if (!eye || canvas.renderMode != RenderMode.WorldSpace) return;
        var head = eye.transform;
        if (positionAtLaunch && !positioned)
        {
            if (XRSettings.isDeviceActive && !InputDevices.GetDeviceAtXRNode(XRNode.Head).isValid) return;
            var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.5f) return;
            transform.SetPositionAndRotation(head.position + forward * 1.65f, Quaternion.LookRotation(forward));
            positioned = true;
        }

        var ray = new Ray(head.position, head.forward);
        Button hit = null;
        if (new Plane(transform.forward, transform.position).Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);
            foreach (var b in buttons)
            {
                if (!b.isActiveAndEnabled || !b.IsInteractable()) continue;
                var rect = (RectTransform)b.transform;
                if (!rect.rect.Contains(rect.InverseTransformPoint(point))) continue;
                hit = b;
                progress.rectTransform.position = point;
                break;
            }
        }

        bool down = Trigger(XRNode.LeftHand) || Trigger(XRNode.RightHand);
        bool click = down && !pressed;
        pressed = down;
        if (focus != hit)
        {
            var pointer = new PointerEventData(EventSystem.current);
            if (focus) focus.OnPointerExit(pointer);
            focus = hit;
            if (focus) focus.OnPointerEnter(pointer);
            elapsed = 0;
            triggered = false;
        }

        progress.enabled = hit && !triggered;
        if (!hit || triggered) return;
        elapsed += Time.unscaledDeltaTime;
        progress.fillAmount = Mathf.Clamp01(elapsed / 1.5f);
        if (click || elapsed >= 1.5f)
        {
            triggered = true;
            hit.onClick.Invoke();
        }
    }
}
