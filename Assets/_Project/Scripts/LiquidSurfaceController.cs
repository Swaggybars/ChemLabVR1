using UnityEngine;

public class LiquidSurfaceController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform container;
    [SerializeField] private Renderer liquidRenderer;

    [Header("Liquid Settings")]
    [Range(0.1f, 1f)]
    [SerializeField] private float fillAmount = 1f;

    private Material liquidMaterial;

    private float minHeightOffset;
    private float maxHeightOffset;

    private static readonly int PlanePoint =
        Shader.PropertyToID("_PlanePoint");

    private static readonly int PlaneNormal =
        Shader.PropertyToID("_PlaneNormal");

    private void Start()
    {
        if (container == null || liquidRenderer == null)
        {
            Debug.LogError("LiquidSurfaceController: References missing!", this);
            enabled = false;
            return;
        }

        MeshFilter meshFilter =
            liquidRenderer.GetComponent<MeshFilter>();

        if (meshFilter == null || meshFilter.sharedMesh == null)
        {
            Debug.LogError("Liquid mesh bulunamadı!", this);
            enabled = false;
            return;
        }

        liquidMaterial = liquidRenderer.material;

        Bounds bounds = meshFilter.sharedMesh.bounds;

        float minY = float.PositiveInfinity;
        float maxY = float.NegativeInfinity;

        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = bounds.center + Vector3.Scale(
                        bounds.extents,
                        new Vector3(x, y, z)
                    );

                    float worldY = liquidRenderer.transform
                        .TransformPoint(corner).y;

                    minY = Mathf.Min(minY, worldY);
                    maxY = Mathf.Max(maxY, worldY);
                }

        minHeightOffset = minY - container.position.y;
        maxHeightOffset = maxY - container.position.y;
    }

    private void LateUpdate()
    {
        float surfaceY = container.position.y +
            Mathf.Lerp(minHeightOffset, maxHeightOffset, fillAmount);

        Vector3 planePoint = new Vector3(
            container.position.x,
            surfaceY,
            container.position.z
        );

        liquidMaterial.SetVector(PlanePoint, planePoint);
        liquidMaterial.SetVector(PlaneNormal, Vector3.up);
    }

    public void SetFillAmount(float amount)
    {
        fillAmount = Mathf.Clamp01(amount);
    }
}
