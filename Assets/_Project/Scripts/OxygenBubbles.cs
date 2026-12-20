using UnityEngine;

// One billboard batch for the bubble plumes and the small caps which burst at the surface.
public sealed class OxygenBubbles : MonoBehaviour
{
    const int Capacity = 224;
    readonly ParticleSystem.Particle[] particles = new ParticleSystem.Particle[Capacity];
    readonly float[] born = new float[Capacity], transit = new float[Capacity], size = new float[Capacity];
    readonly Vector3[] origin = new Vector3[Capacity];
    readonly System.Random random = new(310);
    Vector3[] sites;
    Material film;
    ParticleSystem cloud;
    AudioSource fizz;
    AudioClip sound;
    float surface, lastTime, carry;
    int cursor;
    public int Visible { get; private set; }

    float RandomBetween(float a,float b) => Mathf.Lerp(a,b,(float)random.NextDouble());

    public void Initialize(Vector3[] sources)
    {
        sites = sources;
        var root = LabProps.Group(transform,"Oksijen",Vector3.zero);
        root.position = sites[0];
        cloud = root.gameObject.AddComponent<ParticleSystem>();
        cloud.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = cloud.main;
        main.playOnAwake = false;
        main.maxParticles = Capacity;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = cloud.emission;
        emission.enabled = false;
        var renderer = cloud.GetComponent<ParticleSystemRenderer>();
        film = new Material(Resources.Load<Shader>("LabKit/OxygenBubble"));
        renderer.sharedMaterial = film;
        renderer.sortMode = ParticleSystemSortMode.Distance;
        fizz = root.gameObject.AddComponent<AudioSource>();
        fizz.playOnAwake = false;
        fizz.loop = true;
        fizz.spatialBlend = .86f;
        fizz.minDistance = .5f;
        fizz.clip = sound = MakeSound();
    }

    // Damped, slightly rising tones for the short bursts, on top of a soft fizz.
    AudioClip MakeSound()
    {
        const int hz = 22050;
        var data = new float[hz*3];
        for(int i=0;i<data.Length;i++) data[i] = RandomBetween(-.032f,.032f);
        for(int i=0;i<470;i++)
        {
            int start = random.Next(data.Length);
            float frequency = RandomBetween(550,3300);
            float gain = RandomBetween(.015f,.086f);
            for(int j=0;j<680;j++)
            {
                float t = j/(float)hz;
                data[(start+j)%data.Length] += gain*Mathf.Exp(-t*190)*Mathf.Sin(2*Mathf.PI*frequency*t*(1+6*t));
            }
        }
        var clip = AudioClip.Create("Oksijen kabarcıkları",data.Length,1,hz,false);
        clip.SetData(data,0);
        return clip;
    }

    public void Begin(float y)
    {
        Clear();
        surface = y;
        cursor = 0;
        lastTime = carry = 0;
        cloud.Play();
    }

    public void Tick(float time,float remaining)
    {
        float intensity = Mathf.Min(time/.45f,1)*remaining;
        if (!fizz.isPlaying) fizz.Play();
        fizz.volume = .75f*Mathf.Sqrt(intensity);
        fizz.pitch = .82f+.3f*intensity;
        float dt = Mathf.Min(time-lastTime,.12f);
        lastTime = time;
        carry += 360*intensity*dt;
        while(carry>=1)
        {
            carry--;
            int i = cursor++%Capacity;
            born[i] = time-RandomBetween(0,dt);
            transit[i] = RandomBetween(.22f,.57f);
            size[i] = RandomBetween(.002f,.0063f);
            int index = random.Next(sites.Length);
            origin[i] = sites[index];
            origin[i].y = Mathf.Lerp(surface,sites[index].y,Mathf.Clamp01((time-index*.006f)/.4f));
        }
        Visible = 0;
        for (int i=0;i<Capacity;i++)
        {
            if (transit[i]==0) continue;
            float age = time-born[i];
            float rise = age/transit[i];
            float cap = Mathf.Max(0,age-transit[i])/.115f;
            if (cap>=1) continue;
            var p = origin[i];
            p.y = Mathf.Lerp(p.y,surface,Mathf.Pow(rise,1.21f));
            float spread = .002f+.005f*Mathf.Min(1,rise);
            p.x += spread*Mathf.Sin(age*15+i*2.4f);
            p.z += spread*Mathf.Cos(age*13+i);
            particles[Visible++] = new ParticleSystem.Particle {
                position=p, startLifetime=1, remainingLifetime=1,
                startSize=size[i]*Mathf.Lerp(.54f,1.25f,rise)*(1+.4f*cap),
                startColor = new Color(1,1,1,1-cap)
            };
        }
        cloud.SetParticles(particles,Visible);
    }

    public void Pause(bool paused)
    {
        if (paused)
        {
            cloud.Pause();
            fizz.Pause();
        }
        else
        {
            cloud.Play();
            fizz.UnPause();
        }
    }

    public void Clear()
    {
        Visible = 0;
        System.Array.Clear(transit,0,Capacity);
        cloud.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        fizz.Stop();
    }

    void OnDestroy()
    {
        if (film) Destroy(film);
        if (sound) Destroy(sound);
    }
}
