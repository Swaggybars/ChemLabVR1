
using UnityEngine;

public class MeshBoundsDebugger : MonoBehaviour
{
    private void Start()
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();

        if (meshFilter == null || meshFilter.sharedMesh == null)
        {
            Debug.LogError("Mesh bulunamadı!", this);
            return;
        }

        Bounds bounds = meshFilter.sharedMesh.bounds;

        Debug.Log("MESH ÖLÇÜLERİ: " + bounds.size);
        Debug.Log("MESH MERKEZİ: " + bounds.center);
        Debug.Log("DÜNYA KONUMU: " + transform.position);
    }
}
