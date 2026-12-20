using UnityEngine;
using static LabProps;

// Three independent gas models share the same simulated CO2 yield and initial temperature.
public sealed class PressureEffect : ExperimentEffect
{
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.Pressure;
    public override string ReplayLabel => "Karşılaştır";
    public override string ReplayTitle => "AÇIK SİSTEM   /   BALON   /   SABİT HACİM";
    public override string ReplayDescription => "Aynı gaz çıkışının üç modeldeki etkisini karşılaştır. İbre ve dijital gösterge başlangıca göre basıncı gösteriyor.";
    public const float Duration = 4.5f;
    public int Mode { get; private set; }
    public bool Finished => Mode==2 && !Playing;
    public float PressureRatio { get; private set; }
    public float VolumeRatio { get; private set; }
    public bool BalloonVisible => balloon.gameObject.activeSelf;

    GuidedBench lab;
    ExperimentStation station;
    LabMeasurements meter;
    Transform balloon, gauge, needle, rim, dose;
    TMPro.TMP_Text modeLabel;
    OxygenBubbles cloud;
    Material orange, rubber;
    Mesh latex;
    bool replay;
    float timer, nextRead, surface;
    Vector3 drop;
    static readonly string[] names = {"AÇIK SİSTEM","ESNEK BALON","SABİT HACİM"};
    static readonly string[] prompts = {
        "CO₂ havaya karışır. Gösterge, basıncın ilk değerine oranını gösterir. 1,00 değeri değişim olmadığını belirtir.",
        "Aynı gaz bu kez balonu genişletir. Esnek yüzey dışarı doğru hareket ederken basınç az artar.",
        "Yalnızca sayısal model. Gaz çıkamaz ve hacim büyüyemezse basınç artar. Bu durumu gerçek kapta deneme."
    };

    public override void Initialize()
    {
        lab = GetComponent<GuidedBench>();
        station = GetComponent<ExperimentStation>();
        meter = station.Meter;
        var p = GetComponent<LabProps>();
        meter.ConfigureGauge("BASINÇ ORANI",20,40);
        orange = new Material(p.White) { color = new Color(1,.38f,.045f) };
        rubber = new Material(Resources.Load<Shader>("LabKit/BalloonLatex"));
        HideModel(lab.token.transform);
        lab.token.name = "CO₂ kapsülü";
        var root = station.tip.parent;
        Part(root,orange,new(0,0,.015f),new(.055f,.083f,.055f),PrimitiveType.Capsule).localRotation = Quaternion.Euler(90,0,0);
        for (int i=0;i<3;i++)
            Part(root,p.Navy,new(0,0,-.02f+i*.016f),new(.056f,.003f,.056f),PrimitiveType.Cylinder).localRotation = Quaternion.Euler(90,0,0);
        Part(root,p.White,new(0,0,.096f),new(.037f,.027f,.037f),PrimitiveType.Cylinder).localRotation = Quaternion.Euler(90,0,0);
        dose = Part(transform,p.White,Vector3.zero,new(.022f,.011f,.022f),PrimitiveType.Sphere);
        var sites = new Vector3[8];
        for(int i=0;i<sites.Length;i++)
            sites[i]=station.dock.position+new Vector3(Mathf.Sin(i*2.4f)*.02f,.013f,Mathf.Cos(i*2.4f)*.018f);
        cloud = gameObject.AddComponent<OxygenBubbles>();
        cloud.Initialize(sites);
        BuildGauge(p);
        BuildBalloon(p);
    }

    void BuildGauge(LabProps p)
    {
        gauge = Group(transform,"Basınç göstergesi",station.dock.position+new Vector3(-.196f,.203f,.125f));
        var stand = Group(gauge,"Ayak",new(0,-.106f,.022f));
        Part(stand,p.Navy,Vector3.zero,new(.026f,.23f,.018f));
        Part(stand,p.Steel,new(0,-.11f,0),new(.125f,.01f,.074f));
        gauge.localRotation = Quaternion.Euler(25,-26,0);
        stand.SetPositionAndRotation(gauge.position+new Vector3(-.015f,-.116f,.045f),Quaternion.identity);
        Part(gauge,p.Steel,Vector3.zero,new(.155f,.012f,.155f),PrimitiveType.Cylinder).localRotation = Quaternion.Euler(90,0,0);
        Part(gauge,p.Navy,new(0,0,-.012f),new(.145f,.003f,.145f),PrimitiveType.Cylinder).localRotation = Quaternion.Euler(90,0,0);
        for(int i=0;i<=20;i++)
        {
            var tick = Group(gauge,"Çizgi",Vector3.back*.016f);
            tick.localRotation = Quaternion.Euler(0,0,105-i*10.5f);
            Part(tick,i<8?p.Mint:i<16?orange:rubber,new(0,.058f,0),new(.003f,i%5==0?.016f:.009f,.002f));
        }
        needle = Group(gauge,"İbre",new(0,0,-.019f));
        Part(needle,p.White,new(0,.024f,0),new(.0035f,.057f,.003f));
        Part(needle,orange,Vector3.zero,Vector3.one*.014f,PrimitiveType.Sphere);
        modeLabel = Label(gauge,lab.copy,new(0,-.03f,-.021f),"",.121f,.019f);
    }

