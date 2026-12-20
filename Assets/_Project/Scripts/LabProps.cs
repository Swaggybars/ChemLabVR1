using TMPro;
using UnityEngine;

// Runtime geometry shares a small palette. No physics shapes are added to grab volumes.
public sealed class LabProps : MonoBehaviour
{
    public Material Navy, White, Blue, Mint, Steel;

    void Awake()
    {
        Navy = Paint(0x172f49);
        White = Paint(0xf0f8ff);
        Steel = Paint(0x9bb8cf);
        Blue = Paint(0x1985ef);
        Mint = Paint(0x28d9bd);
    }

    static Material Paint(int rgb)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        return m;
    }

    void OnDestroy()
    {
        foreach(var m in new[]{Navy,White,Blue,Mint,Steel}) Destroy(m);
    }

    public static Transform Group(Transform parent, string label, Vector3 position)
    {
        var obj = new GameObject(label).transform;
        obj.SetParent(parent,false);
        obj.localPosition = position;
        return obj;
    }

    public static Transform Part(Transform parent, Material mat, Vector3 p, Vector3 size,
        PrimitiveType type = PrimitiveType.Cube)
    {
        var obj = GameObject.CreatePrimitive(type);
        var col = obj.GetComponent<Collider>();
        col.enabled = false;
        Destroy(col);
        obj.transform.SetParent(parent,false);
        obj.transform.localPosition = p;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = mat;
        return obj.transform;
    }

    public static TMP_Text Label(Transform parent, TMP_Text source, Vector3 p, string text, float width, float height)
    {
        var panel = new GameObject("Etiket",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
        panel.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)panel.transform;
        rt.SetParent(parent,false);
        rt.localPosition = p;
        rt.localScale = Vector3.one * height / 50;
        rt.sizeDelta = new Vector2(width*50/height,50);
        var label = Instantiate(source,rt,false);
        label.rectTransform.localRotation = Quaternion.identity;
        label.rectTransform.localScale = Vector3.one;
        label.rectTransform.sizeDelta = rt.sizeDelta;
        label.rectTransform.anchoredPosition3D = Vector3.zero;
        label.enableAutoSizing = false;
        label.fontSize = 34;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.text = text;
        return label;
    }

    public static void HideModel(Transform template)
    {
        foreach (var r in template.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
        foreach (var canvas in template.GetComponentsInChildren<Canvas>(true)) canvas.gameObject.SetActive(false);
    }
}
