using TMPro;
using UnityEngine;
using static LabProps;

// Closed, accelerated visualisation. The remote starts the show, never a manual pour.
public sealed class SugarEffect : ExperimentEffect
{
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.Sugar;
    public override string ReplayLabel => "Yeniden izle";
    public override string ReplayTitle => "KARBONLAŞMA   /   YENİDEN İZLE";
    public override string ReplayDescription => "Renk değişimi ile kabarmanın başlangıcını karşılaştır. Yüzeydeki gözenekleri incele.";
    public const float Duration = 10f;
    public float Expansion { get; private set; }
    public float Charring { get; private set; }
    public bool Enclosed => cabinet && cabinet.gameObject.activeSelf;

    const int Sides = 44, Rows = 46, Cap = 8;
    const int Vertices = (Rows+Cap+1)*(Sides+1);
    readonly Vector3[] verts = new Vector3[Vertices];
    readonly Vector3[] profile = new Vector3[Vertices];
    readonly float[] coarse = new float[Vertices];
    readonly float[] pore = new float[Vertices];
    readonly float[] height = new float[Vertices];
    ExperimentStation station;
    GuidedBench lab;
    Transform cabinet, column;
    Material solid, glass, amber;
    Mesh mesh;
    Texture2D texture;
    TMP_Text state;
    ParticleSystem vapour;
    AudioSource audioSource;
    float elapsed, nextCloud, nextMesh;
    int step;
    bool replay;

    public override void Initialize()
    {
        station = GetComponent<ExperimentStation>();
        lab = GetComponent<GuidedBench>();
        var p = GetComponent<LabProps>();
        glass = new Material(station.liquid.GetComponent<Renderer>().sharedMaterial);
        glass.SetColor("_BaseColor", new Color(.65f,.9f,1,.055f));
        station.liquid.GetComponent<Renderer>().enabled = false;
        solid = new Material(p.White);
        solid.SetFloat("_Smoothness",.04f);
        amber = new Material(p.White) { color = new Color(1,.44f,.05f) };
        MakeRemote(p);
        MakeCabinet(p);
        MakeColumn();
        var sodium = GetComponentInChildren<SodiumReaction>(true);
        vapour = Instantiate(sodium.vapour,cabinet,false);
        vapour.name = "Yoğuşma";
        vapour.transform.localPosition = Vector3.zero;
        vapour.transform.localScale = Vector3.one;
        vapour.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = vapour.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.playOnAwake = false;
        var emission = vapour.emission;
        emission.enabled = false;
        audioSource = cabinet.gameObject.AddComponent<AudioSource>();
        audioSource.clip = sodium.normal;
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.pitch = .72f;
        audioSource.spatialBlend = .8f;
        audioSource.minDistance = .5f;
    }

    void MakeRemote(LabProps p)
    {
        HideModel(lab.token.transform);
        lab.token.name = "Gösterim kumandası";
        var root = station.tip.parent;
        Part(root,p.Navy,new(0,0,.012f),new(.046f,.028f,.153f));
        Part(root,amber,new(0,.012f,.012f),new(.047f,.012f,.146f));
        Part(root,p.Steel,new(0,0,.102f),new(.017f,.017f,.03f));
        Part(root,p.Mint,new(0,0,.123f),Vector3.one*.019f,PrimitiveType.Sphere);
        Part(root,p.Navy,new(0,.02f,.034f),new(.03f,.004f,.03f),PrimitiveType.Cylinder);
        Part(root,p.Mint,new(0,.024f,.034f),new(.022f,.002f,.022f),PrimitiveType.Cylinder);
        for (int i=0;i<3;i++) Part(root,p.Navy,new(0,.018f,-.037f+.011f*i),new(.032f,.003f,.004f));
    }

