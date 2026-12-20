using UnityEngine;
using static LabProps;

// Atmospheric-pressure time lapse. The white fog is condensed water, not visible CO2.
public sealed class DryIceEffect : ExperimentEffect
{
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.DryIce;
    public override string ReplayLabel => "Yeniden izle";
    public override string ReplayTitle => "SÜBLİMLEŞME   /   YENİDEN İZLE";
    public override string ReplayDescription => "Kabarcıklar sudan çıkıyor. Soğuk sis ise beherin kenarlarını aşıp tezgâha doğru akıyor.";

    public const float Duration = 10f;
    const float Contact = .19f, SolidTime = 7.5f, FogLife = 2.15f;
    const int Capacity = 144;
    public float SolidFraction { get; private set; }
    public int MistCount { get; private set; }

    readonly ParticleSystem.Particle[] drops = new ParticleSystem.Particle[Capacity];
    readonly Vector3[] source = new Vector3[1];
    GuidedBench lab;
    ExperimentStation station;
    Transform held, solid;
    OxygenBubbles gas;
    ParticleSystem mist;
    Material fogMaterial;
    Texture2D cloudTexture;
    Vector3 entry, surface;
    float clock, nextRead, cooling;
    bool replay, bubbling;

    public override void Initialize()
    {
        lab = GetComponent<GuidedBench>();
        station = GetComponent<ExperimentStation>();
        var p = GetComponent<LabProps>();
        station.Meter.ConfigureGauge("KURU BUZ  •  MODEL", 15,30);
        held = Group(station.tip.parent,"Kuru buz",station.tip.localPosition);
        Part(held,p.White,Vector3.zero,new(.021f,.016f,.018f)).localRotation = Quaternion.Euler(7,14,6);
        Part(held,p.White,new(.003f,.003f,-.002f),new(.015f,.015f,.017f)).localRotation = Quaternion.Euler(13,-14,20);
        Part(held,p.Steel,new(-.005f,-.002f,.002f),new(.013f,.013f,.016f)).localRotation = Quaternion.Euler(31,20,-16);
        solid = Instantiate(held,transform,false);
        gas = gameObject.AddComponent<OxygenBubbles>();
        source[0] = station.dock.position;
        gas.Initialize(source);
        BuildMist();
    }

