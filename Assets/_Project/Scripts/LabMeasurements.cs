using TMPro;
using UnityEngine;
using static LabProps;

// A reusable virtual probe. The experiment supplies the readings and indicator model.
public sealed class LabMeasurements : MonoBehaviour
{
    public float PH { get; private set; }
    public float Temperature { get; private set; }
    public Color Indicator { get; private set; }
    public bool Visible => display.gameObject.activeSelf;
    Transform display, bulb, cursor;
    TMP_Text phValue, tempValue;
    Renderer liquid;
    Material original, indicatorMaterial;
    MaterialPropertyBlock colorBlock;
    Material[] spectrum;
    static readonly Color[] colors = {
        new(1,.045f,.075f), new(1,.24f,.02f), new(1,.66f,.02f), new(1,.94f,.07f),
        new(.05f,.91f,.38f), new(.02f,.65f,1), new(.14f,.27f,1), new(.66f,.08f,1)
    };
    static readonly float[] stops = { 0,3,4,6,7,8,10,12 };

    public void Initialize(ExperimentStation station, GuidedBench lab, LabProps p)
    {
        colorBlock = new MaterialPropertyBlock();
        liquid = station.liquid.GetComponent<Renderer>();
        original = liquid.sharedMaterial;
        indicatorMaterial = new Material(original);
        indicatorMaterial.EnableKeyword("_EMISSION");
        display = Group(transform,"pH ve sıcaklık",Vector3.zero);
        display.position = station.dock.position + new Vector3(-.173f,.091f,.031f);
        display.rotation = Quaternion.Euler(41,-24,0);
        Part(display,p.Navy,Vector3.zero,new(.209f,.134f,.021f));
        Label(display,lab.copy,new(0,.048f,-.012f),"SANAL ÖLÇÜM",.18f,.024f).color = new(.44f,1,.91f);
        phValue = Label(display,lab.copy,new(0,.021f,-.012f),"",.17f,.033f);
        tempValue = Label(display,lab.copy,new(0,-.039f,-.012f),"",.173f,.032f);
        spectrum = new Material[15];
        for (int i=0;i<spectrum.Length;i++)
        {
            spectrum[i] = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = UniversalIndicator(i) };
            Part(display,spectrum[i],new((i-7)*.012f,-.003f,-.012f),new(.0115f,.009f,.002f));
        }
        cursor = Part(display,p.White,new(0,-.014f,-.012f),new(.007f,.009f,.003f));
        Part(display,p.Steel,new(0,-.058f,-.012f),new(.18f,.005f,.002f));
        bulb = Part(display,spectrum[0],Vector3.zero,Vector3.one);
        Hide();
    }

    public static Color UniversalIndicator(float ph)
    {
        for (int i=1; i<stops.Length; i++)
            if (ph <= stops[i]) return Color.Lerp(colors[i-1],colors[i],Mathf.InverseLerp(stops[i-1],stops[i],ph));
        return colors[^1];
    }

    public void SetLiquidColor(Color color)
    {
        Indicator = color;
        color.a = .88f;
        if (liquid.sharedMaterial != indicatorMaterial) liquid.sharedMaterial = indicatorMaterial;
        liquid.GetPropertyBlock(colorBlock);
        colorBlock.SetColor("_BaseColor",color);
        colorBlock.SetColor("_Color",color);
        colorBlock.SetColor("_EmissionColor",color.linear*.38f);
        liquid.SetPropertyBlock(colorBlock);
    }

    public void Read(float ph, float temperature, Color color)
    {
        PH = ph;
        Temperature = temperature;
        display.gameObject.SetActive(true);
        phValue.text = $"pH   {ph:F2}";
        tempValue.text = $"{temperature:F1} °C";
        cursor.localPosition = new((Mathf.Clamp(ph,0,14)-7)*.012f,-.014f,-.012f);
        float width = .18f*Mathf.InverseLerp(20,40,temperature);
        bulb.localScale = new(width,.005f,.003f);
        bulb.localPosition = new((width-.18f)/2,-.058f,-.014f);
        SetLiquidColor(color);
    }

    public void Hide()
    {
        display.gameObject.SetActive(false);
        liquid.SetPropertyBlock(null);
        liquid.sharedMaterial = original;
        Indicator = Color.clear;
        PH = Temperature = 0;
    }

    void OnDestroy()
    {
        if (indicatorMaterial) Destroy(indicatorMaterial);
        if (spectrum != null) foreach (var material in spectrum) Destroy(material);
    }
}
