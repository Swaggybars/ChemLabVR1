using System;
using UnityEngine;
using static LabProps;

// Ideal 1 M strong acid and base. Display pH at 25 °C independently of the heat estimate.
public sealed class NeutralisationEffect : ExperimentEffect
{
    public override float InitialFraction => .3f;
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.Neutralisation;
    static readonly float[] ratios = {0, .25f, .75f, .99f, .999f, 1, 1.05f};
    public bool Finished => step == ratios.Length-1 && !Playing;
    int step;
    float elapsed;
    ExperimentData data;
    ExperimentStation station;
    GuidedBench lab;
    LabMeasurements meter;
    Transform mounted, jet;
    AudioSource pump;
    const float Duration = 1.05f;

    public static (float ph, float temperature) Calculate(double ratio)
    {
        // Charge balance: [H+] - [OH-] = excess. Use the larger root on either side.
        double excess = (1-ratio)/(1+ratio);
        double major = .5*(Math.Abs(excess)+Math.Sqrt(excess*excess+4e-14));
        double ph = excess >= 0 ? -Math.Log10(major) : 14+Math.Log10(major);
        double heat = 57000 * Math.Min(1,ratio);
        return ((float)Math.Max(0,ph), (float)(25+heat/(4180*(1+ratio))));
    }

    public override void Initialize()
    {
        station = GetComponent<ExperimentStation>();
        meter = station.Meter;
        lab = GetComponent<GuidedBench>();
        data = GetComponent<ExperimentManager>().CurrentExperiment;
        var paint = GetComponent<LabProps>();
        pump = gameObject.AddComponent<AudioSource>();
        pump.playOnAwake = false;
        pump.clip = station.fillSound;
        pump.volume = .26f;
        var source = station.tip.parent;
        HideModel(lab.token.transform);
        lab.token.name = "NaOH kartuşu";
        var barrel = Group(source,"Dozlayıcı",Vector3.zero);
        Cylinder(barrel,paint.Blue,.008f,.047f,.129f);
        Cylinder(barrel,paint.Steel,-.065f,.05f,.019f);
        Cylinder(barrel,paint.White,.077f,.033f,.018f);
        Cylinder(barrel,paint.White,.104f,.011f,.038f);
        for (int i=0; i<6; i++) Cylinder(barrel,paint.Mint,-.04f+i*.018f,.048f,.002f);
        mounted = Instantiate(barrel,transform,false);
        mounted.rotation = Quaternion.Euler(90,0,0);
        mounted.position = station.dock.position + Vector3.up*.306f;
        // The horizontal bracket links the locked cartridge to the rear dosing column.
        var clamp = Group(mounted,"Kartuş yuvası",new(0,0,.04f));
        clamp.rotation = Quaternion.identity;
        Part(clamp,paint.Steel,new(0,0,.074f),new(.025f,.023f,.15f));
        Part(clamp,paint.Navy,Vector3.zero,new(.058f,.012f,.058f),PrimitiveType.Cylinder);
        Part(clamp,paint.Mint,new(0,.009f,0),new(.059f,.002f,.059f),PrimitiveType.Cylinder);
        jet = Part(transform,paint.Mint,Vector3.zero,Vector3.one,PrimitiveType.Cylinder);
        jet.GetComponent<Renderer>().sharedMaterial = station.stream.GetComponent<Renderer>().sharedMaterial;
    }

    static void Cylinder(Transform parent, Material material, float z, float diameter, float length)
    {
        Part(parent,material,new(0,0,z),new(diameter,length*.5f,diameter),PrimitiveType.Cylinder)
            .localRotation = Quaternion.Euler(90,0,0);
    }

    public override void OnFilling() => meter.SetLiquidColor(LabMeasurements.UniversalIndicator(0));

    public override void Prime()
    {
        var reading = Calculate(0);
        meter.Read(reading.ph,reading.temperature,LabMeasurements.UniversalIndicator(reading.ph));
    }

    public override void Play(bool showAlternative, Vector3? start = null)
    {
        mounted.gameObject.SetActive(true);
        lab.token.gameObject.SetActive(false);
        step = 0;
        Prime();
        Explain();
    }

    public void Dose()
    {
        if (Playing || Finished || !mounted.gameObject.activeSelf) return;
        elapsed = 0;
        Playing = true;
        lab.action.interactable = false;
        lab.copy.text = "Doz veriliyor. Rengi ve sıcaklığı izle.";
        pump.Play();
    }

    void Update()
    {
        if (!Playing) return;
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed/Duration);
        float ratio = Mathf.SmoothStep(ratios[step],ratios[step+1],t);
        if (t>=1) ratio = ratios[step+1];
        var reading = Calculate(ratio);
        float fraction = station.InitialFraction*(1+ratio);
        lab.beaker.SetMixtureVolume(fraction*lab.beaker.Capacity);
        station.SetLevel(2*fraction);
        meter.Read(reading.ph,reading.temperature,LabMeasurements.UniversalIndicator(reading.ph));
        float top = mounted.position.y-.123f;
        float bottom = station.liquid.position.y+station.liquid.lossyScale.y;
        jet.position = new(mounted.position.x,(top+bottom)*.5f,mounted.position.z);
        float width = step<2 ? .004f : .002f;
        jet.localScale = new(width,(top-bottom)*.5f,width);
        jet.gameObject.SetActive(t<1 && (step<2 || Mathf.Repeat(4*t,1)<.5f));
        if (t<1) return;
        pump.Stop();
        step++;
        Playing = false;
        Explain();
    }

    void Explain()
    {
        lab.caption.text = $"MODEL     pH {meter.PH:F2}     /     {meter.Temperature:F1} °C     /     {lab.beaker.CurrentAmount:F1} mL";
        lab.copy.text = step switch {
            0 => data.observeInstruction,
            5 => "Eşdeğerlik • Asit ve baz eşit mol sayısında tepkimeye girdi. İndikatör yeşil. Sıcaklık en yüksek değerinde. Bir doz daha verirsen ne olur?",
            6 => "Baz fazlası • pH hızla arttı. Asit tükendiği için yeni nötrleşme ısısı yok. Ek çözelti karışımı biraz soğuttu.",
            _ => $"Asit fazlası • Nötrleşme oranı %{ratios[step]*100:0.#}. Isı açığa çıkıyor. Eşdeğerliğe yaklaştıkça pH değişimine dikkat et."
        };
        lab.actionLabel.text = Finished ? "Değerlendirme" : step==5 ? "Baz fazlası" : "Doz ver";
        lab.action.interactable = true;
    }

    public override void Stop()
    {
        Playing = false;
        step = 0;
        mounted.gameObject.SetActive(false);
        jet.gameObject.SetActive(false);
        pump.Stop();
        meter.Hide();
    }
}