    void MakeCabinet(LabProps p)
    {
        cabinet = Group(transform,"Kapalı gösterim kabini",Vector3.zero);
        cabinet.position = station.dock.position;
        Part(cabinet,glass,new(0,.186f,0),new(.212f,.372f,.192f));
        foreach (int x in new[]{-1,1})
        foreach (int z in new[]{-1,1})
            Part(cabinet,p.Steel,new(x*.106f,.185f,z*.096f),new(.005f,.37f,.005f));
        foreach (int side in new[]{-1,1})
        {
            Part(cabinet,p.Navy,new(0,.37f,side*.096f),new(.22f,.006f,.007f));
            Part(cabinet,p.Mint,new(side*.106f,.37f,0),new(.005f,.005f,.19f));
        }
        var sign = Group(cabinet,"Gözlem",new(-.263f,.106f,-.065f));
        sign.localRotation = Quaternion.Euler(43,-41,0);
        Part(sign,p.Navy,Vector3.zero,new(.181f,.094f,.012f));
        Label(sign,lab.copy,new(0,.026f,-.007f),"KAPALI KABİN",.17f,.023f).color = new(.46f,1,.9f);
        state = Label(sign,lab.copy,new(0,-.007f,-.007f),"",.17f,.024f);
        Part(sign,amber,new(0,-.032f,-.007f),new(.145f,.004f,.002f));
    }

    // Irregular cylindrical skin with a separately curved crown. The pore map is seeded
    // so replay uses exactly the same material and surface.
    void MakeColumn()
    {
        column = Group(cabinet,"Sakkaroz ve karbonlu kalıntı",Vector3.up*.007f);
        mesh = new Mesh { name="Gözenekli sütun" };
        mesh.MarkDynamic();
        column.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        column.gameObject.AddComponent<MeshRenderer>().sharedMaterial = solid;
        var uv = new Vector2[Vertices];
        var triangles = new int[(Rows+Cap)*Sides*6];
        var rng = new System.Random(606);
        int n=0;
        for(int row=0;row<=Rows+Cap;row++)
        for(int side=0;side<=Sides;side++)
        {
            int v = row*(Sides+1)+side;
            float angle = side*2*Mathf.PI/Sides;
            float cap = Mathf.Max(0,row-Rows)/(float)Cap;
            float r = 1-cap;
            float y = height[v] = Mathf.Min(row,Rows)/(float)Rows;
            profile[v] = new Vector3(Mathf.Cos(angle)*r,cap,Mathf.Sin(angle)*r);
            coarse[v] = .003f*Mathf.Sin(angle*3+y*13)+.0024f*Mathf.Cos(angle*7-y*24);
            pore[v] = side==Sides ? pore[v-Sides] : (float)rng.NextDouble()-.5f;
            uv[v] = new Vector2((float)side/Sides,row/(float)Rows);
            if(row==0 || side==Sides) continue;
            int a = v-Sides-1;
            triangles[n++]=a; triangles[n++]=v; triangles[n++]=v+1;
            triangles[n++]=a; triangles[n++]=v+1; triangles[n++]=a+1;
        }
        mesh.vertices = verts;
        mesh.uv = uv;
        mesh.triangles = triangles;
        texture = new Texture2D(128,128,TextureFormat.RGB24,true);
        var pixels = new Color[128*128];
        for (int i=0;i<pixels.Length;i++) pixels[i] = Color.white*(.77f+.23f*(float)rng.NextDouble());
        for (int i=0;i<490;i++)
        {
            int x=rng.Next(128), y=rng.Next(128), r=rng.Next(1,4);
            for (int u=-r;u<=r;u++)
            for (int v=-r;v<=r;v++)
                if (u*u+v*v<=r*r) pixels[((x+u)&127)+128*((y+v)&127)] *= .23f;
        }
        texture.SetPixels(pixels);
        texture.Apply(true,true);
        solid.SetTexture("_BaseMap",texture);
        solid.SetTextureScale("_BaseMap",new Vector2(2,2));
    }

