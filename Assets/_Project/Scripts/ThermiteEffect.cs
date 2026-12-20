using UnityEngine;
using static LabProps;

// A remote educational animation only. All curves are dimensionless and illustrative.
public sealed class ThermiteEffect : ExperimentEffect
{
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.Thermite;
    public override string ReplayLabel => "Yeniden izle";
    public override string ReplayTitle => "UZAKTAN GÖZLEM";
    public override string ReplayDescription => "Işık azaldıktan sonra alttaki sıcaklık çubuğuna dikkat et.";
    public const float Duration = 10f;
    public bool MonitorVisible => monitor.gameObject.activeSelf;
    public float HeatFraction { get; private set; }
    public int SparksVisible { get; private set; }

    const int SparkCount = 42;
    readonly Transform[] sparks = new Transform[SparkCount];
    readonly Transform[] glints = new Transform[9];
    Transform monitor, heatBar, connected, metal;
    Material backdrop, hot, warm, spark;
    GuidedBench lab;
    ExperimentStation station;
    Vector2 captionPos, captionSize, copyPos, copySize;
    float clock;
    int phase;
    bool replay;

    public override void Initialize()
    {
        lab = GetComponent<GuidedBench>();
        station = GetComponent<ExperimentStation>();
        var paint = GetComponent<LabProps>();
        MakeControls(paint);

        // The observation window uses the guide's own world-space canvas coordinates.
        monitor = Group(lab.copy.transform.parent,"Kapalı izleme penceresi",new(-246,12,-10));
        backdrop = new Material(Resources.Load<Shader>("LabKit/ThermalWindow"));
        hot = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        warm = new Material(hot);
        spark = new Material(hot);
        Part(monitor,paint.Steel,new(0,0,1),new(542,250,3));
        Part(monitor,backdrop,new(0,0,-1),new(535,244,1),PrimitiveType.Quad);
        // The luminous metal pool is seen from an angle behind the observation shield.
        Part(monitor,paint.Navy,new(0,-69,-20),new(273,42,60),PrimitiveType.Sphere);
        metal = Part(monitor,hot,new(0,-55,-32),new(220,31,47),PrimitiveType.Sphere);
        for (int i=0;i<glints.Length;i++)
            glints[i] = Part(monitor,warm,Vector3.zero,new(26,5,6),PrimitiveType.Sphere);
        for (int i=0;i<sparks.Length;i++)
            sparks[i] = Part(monitor,spark,Vector3.zero,Vector3.one);
        Part(monitor,paint.Steel,new(0,-104,-6),new(487,8,3));
        heatBar = Part(monitor,hot,Vector3.zero,Vector3.one);
        monitor.gameObject.SetActive(false);
    }

    void MakeControls(LabProps p)
    {
        // Keep the XR grab rig and target ring. Only the appearance of the two devices changes.
        var bay = System.Array.Find(station.cabinet.stock,x=>x.body.gameObject==lab.beaker.gameObject);
        bay.label = "MODÜL";
        foreach (var r in lab.beaker.GetComponentsInChildren<MeshRenderer>(true)) r.enabled = false;
        var module = lab.beaker.transform;
        Part(module,p.Navy,new(0,.062f,0),new(.098f,.056f,.098f),PrimitiveType.Cylinder);
        Part(module,p.Steel,new(0,.012f,0),new(.103f,.007f,.103f),PrimitiveType.Cylinder);
        Part(module,p.Blue,new(0,.113f,0),new(.103f,.008f,.103f),PrimitiveType.Cylinder);
        Part(module,p.Navy,new(0,.121f,0),new(.084f,.002f,.084f),PrimitiveType.Cylinder);
        connected = Part(module,p.Mint,new(0,.124f,0),new(.058f,.002f,.058f),PrimitiveType.Cylinder);
        Label(module,lab.copy,new(0,.069f,-.05f),"VR",.052f,.028f);
        HideModel(lab.token.transform);
        var remote = station.tip.parent;
        Part(remote,p.Blue,new(0,0,.017f),new(.047f,.027f,.16f));
        Part(remote,p.Navy,new(0,.013f,.022f),new(.041f,.004f,.122f));
        for(int i=0;i<3;i++)
            Part(remote,p.Steel,new(0,.016f,-.021f+.014f*i),new(.026f,.003f,.006f));
        Part(remote,p.Mint,new(0,.018f,.056f),new(.023f,.003f,.023f),PrimitiveType.Cylinder);
        Part(remote,p.Steel,new(0,0,.103f),new(.023f,.016f,.019f));
        Part(remote,p.Mint,new(0,0,.119f),new(.017f,.011f,.016f));
    }

    public override void Prime() => connected.gameObject.SetActive(true);

