using TMPro;
using UnityEngine;
using static LabProps;

// Qualitative, enclosed VR display. The only handheld object is the remote control.
public sealed class CopperEffect : ExperimentEffect
{
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.Copper;
    public override string ReplayLabel => "Yeniden izle";
    public override string ReplayTitle => "YENİDEN İZLE    /    RENKLER";
    public override string ReplayDescription => "Bakır tel incelirken sıvı ve gazın farklı renklerini karşılaştır.";
    public const float Duration = 10f;
    public bool HoodClosed => hood && hood.gameObject.activeSelf;
    public float GasIntensity { get; private set; }
    public float MetalFraction { get; private set; }

    const float Lid = .225f;
    const int Rings = 78, Sides = 7, Clouds = 80, Bubbles = 34;
    readonly ParticleSystem.Particle[] puffs = new ParticleSystem.Particle[Clouds+Bubbles];
    readonly Vector3[] vertices = new Vector3[(Rings+1)*Sides];
    readonly Vector3[] normals = new Vector3[(Rings+1)*Sides];
    static readonly Color Clear = new(.91f,.97f,1);
    static readonly Color Blue = new(.025f,.78f,.98f);
    GuidedBench lab;
    ExperimentStation station;
    LabProps paint;
    Transform hood, wire, metalBar, ionBar;
    TMP_Text status;
    ParticleSystem gas;
    Mesh coil;
    AudioSource hum;
    Material copper, glass, plume, amber;
    float elapsed;
    bool replay;
    int phase;