    void BuildBalloon(LabProps p)
    {
        rim = Group(transform,"Balon modeli",station.dock.position+Vector3.up*.127f);
        Part(rim,p.Steel,Vector3.zero,new(.111f,.006f,.111f),PrimitiveType.Cylinder);
        Part(rim,rubber,new(0,.008f,0),new(.036f,.005f,.036f),PrimitiveType.Cylinder);
        balloon = Group(rim,"Lateks",Vector3.up*.01f);
        const int cols=32, rows=24;
        var vertices=new Vector3[cols*(rows+1)];
        var indices=new int[cols*rows*6];
        int n=0;
        for (int j=0;j<=rows;j++)
        {
            float theta=Mathf.PI*j/rows;
            float y=(1-Mathf.Cos(theta))*.5f;
            float r=Mathf.Sin(theta)*(.72f+.42f*y);
            for (int i=0;i<cols;i++)
            {
                float a=i*2*Mathf.PI/cols;
                int u=j*cols+i,v=j*cols+(i+1)%cols;
                vertices[u]=new(r*Mathf.Cos(a),y,r*Mathf.Sin(a));
                if(j==rows) continue;
                indices[n++]=u; indices[n++]=u+cols; indices[n++]=v;
                indices[n++]=v; indices[n++]=u+cols; indices[n++]=v+cols;
            }
        }
        latex=new Mesh {name="Balon",vertices=vertices,triangles=indices};
        latex.RecalculateNormals();
        balloon.gameObject.AddComponent<MeshFilter>().sharedMesh=latex;
        balloon.gameObject.AddComponent<MeshRenderer>().sharedMaterial=rubber;
    }

    public override void OnFilling() => meter.SetLiquidColor(new Color(1,.945f,.71f),.42f);
    public override void Prime()
    {
        gauge.gameObject.SetActive(true);
        surface = station.liquid.position.y+station.liquid.lossyScale.y;
        Mode=0;
        Read(0);
    }

    public override void Play(bool showAlternative,Vector3? start=null)
    {
        replay=showAlternative;
        drop=start ?? lab.marker.position;
        Begin(0);
    }

    public void NextMode()
    {
        if (!Playing && !Finished) Begin(Mode+1);
    }

    void Begin(int mode)
    {
        Mode=mode;
        timer=nextRead=0;
        Playing=true;
        modeLabel.text=names[mode];
        rim.gameObject.SetActive(mode==1);
        balloon.gameObject.SetActive(mode==1);
        dose.gameObject.SetActive(mode==0);
        dose.position=drop;
        cloud.Begin(surface);
        if (!replay)
        {
            lab.caption.text=$"MODEL   {mode+1} / 3     {names[mode]}";
            lab.copy.text=prompts[mode];
            lab.action.interactable=false;
            lab.actionLabel.text=mode switch {0=>"Balonu gör",1=>"Sabit hacim",_=>"Değerlendirme"};
        }
        Read(0);
    }

    void Read(float f)
    {
        // Relative amount confined to the modelled volume. The balloon wall has a small elastic load.
        float amount=Mode==0 ? 1 : 1+.55f*f;
        PressureRatio=Mode switch {0=>1,1=>1+.04f*f,_=>amount};
        VolumeRatio=amount/PressureRatio;
        float angle=Mathf.Clamp01((PressureRatio-1)/.6f);
        needle.localRotation=Quaternion.Euler(0,0,105-angle*210);
        if (Mode==1)
        {
            float size=Mathf.Pow(Mathf.Max(0,(VolumeRatio-1)/.49f),1f/3);
            balloon.localScale=new(.009f+.049f*size,.032f+.11f*size,.009f+.049f*size);
            balloon.localRotation=Quaternion.Euler(0,0,6*Mathf.Sin(timer*4)*(1-f));
        }
        if(timer<nextRead && f<1) return;
        nextRead=timer+.08f;
        meter.ReadGauge($"P / P<sub>0</sub>   {PressureRatio:F2}",angle,25);
    }

    void Update()
    {
        if(!Playing) return;
        timer=Mathf.Min(Duration,timer+Time.deltaTime);
        float t=Mathf.Max(0,timer-.2f);
        if (Mode==0)
        {
            dose.position=Vector3.Lerp(drop,new Vector3(station.dock.position.x,surface,station.dock.position.z),timer*timer/.04f);
            dose.gameObject.SetActive(timer<.2f);
        }
        float x=t/(Duration-.2f);
        if (t>0 && Mode!=2) cloud.Tick(t,Mathf.Pow(1-x,1.5f));
        Read(1-(1-x)*(1-x));
        if(timer<Duration) return;
        cloud.Clear();
        Playing=false;
        if (replay && !Finished) NextMode();
    }

    public override void Stop()
    {
        Playing=replay=false;
        Mode=0;
        VolumeRatio=PressureRatio=1;
        cloud.Clear();
        gauge.gameObject.SetActive(false);
        rim.gameObject.SetActive(false);
        balloon.gameObject.SetActive(false);
        dose.gameObject.SetActive(false);
        meter.Hide();
    }

    void OnDestroy()
    {
        if (rubber) Destroy(rubber);
        if (orange) Destroy(orange);
        if (latex) Destroy(latex);
    }
}
