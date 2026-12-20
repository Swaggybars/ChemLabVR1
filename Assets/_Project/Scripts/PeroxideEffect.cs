using UnityEngine;
using static LabProps;

// A short, time-compressed comparison. The rate coefficients are illustrative, not lab data.
public sealed class PeroxideEffect : ExperimentEffect
{
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.Peroxide;
    public override string ReplayLabel => "Yeniden izle";
    public override string ReplayTitle => "YENİDEN İZLE   /   KATALİZÖR";
    public override string ReplayDescription => "Solda kontrol, sağda MnO₂ var. Gaz çıkışı yavaşlarken toplam oksijen göstergesinin nasıl değiştiğine bak.";
    public const float Duration = 11f;
    const float Contact = .18f, Rate = .24f, Cooling = .042f;
    const int Count = 12;
    readonly Transform[] grains = new Transform[Count];
    readonly Vector3[] sites = new Vector3[Count];
    GuidedBench lab;
    ExperimentStation station;
    LabMeasurements meter;
    LabProps paint;
    Transform pair, control, sample;
    Material oxide, amber;
    OxygenBubbles bubbles;
    Vector3 entry, surface;
    float clock, nextReading, previousAmount;
    bool replay, hasReference;
    public bool Paused { get; private set; }
    public bool Comparing => pair.gameObject.activeSelf;
    public int BubbleCount => bubbles.Visible;
    public float ControlFraction { get; private set; }

    public override void Initialize()
    {
        lab = GetComponent<GuidedBench>();
        station = GetComponent<ExperimentStation>();
        meter = station.Meter;
        paint = GetComponent<LabProps>();
        meter.ConfigureOxygen(station.dock,paint);
        oxide = new Material(paint.Navy) { color = new Color(.09f,.075f,.065f) };
        amber = new Material(paint.White) { color = new Color(1,.69f,.09f) };
        MakeSpatula();
        pair = Group(transform,"Karşılaştırma",station.dock.position);
        control = Group(pair,"Kontrol örneği",Vector3.left*.157f);
        Part(control,paint.Navy,new(0,-.009f,0),new(.135f,.009f,.135f),PrimitiveType.Cylinder);
        // A pale backing under each sample makes the solid visible through the glass.
        foreach (var support in new[]{control,pair})
            Part(support,paint.White,new(0,.0015f,0),new(.106f,.001f,.106f),PrimitiveType.Cylinder);
        Plate(-.157f,"KONTROL  25 °C",paint.Steel);
        Plate(0,"MnO₂",paint.Mint);
        for (int i=0;i<Count;i++)
        {
            float angle = i*2.4f;
            float radius = .029f*Mathf.Sqrt((i+.5f)/Count);
            sites[i] = station.dock.position + new Vector3(Mathf.Cos(angle)*radius,.011f,Mathf.Sin(angle)*radius);
            var grain = grains[i] = Part(pair,oxide,Vector3.zero,new(.008f,.006f,.009f),PrimitiveType.Cube);
            grain.localRotation = Quaternion.Euler(13,i*38,17);
        }
        bubbles = gameObject.AddComponent<OxygenBubbles>();
        bubbles.Initialize(sites);
    }

    void Plate(float x,string title,Material accent)
    {
        var face = Group(pair,title,new(x,.009f,-.091f));
        face.localRotation = Quaternion.Euler(55,-14,0);
        Part(face,paint.Navy,Vector3.zero,new(.145f,.04f,.007f));
        Part(face,accent,new(0,.018f,-.004f),new(.14f,.002f,.001f));
        Label(face,lab.copy,new(0,0,-.005f),title,.142f,.021f);
    }

    void MakeSpatula()
    {
        HideModel(lab.token.transform);
        lab.token.name = "MnO₂ spatülü";
        var root = station.tip.parent;
        Part(root,amber,new(0,0,-.024f),new(.035f,.023f,.122f));
        for (int i=0;i<4;i++)
            Part(root,paint.Navy,new(0,0,-.063f+i*.013f),new(.036f,.024f,.004f));
        Part(root,paint.Steel,new(0,0,.072f),new(.013f,.006f,.082f));
        Part(root,paint.White,new(0,0,.119f),new(.037f,.006f,.045f));
        foreach (int sign in new[]{-1,1})
            Part(root,paint.Steel,new(sign*.017f,.004f,.119f),new(.003f,.009f,.043f));
        sample = Group(root,"Katı MnO₂",new(0,.007f,.12f));
        for (int i=0;i<Count;i++)
        {
            var piece = Part(sample,oxide,new((i%3-1)*.008f,0,(i/3-1.5f)*.008f),new(.007f,.006f,.008f));
            piece.localRotation = Quaternion.Euler(10,i*36,12);
        }
    }

