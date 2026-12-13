using Oculus.Interaction;
using UnityEngine;

/// <summary>Returns dropped equipment to its starting pose without interrupting a grab.</summary>
[RequireComponent(typeof(Rigidbody), typeof(Grabbable))]
[DisallowMultipleComponent]
public sealed class BenchItemReturn : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float dropDistance = 0.45f;
    private Rigidbody body;
    private Grabbable grab;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool initiallyKinematic;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        grab = GetComponent<Grabbable>();
        startPosition = body.position;
        startRotation = body.rotation;
        initiallyKinematic = body.isKinematic;
    }

    private void FixedUpdate()
    {
        if (body.position.y >= startPosition.y - dropDistance || grab.GrabPoints.Count > 0)
            return;

        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        body.position = startPosition;
        body.rotation = startRotation;
        body.isKinematic = initiallyKinematic;
    }
}
