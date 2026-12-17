using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.EventSystems;
using UnityEngine.SpatialTracking;
using UnityEngine.InputSystem.Controls;
using XRController = UnityEngine.InputSystem.XR.XRController;

// Keep the serialized component so existing scenes retain their Canvas connections.
[RequireComponent(typeof(Canvas))]
[DefaultExecutionOrder(500)]
public sealed class GazeMenu : MonoBehaviour
{
    public bool positionAtLaunch;
    public Image progress;
    private Camera eye;
    private Canvas canvas;
    private Button[] buttons;
    private Button focus;
    private OVRCameraRig rig;
    private float trackedTime;
    private bool positioned;
    private readonly Pointer left = new Pointer();
    private readonly Pointer right = new Pointer();

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        eye = canvas.worldCamera ? canvas.worldCamera : Camera.main;
        canvas.worldCamera = eye;
        if (!eye) return;
        if (positionAtLaunch && eye.TryGetComponent(out TrackedPoseDriver driver))
            driver.trackingType = TrackedPoseDriver.TrackingType.RotationOnly;
        if (!positionAtLaunch) rig = eye.GetComponentInParent<OVRCameraRig>();
    }

    private void Start()
    {
        buttons = GetComponentsInChildren<Button>(true);
        if (positionAtLaunch && !Application.isMobilePlatform && !Application.isBatchMode &&
            !XRSettings.enabled && !XRSettings.isDeviceActive)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1440, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return;
        }
        // Avoid displaying the previous scene's orientation during XR startup.
        canvas.enabled = false;
        left.Setup(progress);
        right.Setup(Instantiate(progress, progress.transform.parent));
    }

    private void LateUpdate()
    {
        if (!eye || canvas.renderMode != RenderMode.WorldSpace) return;
        if (!positioned)
        {
            var hmd = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (XRSettings.isDeviceActive && (!hmd.isValid ||
                !hmd.TryGetFeatureValue(CommonUsages.deviceRotation, out _) ||
                (hmd.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && !tracked)))
            {
                trackedTime = 0;
                return;
            }
            trackedTime += Mathf.Min(.05f, Time.unscaledDeltaTime);
            if (trackedTime < .12f || !Align()) return;
            positioned = true;
            canvas.enabled = true;
        }

        var l = left.Read(XRController.leftHand, this);
        var r = right.Read(XRController.rightHand, this);
        UpdateSelection(l, r);
    }

    private bool Align()
    {
        Transform head = eye.transform;
        var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
        if (forward.sqrMagnitude < .01f) return false;
        forward.Normalize();
        if (positionAtLaunch)
            transform.SetPositionAndRotation(head.position + forward * 1.65f, Quaternion.LookRotation(forward));
        else if (rig)
        {
            // Move the tracking origin once. Preserve physical eye height, pitch and roll.
            Transform root = rig.transform;
            var spawn = root.position;
            root.Rotate(Vector3.up, Vector3.SignedAngle(forward, root.forward, Vector3.up), Space.World);
            root.position += Vector3.ProjectOnPlane(spawn - head.position, Vector3.up);
            transform.position = new Vector3(spawn.x, Mathf.Max(1.77f, head.position.y), transform.position.z);
        }
        return true;
    }

    private Ray WorldRay(Vector3 position, Quaternion rotation)
    {
        var direction = rotation * Vector3.forward;
        if (rig)
            return new Ray(rig.trackingSpace.TransformPoint(position), rig.trackingSpace.TransformDirection(direction));

        // The menu camera ignores translation. Cancel the same offset on the hands.
        var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
        if (!head.TryGetFeatureValue(CommonUsages.centerEyePosition, out Vector3 center))
            head.TryGetFeatureValue(CommonUsages.devicePosition, out center);
        return new Ray(eye.transform.position + position - center, direction);
    }

    private Button Hit(Ray ray, out Vector3 point)
    {
        point = default;
        if (!new Plane(transform.forward, transform.position).Raycast(ray, out float distance) || distance > 4f)
            return null;
        point = ray.GetPoint(distance);
        foreach (var b in buttons)
        {
            if (!b.isActiveAndEnabled || !b.IsInteractable()) continue;
            var rect = (RectTransform)b.transform;
            if (rect.rect.Contains(rect.InverseTransformPoint(point))) return b;
        }
        return null;
    }

    private void UpdateSelection(Button l, Button r)
    {
        Button click = right.clicked && r ? r : left.clicked ? l : null;
        Button hit = click ? click : r ? r : l;
        if (focus != hit)
        {
            var pointer = new PointerEventData(EventSystem.current);
            if (focus) focus.OnPointerExit(pointer);
            focus = hit;
            if (focus) focus.OnPointerEnter(pointer);
        }
        if (click) click.onClick.Invoke();
    }

    private sealed class Pointer
    {
        private Image dot;
        private LineRenderer line;
        private bool armed;
        public bool clicked { get; private set; }

        public void Setup(Image image)
        {
            dot = image;
            dot.enabled = false;
            dot.fillAmount = 1;
            dot.rectTransform.sizeDelta = Vector2.one * 15;
            dot.transform.SetAsLastSibling();
            var go = new GameObject("Controller ray");
            go.transform.SetParent(dot.transform.parent, false);
            line = go.AddComponent<LineRenderer>();
            line.enabled = false;
            line.sharedMaterial = Graphic.defaultGraphicMaterial;
            line.startWidth = .002f;
            line.endWidth = .003f;
            line.positionCount = 2;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
        }

        public Button Read(XRController device, GazeMenu menu)
        {
            if (device == null || !device.isTracked.isPressed)
            {
                armed = clicked = dot.enabled = line.enabled = false;
                return null;
            }
            var pos = device.TryGetChildControl<Vector3Control>("pointerPosition");
            var rot = device.TryGetChildControl<QuaternionControl>("pointerRotation");
            var q = rot?.ReadValue() ?? default;
            bool aim = pos != null && Quaternion.Dot(q,q) > .5f && pos.ReadValue().sqrMagnitude > .00001f;
            var ray = menu.WorldRay(aim ? pos.ReadValue() : device.devicePosition.ReadValue(),
                aim ? q : device.deviceRotation.ReadValue());
            var trigger = device.TryGetChildControl<AxisControl>("trigger");
            float pressure = trigger?.ReadValue() ?? 0;
            return Point(menu, ray, pressure);
        }

        public Button Point(GazeMenu menu, Ray ray, float pressure)
        {
            // A trigger held through a scene change must return to rest first.
            if (pressure < .3f) armed = true;
            clicked = armed && pressure >= .65f;
            if (clicked) armed = false;
            Button hit = menu.Hit(ray, out var point);
            var panel = (RectTransform)menu.transform;
            bool visible = point != default && panel.rect.Contains(panel.InverseTransformPoint(point));
            line.enabled = dot.enabled = visible;
            if (visible)
            {
                Color color = hit ? new Color(1,.81f,.28f) : new Color(.21f,1,.89f);
                dot.color = line.startColor = line.endColor = color;
                dot.transform.position = point - menu.transform.forward * .004f;
                line.SetPosition(0, ray.origin);
                line.SetPosition(1, dot.transform.position);
            }
            return hit;
        }
    }

#if UNITY_EDITOR
    public void TestPointer(Ray ray, bool useRight, float pressure)
    {
        var hit = (useRight ? right : left).Point(this, ray, pressure);
        UpdateSelection(useRight ? null : hit, useRight ? hit : null);
    }
#endif
}
