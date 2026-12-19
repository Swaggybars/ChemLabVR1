using Oculus.Interaction;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Grabbable))]
[DisallowMultipleComponent]
public sealed class BenchItemReturn : MonoBehaviour
{
    [SerializeField] private Transform bench;
    private Collider surface;
    private Rigidbody body;
    private Grabbable grab;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool initiallyKinematic;
    private float outsideTime;

    public bool IsHeld => grab && grab.GrabPoints.Count > 0;
    public event System.Action Returned;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        grab = GetComponent<Grabbable>();
        surface = bench ? bench.GetComponent<Collider>() : null;
        startPosition = body.position;
        startRotation = body.rotation;
        initiallyKinematic = body.isKinematic;
    }

    private void FixedUpdate()
    {
        if (IsHeld)
        {
            outsideTime = 0;
            return;
        }

        Vector3 p = body.worldCenterOfMass;
        Bounds area = surface ? surface.bounds : new Bounds(startPosition, new Vector3(2, 0, 2));
        bool below = p.y < area.max.y - 0.08f;
        bool outside = p.x < area.min.x || p.x > area.max.x || p.z < area.min.z || p.z > area.max.z;
        // An item caught on another collider may never reach the floor.
        bool suspended = body.isKinematic && p.y > area.max.y + 0.33f;
        outsideTime = outside || suspended ? outsideTime + Time.fixedDeltaTime : 0;
        if (below || outsideTime >= 0.45f)
            ReturnHome();
    }

    public void ReturnHome()
    {
        MoveTo(startPosition, startRotation);
        if (!IsHeld) Returned?.Invoke();
    }

    public void SetHome(Vector3 position, Quaternion rotation)
    {
        startPosition = position;
        startRotation = rotation;
        MoveTo(position, rotation);
    }

    public void MoveTo(Vector3 position, Quaternion rotation)
    {
        if (IsHeld) return;
        outsideTime = 0;
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        // Clear the interpolated fall pose before restoring a stationary kinematic body.
        var interpolation = body.interpolation;
        body.interpolation = RigidbodyInterpolation.None;
        body.isKinematic = initiallyKinematic;
        body.position = position;
        body.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);
        body.interpolation = interpolation;
    }
}