    // Bake a feathered noise sprite once. Each stereo billboard samples one texture.
    void BuildMist()
    {
        const int side = 96;
        cloudTexture = new Texture2D(side,side,TextureFormat.RGBA32,true) { wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color32[side*side];
        for (int i=0;i<pixels.Length;i++)
        {
            float x = (i%side+.5f)/side, y = (i/side+.5f)/side;
            float radius = new Vector2(x-.5f,y-.5f).magnitude*2;
            float density = .67f*Mathf.PerlinNoise(4*x,4*y)+.33f*Mathf.PerlinNoise(13*x,13*y);
            pixels[i] = new Color(1,1,1,Mathf.SmoothStep(1,0,radius)*Mathf.Clamp01(1.8f*density-.25f));
        }
        cloudTexture.SetPixels32(pixels);
        cloudTexture.Apply(true,true);
        fogMaterial = new Material(Resources.Load<Shader>("LabKit/DryIceMist")) { mainTexture = cloudTexture };
        var root = Group(transform,"Yoğunlaşmış su damlacıkları",station.dock.position);
        mist = root.gameObject.AddComponent<ParticleSystem>();
        mist.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = mist.main;
        main.playOnAwake = false;
        main.maxParticles = Capacity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = mist.emission;
        emission.enabled = false;
        var renderer = mist.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = fogMaterial;
        renderer.sortMode = ParticleSystemSortMode.Distance;
    }

    public override void OnFilling() => station.Meter.SetLiquidColor(new Color(.64f,.87f,1),.37f);

    public override void Prime()
    {
        surface = station.liquid.position+Vector3.up*station.liquid.lossyScale.y;
        // Approximate the heat absorbed by 0.20 mol CO2 at 25.2 kJ/mol.
        // Treat water as the sole heat source, density 1 g/mL and cp 4.18 J/(g K).
        cooling = .20f*25200/(4.18f*Mathf.Max(1,lab.beaker.CurrentAmount));
        SolidFraction = 1;
        ReadMeter();
    }

    void ReadMeter()
    {
        float temperature = 25-cooling*(1-SolidFraction);
        station.Meter.ReadGauge($"Katı  %{SolidFraction*100:F0}",SolidFraction,temperature);
    }

    public override void Play(bool showAlternative,Vector3? start = null)
    {
        replay = showAlternative;
        clock = nextRead = 0;
        entry = start ?? lab.marker.position;
        held.gameObject.SetActive(false);
        solid.position = entry;
        solid.localScale = Vector3.one;
        solid.gameObject.SetActive(true);
        Prime();
        mist.Play();
        gas.Begin(surface.y);
        bubbling = Playing = true;
    }

    void Update()
    {
        if (!Playing) return;
        clock = Mathf.Min(Duration,clock+Time.deltaTime);
        float t = clock-Contact;
        // A shrinking irregular solid loses mass in proportion to its remaining surface.
        float length = 1-Mathf.Clamp01(t/SolidTime);
        SolidFraction = length*length*length;
        var center = station.dock.position;
        float wobble = .006f*length;
        var rest = center + new Vector3(wobble*Mathf.Sin(5*t),.009f+.011f*length,wobble*Mathf.Cos(3*t));
        float fall = Mathf.Clamp01(clock/Contact);
        solid.position = t<0 ? Vector3.Lerp(entry,surface,fall*fall) :
            Vector3.Lerp(surface,rest,Mathf.SmoothStep(0,1,t/.44f));
        solid.localRotation = Quaternion.Euler(18+12*length*Mathf.Sin(6*t),95*clock,9);
        solid.localScale = Vector3.one*length;
        source[0] = solid.position;
        if (t>0 && t<SolidTime) gas.Tick(t,.69f*length*length);
        else if (t>=SolidTime && bubbling)
        {
            bubbling = false;
            solid.gameObject.SetActive(false);
            gas.Clear();
        }
        if (t>0) Drift(t,center);
        if (clock < nextRead && clock<Duration) return;
        nextRead = clock+.1f;
        ReadMeter();
        if (!replay)
        {
            lab.caption.text = $"HIZLANDIRILMIŞ MODEL    /    SU  {station.Meter.Temperature:F1} °C";
            if (t>2.5f) lab.copy.text = "Katı CO₂ küçülüyor. Sudaki kabarcıklar gazı taşırken, soğuyan su buharı beyaz bir sis oluşturuyor.";
            if (t>=SolidTime) lab.copy.text = "Katı CO₂ tükendi. Sis dağılıyor. Suyun sıcaklığı başlangıçta 25 °C idi. Isı hangi yönde aktı?";
        }
        if (clock>=Duration)
        {
            ClearVisuals();
            Playing = false;
        }
    }

    // Staggered parcels rise through the mouth, roll over the rim and spread near the bench.
    void Drift(float t,Vector3 center)
    {
        MistCount = 0;
        float rim = center.y+.131f;
        float floor = center.y-.013f;
        int latest = Mathf.FloorToInt(t*Capacity/FogLife);
        for(int i=latest;i>=0 && i>latest-Capacity;i--)
        {
            float birth = i*FogLife/Capacity;
            if (birth>=SolidTime) continue;
            float age = (t-birth)/FogLife;
            float power = 1-birth/SolidTime;
            float a = i*2.39996f+.32f*Mathf.Sin(i+age*7);
            float rise = Mathf.SmoothStep(0,1,age/.23f);
            float spill = Mathf.SmoothStep(0,1,(age-.20f)/.48f);
            float radius = .017f+.037f*rise+.046f*spill+.105f*age*age;
            float h = Mathf.Lerp(surface.y,rim+.018f*power,rise);
            h = Mathf.Lerp(h,floor,spill)+.011f*Mathf.Sin(i*3.7f+age*15);
            float alpha = .82f*power*Mathf.SmoothStep(0,1,age*9)*Mathf.SmoothStep(1,0,age);
            // Thin the near-side wisps so the surface and bubbles remain visible from the bench.
            alpha *= Mathf.Lerp(.27f,.88f,Mathf.InverseLerp(-1,.35f,Mathf.Sin(a)));
            drops[MistCount++] = new ParticleSystem.Particle {
                position = new Vector3(center.x+radius*Mathf.Cos(a),h,center.z+radius*Mathf.Sin(a)),
                startLifetime = 1, remainingLifetime = 1,
                startSize = (.061f+.076f*age)*(.96f+.16f*Mathf.Cos(i*2.17f)),
                rotation = 51*i+100*age, startColor = new Color(.89f,.955f,1,alpha)
            };
        }
        mist.SetParticles(drops,MistCount);
    }

    void ClearVisuals()
    {
        gas.Clear();
        mist.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        solid.gameObject.SetActive(false);
        MistCount = 0;
    }

    public override void Stop()
    {
        Playing = false;
        ClearVisuals();
        SolidFraction = 0;
        held.gameObject.SetActive(true);
        station.Meter.Hide();
    }

    void OnDestroy()
    {
        if (cloudTexture) Destroy(cloudTexture);
        if (fogMaterial) Destroy(fogMaterial);
    }
}