    void Shape(float fill)
    {
        float h = .06f*fill + .214f*Expansion;
        for(int i=0;i<Vertices;i++)
        {
            float y = height[i], cap = profile[i].y;
            float radius = .041f + pore[i]*(.002f+.008f*Charring) + coarse[i]*Expansion;
            if (y*h < .124f) radius = Mathf.Min(radius,.042f);
            float crown = cap*(.003f+.017f*Expansion);
            float bend = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.26f,y*h));
            verts[i] = new Vector3(profile[i].x*radius-.029f*bend,
                y*h+crown+pore[i]*y*(1-cap)*(.002f+.007f*Expansion),profile[i].z*radius+.009f*bend);
        }
        mesh.vertices = verts;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }

    public override void OnFilling()
    {
        if (!Enclosed)
        {
            cabinet.gameObject.SetActive(true);
            state.text = "BEYAZ ŞEKER";
            Paint(0);
        }
        Shape(Mathf.Clamp01(lab.beaker.CurrentAmount/(lab.beaker.Capacity*station.InitialFraction)));
    }

    public override void Prime()
    {
        cabinet.gameObject.SetActive(true);
        state.text = "BEYAZ ŞEKER";
        Paint(0);
        Shape(1);
    }

    void Paint(float t)
    {
        var brown = new Color(.51f,.21f,.052f);
        solid.color = t<.5f ? Color.Lerp(new Color(1,.96f,.89f),brown,t*2) :
            Color.Lerp(brown,new Color(.168f,.147f,.133f),2*t-1);
        var map = t>.42f ? texture : Texture2D.whiteTexture;
        if (solid.GetTexture("_BaseMap")!=map) solid.SetTexture("_BaseMap",map);
    }

    public override void Play(bool showAlternative, Vector3? start = null)
    {
        Stop();
        Prime();
        replay = showAlternative;
        Playing = true;
        elapsed = nextCloud = nextMesh = 0;
        step = -1;
        audioSource.volume = 0;
        audioSource.Play();
        vapour.Play();
    }

    void Update()
    {
        if (!Playing) return;
        elapsed = Mathf.Min(Duration,elapsed+Time.deltaTime);
        Charring = Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,4.4f,elapsed));
        Expansion = Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.8f,8.6f,elapsed));
        if (elapsed>=nextMesh || elapsed>=Duration)
        {
            nextMesh = elapsed+.032f;
            Paint(Charring);
            Shape(1);
        }
        float heat = Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.6f,4,elapsed)) *
                     Mathf.SmoothStep(1,0,Mathf.InverseLerp(6.8f,9.3f,elapsed));
        audioSource.volume = .22f*heat;
        if (elapsed>=nextCloud && heat>.03f)
        {
            nextCloud = elapsed+.065f;
            float angle = elapsed*12;
            var pos = new Vector3(.024f*Mathf.Cos(angle)-.029f*Expansion,.073f+.23f*Expansion,.025f*Mathf.Sin(angle));
            vapour.Emit(new ParticleSystem.EmitParams {
                position=cabinet.TransformPoint(pos), velocity=new(.016f*Mathf.Sin(angle),.079f,.008f),
                startLifetime=.48f, startSize=.048f, startColor=new Color(.95f,.96f,1,.21f*heat)
            },1);
        }
        int stage = elapsed<2 ? 0 : elapsed<4.4f ? 1 : elapsed<8.6f ? 2 : 3;
        if (stage!=step)
        {
            step = stage;
            state.text = stage switch { 0=>"SAKKAROZ",1=>"KOYULAŞMA",2=>"KABARMA",_=>"GÖZENEKLER" };
            if (!replay)
            {
                lab.caption.text = "HIZLANDIRILMIŞ MODEL    /    "+state.text;
                lab.copy.text = stage switch {
                    0=>"Başlangıçta beyaz olan şekerin rengini ve kapladığı hacmi izle.",
                    1=>"Sakkarozdan su ayrılırken renk kahverengiye, ardından siyaha dönüyor. Isı açığa çıkıyor.",
                    2=>"Buhar ve gazlar sıcak kalıntıda boşluklar oluşturuyor. Sütunun yüzeyine dikkat et.",
                    _=>"Sütunun hacmi arttı. Gözenekler ile hacim değişimi arasındaki ilişkiyi düşün."
                };
            }
        }
        if (elapsed<Duration) return;
        Playing = false;
        Silence();
    }

    void Silence()
    {
        audioSource.Stop();
        vapour.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public override void Stop()
    {
        Playing = false;
        Charring = Expansion = 0;
        Silence();
        cabinet.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (texture) Destroy(texture);
        if (mesh) Destroy(mesh);
        if (solid) Destroy(solid);
        if (glass) Destroy(glass);
        if (amber) Destroy(amber);
    }
}
