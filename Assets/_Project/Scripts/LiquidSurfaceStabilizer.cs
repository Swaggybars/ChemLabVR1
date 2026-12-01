
using UnityEngine;

public class LiquidSurfaceStabilizer : MonoBehaviour
{
    [Header("Liquid Movement")]
    [SerializeField] private float rotationSpeed = 8f;

    private Quaternion initialWorldRotation;

    private void Start()
    {
        // Sıvının başlangıçtaki dünya yönünü kaydet.
        initialWorldRotation = transform.rotation;
    }

    private void LateUpdate()
    {
        // Kabın dönüşünden bağımsız olarak sıvının
        // başlangıçtaki yatay yönünü korumasını sağla.
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            initialWorldRotation,
            1f - Mathf.Exp(-rotationSpeed * Time.deltaTime)
        );
    }
}