    // Copy just the visible glass and liquid. No duplicate physics, XR grab or experiment logic.
    void MakeReference()
    {
        foreach (var mesh in lab.beaker.GetComponentsInChildren<MeshFilter>())
        {
            var renderer = mesh.GetComponent<MeshRenderer>();
            if (!renderer || !renderer.enabled || !mesh.sharedMesh) continue;
            var clone = Group(control,mesh.name,mesh.transform.position-lab.beaker.transform.position);
            clone.rotation = mesh.transform.rotation;
            clone.localScale = mesh.transform.lossyScale;
            clone.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh.sharedMesh;
            var visual = clone.gameObject.AddComponent<MeshRenderer>();
            visual.sharedMaterials = renderer.sharedMaterials;
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            visual.SetPropertyBlock(block);
        }
    }

    public override void OnFilling() => meter.SetLiquidColor(new Color(.76f,.92f,.98f),.34f);

    public override void Prime()
    {
        OnFilling();
        if (!hasReference) { MakeReference(); hasReference = true; }
        pair.gameObject.SetActive(true);
        surface = station.liquid.position + Vector3.up*station.liquid.lossyScale.y;
        previousAmount = lab.beaker.CurrentAmount;
        meter.ReadOxygen(0,25);
    }

    public override void Play(bool showAlternative, Vector3? start = null)
    {
        replay = showAlternative;
        Paused = false;
        clock = nextReading = 0;
        Playing = true;
        entry = start ?? lab.marker.position+Vector3.up*.035f;
        sample.gameObject.SetActive(false);
        lab.token.gameObject.SetActive(false);
        foreach (var grain in grains)
        {
            grain.position = entry;
            grain.gameObject.SetActive(true);
        }
        bubbles.Begin(surface.y);
        meter.ReadOxygen(0,25);
        if (!replay) Explain();
    }

    // 6% by mass, ~98 kJ per mole, water-like heat capacity. Newton cooling to 25 °C.
    public static (float fraction,float temperature) Model(float time, bool catalysed)
    {
        float k = catalysed ? Rate : .00001f;
        float t = Mathf.Max(0,time);
        float remaining = Mathf.Exp(-k*t);
        const float fullRise = .06f * 98000 / (.034f * 4180);
        float rise = fullRise*k/(k-Cooling)*(Mathf.Exp(-Cooling*t)-remaining);
        return (1-remaining,25+rise);
    }

    public void TogglePause()
    {
        if (!Playing || replay) return;
        Paused = !Paused;
        bubbles.Pause(Paused);
        Explain();
    }

    void Explain()
    {
        lab.actionLabel.text = Paused ? "Sürdür" : "Duraklat";
        string mode = Paused ? "DURAKLATILDI" : "HIZLANDIRILMIŞ MODEL";
        lab.caption.text = $"{mode}     O₂ %{meter.OxygenFraction*100:F1}    /    {meter.Temperature:F1} °C";
        lab.copy.text = clock < 4 ?
            "Solda kontrol, sağda MnO₂ var. Yüzde, oluşabilecek toplam oksijenin ne kadarının açığa çıktığını gösterir." :
            "Sağdaki tanelerin yüzeyinden O₂ çıkıyor. Kabarcıklar seyrekleşse de oluşan toplam gaz miktarı artıyor.";
    }

    void Update()
    {
        if (!Playing || Paused) return;
        clock = Mathf.Min(Duration,clock+Time.deltaTime);
        float t = Mathf.Max(0,clock-Contact);
        for (int i=0; i<Count; i++)
        {
            var hit = new Vector3(sites[i].x,surface.y,sites[i].z);
            float fall = Mathf.Clamp01((clock-i*.006f)/Contact);
            grains[i].position = fall<1 ? Vector3.Lerp(entry,hit,fall*fall) :
                Vector3.Lerp(hit,sites[i],Mathf.Clamp01((t-i*.006f)/.4f));
        }
        var test = Model(t,true);
        var reference = Model(t,false);
        ControlFraction = reference.fraction;
        if (t>0) bubbles.Tick(t,1-test.fraction);
        if (clock < nextReading && clock < Duration) return;
        nextReading = clock+.1f;
        meter.ReadOxygen(test.fraction,test.temperature);
        // Account for oxygen escaping from the open beaker, assuming equal densities.
        float volume = previousAmount*(1-.06f*(16f/34)*test.fraction);
        lab.beaker.SetMixtureVolume(volume);
        station.SetLevel(2*volume/lab.beaker.Capacity);
        if (!replay) Explain();
        if (clock<Duration) return;
        Playing = false;
        bubbles.Clear();
        if (!replay)
        {
            lab.actionLabel.text = "Değerlendirme";
            lab.caption.text = $"GÖZLEM SONU    /    KONTROL {reference.temperature:F1} °C    /    MnO₂ {test.temperature:F1} °C";
            lab.copy.text = "Aynı sürede sağda çok daha fazla oksijen oluştu. Siyah taneler dipte kaldı. Katalizörün toplam oksijen miktarına etkisi ne olabilir?";
        }
    }

    public override void Stop()
    {
        Playing = false;
        Paused = false;
        ControlFraction = 0;
        bubbles.Clear();
        pair.gameObject.SetActive(false);
        foreach (var grain in grains) grain.gameObject.SetActive(false);
        sample.gameObject.SetActive(true);
        meter.Hide();
    }

    void OnDestroy()
    {
        if (oxide) Destroy(oxide);
        if (amber) Destroy(amber);
    }
}