    public override void Initialize()
    {
        lab = GetComponent<GuidedBench>();
        station = GetComponent<ExperimentStation>();
        paint = GetComponent<LabProps>();
        copper = new Material(paint.Steel) { color = new Color(1,.45f,.17f) };
        copper.SetFloat("_Metallic",.36f);
        copper.SetFloat("_Smoothness",.61f);
        copper.EnableKeyword("_EMISSION");
        copper.SetColor("_EmissionColor",new Color(.42f,.076f,.008f));
        amber = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1,.66f,.14f) };
        glass = new Material(station.liquid.GetComponent<Renderer>().sharedMaterial) { color = new Color(.61f,.88f,1,.052f) };
        hood = Group(transform,"Yalıtılmış sanal çeker ocak",station.dock.position);
        MakeRemote();
        MakeHood();
        MakeReadout();
        MakeCoil();
        MakeGas();
    }

    void MakeRemote()
    {
        HideModel(lab.token.transform);
        lab.token.name = "Cu • Gösterim kumandası";
        var t = station.tip.parent;
        Part(t,paint.Navy,new(0,0,-.001f),new(.055f,.028f,.146f));
        Part(t,paint.Steel,new(0,.014f,0),new(.05f,.004f,.139f));
        Part(t,copper,new(0,.018f,.023f),new(.037f,.005f,.037f),PrimitiveType.Cylinder);
        for (int i=0; i<3; i++)
            Part(t,paint.Navy,new(0,.017f,-.022f-i*.012f),new(.033f,.003f,.005f));
        Part(t,paint.Navy,new(0,0,.092f),new(.018f,.018f,.044f));
        Part(t,amber,new(0,0,.119f),new(.021f,.023f,.015f));
    }

    void MakeHood()
    {
        // The viewing lid and the rear exhaust remain in place throughout the animation.
        Part(hood,paint.White,new(0,.0015f,0),new(.105f,.001f,.105f),PrimitiveType.Cylinder);
        Part(hood,paint.Navy,new(0,.11f,.099f),new(.227f,Lid,.013f));
        Part(hood,paint.Steel,new(0,.108f,.091f),new(.207f,.191f,.004f));
        for (int i=0;i<5;i++)
            Part(hood,paint.Navy,new(0,.143f+i*.012f,.086f),new(.143f,.006f,.007f));
        foreach (int side in new[]{-1,1})
        {
            Part(hood,paint.Navy,new(side*.11f,Lid/2,-.091f),new(.009f,Lid,.01f));
            Part(hood,paint.Steel,new(side*.11f,Lid,0),new(.012f,.012f,.198f));
            Part(hood,glass,new(side*.108f,Lid/2,0),new(.002f,Lid,.181f));
        }
        Part(hood,glass,new(0,Lid/2,-.091f),new(.209f,Lid,.002f));
        Part(hood,glass,new(0,Lid,0),new(.206f,.002f,.185f));
        Part(hood,paint.Navy,new(0,Lid,.096f),new(.226f,.012f,.018f));
        Part(hood,paint.Steel,new(0,Lid,-.091f),new(.227f,.007f,.009f));
        Part(hood,amber,new(0,Lid+.004f,-.091f),new(.108f,.002f,.004f));
        var panel = Group(hood,"Koruma",new(0,.019f,-.102f));
        panel.localRotation = Quaternion.Euler(54,-8,0);
        Part(panel,paint.Navy,Vector3.zero,new(.222f,.04f,.008f));
        status = Label(panel,lab.copy,new(0,0,-.005f),"SİPER KAPALI",.215f,.027f);
    }

    void MakeReadout()
    {
        var panel = Group(hood,"Sanal gözlem",new(-.281f,.105f,-.055f));
        panel.localRotation = Quaternion.Euler(44,-44,0);
        Part(panel,paint.Navy,Vector3.zero,new(.192f,.141f,.019f));
        Label(panel,lab.copy,new(0,.049f,-.011f),"Cu  •  REDOKS",.18f,.026f).color = new(.37f,1,.85f);
        Transform Scale(string text,float y,Material mat)
        {
            Label(panel,lab.copy,new(0,y,-.011f),text,.17f,.024f);
            var axis = Group(panel,text,new(-.08f,y-.018f,-.012f));
            Part(axis,paint.Steel,new(.08f,0,0),new(.16f,.008f,.002f));
            var fill = Group(axis,"Göreli miktar",Vector3.zero);
            Part(fill,mat,new(.08f,0,-.002f),new(.16f,.009f,.002f));
            return fill;
        }
        metalBar = Scale("Cu  /  Metal",.014f,copper);
        ionBar = Scale("Cu(II)  /  İyon",-.033f,paint.Mint);
    }

    void MakeCoil()
    {
        wire = Group(hood,"Bakır tel",new(0,.014f,0));
        coil = new Mesh { name="Bakır sarmal" };
        coil.MarkDynamic();
        var triangles = new int[Rings*Sides*6];
        int k = 0;
        for (int i=0;i<Rings;i++)
        for (int j=0;j<Sides;j++)
        {
            int a = i*Sides+j, b = i*Sides+(j+1)%Sides;
            triangles[k++] = a; triangles[k++] = b; triangles[k++] = a+Sides;
            triangles[k++] = b; triangles[k++] = b+Sides; triangles[k++] = a+Sides;
        }
        Shape(1);
        coil.triangles = triangles;
        wire.gameObject.AddComponent<MeshFilter>().sharedMesh = coil;
        wire.gameObject.AddComponent<MeshRenderer>().sharedMaterial = copper;
    }

    void Shape(float remaining)
    {
        MetalFraction = remaining;
        metalBar.localScale = new(remaining,1,1);
        ionBar.localScale = new(1-remaining,1,1);
        wire.gameObject.SetActive(remaining>0);
        if (remaining<=0) return;
        float radius = .004f*Mathf.Sqrt(remaining);
        for (int i=0;i<=Rings;i++)
        {
            float f = i/(float)Rings, angle = 6*Mathf.PI*f;
            Vector3 radial = new(Mathf.Cos(angle),0,Mathf.Sin(angle));
            Vector3 center = radial*.025f + Vector3.up*(.044f*f);
            for (int j=0;j<Sides;j++)
            {
                float t = 2*Mathf.PI*j/Sides;
                var normal = radial*Mathf.Cos(t)+Vector3.up*Mathf.Sin(t);
                int index = i*Sides+j;
                normals[index] = normal;
                vertices[index] = center + normal*radius;
            }
        }
        coil.vertices = vertices;
        coil.normals = normals;
        coil.RecalculateBounds();
    }

    void MakeGas()
    {
        var origin = Group(hood,"Gaz ve kabarcıklar",Vector3.zero);
        gas = origin.gameObject.AddComponent<ParticleSystem>();
        gas.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = gas.main;
        main.playOnAwake = false;
        main.maxParticles = puffs.Length;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        var emission = gas.emission;
        emission.enabled = false;
        var renderer = gas.GetComponent<ParticleSystemRenderer>();
        plume = new Material(Resources.Load<Shader>("LabKit/CopperPlume"));
        renderer.sharedMaterial = plume;
        renderer.sortMode = ParticleSystemSortMode.Distance;
        hum = origin.gameObject.AddComponent<AudioSource>();
        hum.playOnAwake = false;
        hum.loop = true;
        hum.spatialBlend = .8f;
        hum.minDistance = .48f;
        var noise = new System.Random(517);
        var data = new float[22050];
        float filter = 0;
        for (int i=0;i<data.Length;i++)
        {
            filter = Mathf.Lerp(filter,(float)noise.NextDouble()-.5f,.23f);
            data[i] = filter*.43f+.029f*Mathf.Sin(2*Mathf.PI*120*i/data.Length);
        }
        hum.clip = AudioClip.Create("Sanal havalandırma",data.Length,1,22050,false);
        hum.clip.SetData(data,0);
    }

    void AnimateCloud(float t)
    {
        // Brown density moves to the back extraction grille. The plume never leaves the shield.
        GasIntensity = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.6f,3.5f,t))*
            (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(5.8f,9.85f,t)));
        int count = 0;
        for (int i=0;i<Clouds+Bubbles;i++)
        {
            bool bubble = i>=Clouds;
            float f = Mathf.Repeat(i*.618f+t*(bubble ? 2.4f+i%5*.15f : .52f+i%5*.031f),1);
            float angle = i*2.4f + t*.74f + f*3;
            float r = bubble ? .025f : .011f+.018f*f;
            float h = bubble ? Mathf.Lerp(.02f,.074f,f) : Mathf.Lerp(.094f,.177f,f);
            float z = r*Mathf.Sin(angle)+(bubble ? 0 : f*f*.045f);
            float alpha = Mathf.Sin(f*Mathf.PI)*GasIntensity;
            if (bubble && MetalFraction<.01f) continue;
            puffs[count++] = new ParticleSystem.Particle {
                position = new(r*Mathf.Cos(angle),h,z),
                startSize = bubble ? .003f+.003f*f : .045f+.033f*f,
                startColor = bubble ? new Color(1,1,1,alpha) : new Color(.77f,.295f,.079f,.27f*alpha),
                startLifetime = 1, remainingLifetime = 1
            };
        }
        gas.SetParticles(puffs,count);
        hum.volume = .09f+.37f*GasIntensity;
    }

    public override void OnFilling()
    {
        hood.gameObject.SetActive(true);
    }

    public override void Prime()
    {
        hood.gameObject.SetActive(true);
        station.SetLevel(2*InitialFraction);
        lab.marker.position = station.dock.position + Vector3.up*(Lid+.015f);
        station.Meter.SetLiquidColor(Clear,.29f);
        status.text = "SİPER KAPALI";
        status.color = new(.42f,1,.88f);
        Shape(1);
    }

    public override void Play(bool showAlternative, Vector3? start=null)
    {
        Prime();
        elapsed = 0;
        phase = -1;
        replay = showAlternative;
        Playing = true;
        gas.Play();
        hum.Play();
    }

    void Update()
    {
        if (!Playing) return;
        elapsed = Mathf.Min(elapsed+Time.deltaTime,Duration);
        float progress = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.2f,8.45f,elapsed));
        Shape(1-progress);
        var color = Color.Lerp(Clear,Blue,Mathf.Sqrt(progress));
        station.Meter.SetLiquidColor(color,Mathf.Lerp(.29f,.85f,progress));
        AnimateCloud(elapsed);
        int stage = elapsed<1 ? 0 : elapsed<5.5f ? 1 : elapsed<Duration ? 2 : 3;
        if (stage!=phase)
        {
            phase = stage;
            status.text = stage==0 ? "SİPER KAPALI" : stage==3 ? "GÖZLEM SONU" : "NO₂  •  ZEHİRLİ";
            status.color = stage==1 || stage==2 ? new Color(1,.66f,.21f) : new Color(.42f,1,.88f);
            if (!replay)
            {
                lab.caption.text = stage==0 ? "KAPALI GÖSTERİM" : stage==1 ? "GAZ ÇIKIŞI   /   NO₂" : "REDOKS   /   Cu ve Cu(II)";
                lab.copy.text = stage switch {
                    0 => "Sarmal bakır teli ve sıvının başlangıç rengini izle.",
                    1 => "Kızıl kahverengi gaz azot dioksittir. Zehirlidir. Gaz, sanal çeker ocaktaki emiş ızgarasına yöneliyor.",
                    2 => "Bakır tel inceliyor. Çözeltiye geçen bakır(II) iyonlarının miktarı arttıkça renk belirginleşiyor.",
                    _ => "Bakır elektron verdi, nitrattaki azot elektron aldı. Gazın görünmemesi ortamın güvenli olduğunu göstermez."
                };
            }
        }
        if (elapsed<Duration) return;
        Playing = false;
        EndEmission();
    }

    void EndEmission()
    {
        GasIntensity = 0;
        gas.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        hum.Stop();
    }

    public override void Stop()
    {
        Playing = false;
        EndEmission();
        hood.gameObject.SetActive(false);
        station.Meter.Hide();
        MetalFraction = 1;
    }

    void OnDestroy()
    {
        if (hum && hum.clip) Destroy(hum.clip);
        if (plume) Destroy(plume);
        if (copper) Destroy(copper);
        if (amber) Destroy(amber);
        if (glass) Destroy(glass);
        if (coil) Destroy(coil);
    }
}