    public override void Play(bool showAlternative,Vector3? start = null)
    {
        replay = showAlternative;
        clock = 0;
        phase = -1;
        Playing = true;
        var caption = lab.caption.rectTransform;
        var copy = lab.copy.rectTransform;
        captionPos = caption.anchoredPosition;
        captionSize = caption.sizeDelta;
        copyPos = copy.anchoredPosition;
        copySize = copy.sizeDelta;
        caption.anchoredPosition = new(280,101);
        caption.sizeDelta = new(457,58);
        copy.anchoredPosition = new(280,-18);
        copy.sizeDelta = new(457,176);
        monitor.gameObject.SetActive(true);
        station.GetComponent<AudioSource>().PlayOneShot(station.clickSound,.25f);
        Render(0);
    }

    void Update()
    {
        if (!Playing) return;
        clock += Time.deltaTime;
        if (clock < Duration)
        {
            Render(clock);
            return;
        }
        HideWindow();
        if (!replay)
        {
            lab.caption.text = "GÖZLEM SONU   /   ISI AKTARIMI";
            lab.copy.text = "Önce kıvılcımlar söndü. Ürünün kızıllığı daha yavaş azaldı. Işık azaldıktan sonra bile çevreye ısı aktarımı sürdü.";
        }
    }

    void Render(float time)
    {
        // Keep intensity changes gradual and confined to the distant window.
        float onset = Mathf.SmoothStep(0,1,time/2);
        float light = onset*Mathf.SmoothStep(1,0,(time-3.4f)/2.3f);
        HeatFraction = onset*Mathf.SmoothStep(1,.06f,(time-3.7f)/6.3f);
        var ember = Color.Lerp(new Color(.18f,.12f,.12f),new Color(.99f,.26f,.05f),HeatFraction);
        hot.color = Color.Lerp(ember,new Color(1,.74f,.18f),light);
        warm.color = Color.Lerp(ember,new Color(1,.9f,.48f),light);
        spark.color = new Color(1,.71f,.23f);
        backdrop.SetFloat("_Heat",.75f*light+.25f*HeatFraction);
        heatBar.localScale = new(487*HeatFraction,9,3);
        heatBar.localPosition = new(243.5f*(HeatFraction-1),-104,-9);
        metal.localScale = new(182+33*onset,25+9*light,47);
        for (int i=0;i<glints.Length;i++)
        {
            float x = (i-4)*18+5*Mathf.Sin(time*3+i);
            float wave = light*Mathf.Sin(time*5+i*1.8f);
            glints[i].localPosition = new(x,-53+5*wave,-59);
            glints[i].localScale = new(20+5*wave,5+2*wave,3);
        }
        SparksVisible = 0;
        for (int i=0;i<sparks.Length;i++)
        {
            var s = sparks[i];
            float phaseOffset = Mathf.Repeat(i*.618034f,1);
            float u = Mathf.Repeat(time*(.79f+.039f*(i%9))+phaseOffset,1);
            bool visible = phaseOffset<light && u<.98f;
            if (visible!=s.gameObject.activeSelf) s.gameObject.SetActive(visible);
            if (!visible) continue;
            SparksVisible++;
            float reach = (i%2==0 ? -1 : 1)*(43+155*phaseOffset);
            float peak = 37+116*Mathf.Repeat(i*.75488f,1);
            float arch = 4*u*(1-u);
            s.localPosition = new(reach*u+24*Mathf.Sin(i),-51+peak*arch,-29+19*Mathf.Cos(i));
            s.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(4*peak*(1-2*u),reach)*Mathf.Rad2Deg);
            s.localScale = new((3+10*arch)*light,1.4f+arch,1.5f);
        }
        int stage = time<2 ? 0 : time<5 ? 1 : 2;
        if (stage==phase) return;
        phase = stage;
        lab.caption.text = stage switch { 0=>"UZAKTAN İZLE", 1=>"ISI VE IŞIK", _=>"SOĞUMA" };
        lab.copy.text = stage switch {
            0 => "Alt çubuk ürünün bağıl sıcaklığını gösterir. Işık azaltıldı.",
            1 => "Çevreye ısı veriliyor. Açığa çıkan enerji ürünü kızdırıyor.",
            _ => "Kıvılcımlar bittiğinde bile ürün sıcaktır. Çubuktaki düşüşü izle."
        };
    }

    void HideWindow()
    {
        if (monitor.gameObject.activeSelf)
        {
            monitor.gameObject.SetActive(false);
            lab.caption.rectTransform.anchoredPosition = captionPos;
            lab.caption.rectTransform.sizeDelta = captionSize;
            lab.copy.rectTransform.anchoredPosition = copyPos;
            lab.copy.rectTransform.sizeDelta = copySize;
        }
        Playing = false;
        HeatFraction = 0;
        SparksVisible = 0;
    }

    public override void Stop()
    {
        HideWindow();
        connected.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (backdrop) Destroy(backdrop);
        if (hot) Destroy(hot);
        if (warm) Destroy(warm);
        if (spark) Destroy(spark);
    }
}
