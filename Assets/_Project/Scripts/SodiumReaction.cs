using UnityEngine;

// The timeline illustrates a surface reaction. It is not a quantitative kinetics model.
public sealed class SodiumReaction : ExperimentEffect
{
    public Transform surface, bead, fragment;
    public Transform[] foam;
    public LineRenderer[] ripples;
    public ParticleSystem spray, vapour;
    public Light glow;
    public AudioClip normal, ignition;
    public override ExperimentData.ReactionEffect Kind => ExperimentData.ReactionEffect.SodiumWater;
    public override string ReplayLabel => "Tutuşmayı izle";
    public override string ReplayTitle => "OLASI TUTUŞMA   /   YENİDEN CANLANDIRMA";
    public override string ReplayDescription => "Hidrojen tutuşabilir. Sarı ışık, ısınan sodyumun yaydığı ışıktır. Bu etki her tepkimede görülmez.";
    public const float Duration = 5.6f;

    private AudioSource speaker;
    private float time, nextPuff;
    private Vector3 spawn;
    private bool ignite, burst;
    private readonly System.Random random = new System.Random(311);

    public override void Initialize()
    {
        speaker = GetComponent<AudioSource>();
        Stop();
    }

    public override void Stop()
    {
        Playing = false;
        speaker.Stop();
        spray.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        vapour.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        foreach (var p in foam) p.gameObject.SetActive(false);
        foreach (var ring in ripples) ring.enabled = false;
        bead.gameObject.SetActive(false);
        fragment.gameObject.SetActive(false);
        glow.enabled = false;
    }

    public override void Play(bool showIgnition, Vector3? start = null)
    {
        Stop();
        spawn = start ?? surface.position + Vector3.up * .105f;
        ignite = showIgnition;
        burst = false;
        time = nextPuff = 0;
        Playing = true;
        fragment.position = spawn;
        fragment.gameObject.SetActive(true);
        spray.Play();
        vapour.Play();
    }

    float Range(float min, float max) => Mathf.Lerp(min,max,(float)random.NextDouble());

    static Vector3 Drift(float t)
    {
        float radius = .023f + .009f * Mathf.Sin(t*6.1f);
        float angle = t*6.8f + 1.15f*Mathf.Sin(t*4.7f);
        return new Vector3(Mathf.Sin(angle)*radius, .003f + .0015f*Mathf.Sin(t*20), Mathf.Cos(angle)*radius);
    }

    void Emit(ParticleSystem system, Vector3 pos, Vector3 velocity, float size, Color color, float duration)
    {
        var particle = new ParticleSystem.EmitParams {
            position = pos, velocity = velocity, startSize = size,
            startColor = color, startLifetime = duration
        };
        system.Emit(particle,1);
    }

    private void Update()
    {
        if (!Playing) return;
        time += Time.deltaTime;
        if (time >= Duration) { Stop(); return; }
        Vector3 center = surface.position;
        const float fall = .19f;
        if (time < fall)
        {
            fragment.position = Vector3.Lerp(spawn,center+Drift(0),Mathf.Pow(time/fall,2));
            return;
        }
        if (!bead.gameObject.activeSelf)
        {
            fragment.gameObject.SetActive(false);
            bead.gameObject.SetActive(true);
            speaker.PlayOneShot(ignite ? ignition : normal, .64f);
        }
        float t = time - fall;
        float strength = Mathf.SmoothStep(1,0,Mathf.InverseLerp(2.3f,4.7f,t));
        Vector3 source = center + Drift(t);
        bead.position = source;
        bead.localScale = Vector3.one * (.017f * Mathf.Pow(strength,.45f));
        for (int i=0; i<foam.Length; i++)
        {
            var b = foam[i];
            float age = Mathf.Repeat(t*(2.9f+i*.135f)+i*.618f,1);
            Vector3 trail = Drift(Mathf.Max(t-age*.22f,0));
            b.position = center + trail + new Vector3(.008f*Mathf.Cos(i*2.4f),age*.009f-.005f,.008f*Mathf.Sin(i*2.4f));
            b.localScale = Vector3.one * (.0065f * Mathf.Sin(age*Mathf.PI) * strength);
            b.gameObject.SetActive(strength > .01f);
        }
        for (int i=0; i<ripples.Length; i++)
        {
            float age = Mathf.Repeat(t*2.15f+i/(float)ripples.Length,1);
            var ring = ripples[i];
            ring.enabled = strength>.02f;
            ring.transform.localScale = Vector3.one * (.009f+.036f*age);
            ring.widthMultiplier = .0014f*(1-age)*strength;
        }
        float light = ignite ? Mathf.Exp(-Mathf.Pow((t-1.45f)/.39f,2)) : 0;
        glow.enabled = light > .02f;
        glow.transform.position = source + Vector3.up*.065f;
        glow.intensity = light * (.55f+.12f*Mathf.Sin(t*65));
        if (ignite && !burst && t>=1.43f)
        {
            burst = true;
            for(int i=0;i<42;i++)
                Emit(spray,source,new Vector3(Range(-.68f,.68f),Range(1.12f,2.1f),Range(-.46f,.46f)),
                    Range(.006f,.012f),new Color(1,.78f,.18f),Range(.19f,.34f));
            Emit(vapour,source+Vector3.up*.045f,Vector3.up*.28f,.105f,new Color(1,.8f,.28f,.58f),.11f);
        }
        if (t < nextPuff || strength<=0) return;
        nextPuff = t+.023f;
        Emit(vapour,source,Vector3.up*.096f,.033f,new Color(.82f,.96f,1,.48f*strength),.21f);
        Emit(spray,source,new Vector3(Range(-.12f,.12f),Range(.32f,.81f),Range(-.12f,.12f)),
             .005f,new Color(.75f,.93f,1,strength),.13f);
        if (light > .025f)
        {
            for(int i=0;i<4;i++)
                Emit(vapour,source,new Vector3(Range(-.095f,.095f),Range(.36f,.68f),Range(-.09f,.09f)),
                    Range(.021f,.047f),i%2==0 ? new Color(1,.96f,.48f,light) : new Color(1,.4f,.025f,light),Range(.10f,.23f));
            Emit(vapour,source+Vector3.up*.072f,new Vector3(.035f,.22f,0),.073f,new Color(.9f,.92f,1,.09f*light),.75f);
        }
    }
}
