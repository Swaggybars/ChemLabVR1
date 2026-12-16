using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using UnityEngine;

// Only the VR station handles equipment preparation. The data preview stays independent.
public sealed class SodiumStation : MonoBehaviour
{
    public enum Phase { Closed, Opening, Place, Docked, Filling, Ready }
    public Phase Current { get; private set; }
    public Transform shutter, dock, spout, stream, liquid, tip;
    public GameObject padLight;
    public SodiumReaction reaction;
    public AudioClip slideSound, fillSound, clickSound;

    private GuidedBench bench;
    private ExperimentManager manager;
    private BenchItemReturn vessel;
    private AudioSource speaker;
    private Vector3 parked, liquidSize;
    private float elapsed;
    private bool dockPending, returnPending;
    private Vector3 detached;
    private LineRenderer ring;
    private Material ringMaterial;
    private Color original;

    public void Initialize(GuidedBench view, ExperimentManager flow)
    {
        bench = view;
        manager = flow;
        vessel = bench.beaker.GetComponent<BenchItemReturn>();
        vessel.GetComponent<Grabbable>().WhenPointerEventRaised += VesselEvent;
        speaker = GetComponent<AudioSource>();
        parked = spout.localPosition;
        liquidSize = liquid.localScale;
        ring = bench.marker.GetComponent<LineRenderer>();
        ringMaterial = ring.material;
        original = ringMaterial.GetColor("_BaseColor");
        reaction.Initialize();
    }

    private void OnDestroy()
    {
        if (vessel) vessel.GetComponent<Grabbable>().WhenPointerEventRaised -= VesselEvent;
        if (ringMaterial) Destroy(ringMaterial);
    }

    static void AllowGrab(BenchItemReturn item, bool active)
    {
        foreach (var hand in item.GetComponentsInChildren<HandGrabInteractable>(true)) hand.enabled = active;
        foreach (var controller in item.GetComponentsInChildren<GrabInteractable>(true)) controller.enabled = active;
    }

    private void VesselEvent(PointerEvent evt)
    {
        if (Current != Phase.Place || vessel.IsHeld) return;
        if (evt.Type != PointerEventType.Unselect && evt.Type != PointerEventType.Cancel) return;
        Vector3 d = vessel.transform.position - dock.position;
        dockPending = evt.Type == PointerEventType.Unselect && d.x*d.x+d.z*d.z < .0144f &&
                      d.y > -.065f && d.y < .19f && vessel.transform.up.y > .72f;
        returnPending = !dockPending;
    }

    public void ResetStation()
    {
        Current = Phase.Closed;
        elapsed = 0;
        dockPending = returnPending = false;
        speaker.Stop();
        reaction.Stop();
        shutter.localRotation = Quaternion.identity;
        spout.localPosition = parked;
        stream.gameObject.SetActive(false);
        padLight.SetActive(false);
        AllowGrab(vessel, false);
        AllowGrab(bench.token, false);
        bench.beaker.ClearContainer();
        SetWater(0);
        tip.gameObject.SetActive(true);
        ringMaterial.SetColor("_BaseColor",original);
    }

    private void SetWater(float fraction)
    {
        liquid.gameObject.SetActive(fraction > 0);
        liquid.localScale = new Vector3(liquidSize.x, Mathf.Max(.001f, fraction)*liquidSize.y, liquidSize.z);
        liquid.localPosition = new Vector3(0,.007f + liquid.localScale.y,0);
    }

    public void Begin()
    {
        speaker.PlayOneShot(slideSound, .48f);
        elapsed = 0;
        Current = Phase.Opening;
        bench.caption.text = "1 / 5    MALZEME DOLABI";
        bench.copy.text = "Sağındaki dolap açılıyor. Boş beheri bul.";
        bench.action.gameObject.SetActive(false);
        bench.reset.gameObject.SetActive(true);
    }

    public void Fill()
    {
        if (Current != Phase.Docked) return;
        Current = Phase.Filling;
        elapsed = 0;
        bench.action.gameObject.SetActive(false);
        bench.copy.text = "Sanal dolum istasyonu çalışıyor. Beherdeki su seviyesini izle.";
    }

    public void Tick()
    {
        elapsed += Time.deltaTime;
        switch (Current)
        {
            case Phase.Opening:
                float open = Mathf.SmoothStep(0,1,elapsed/.82f);
                shutter.localRotation = Quaternion.Euler(98f*open,0,0);
                if (open >= 1)
                {
                    Current = Phase.Place;
                    padLight.SetActive(true);
                    AllowGrab(vessel,true);
                    bench.copy.text = "Dolaptaki boş beheri kavra. Solundaki ışıklı tabana dik olarak bırak.";
                }
                break;
            case Phase.Place:
                if (vessel.IsHeld) { dockPending = returnPending = false; break; }
                if (returnPending)
                {
                    returnPending = false;
                    vessel.ReturnHome();
                    bench.copy.text = "Beher dolaba döndü. Tabanın ortasına dik olarak bırakmayı dene.";
                }
                if (!dockPending) break;
                dockPending = false;
                AllowGrab(vessel,false);
                vessel.MoveTo(dock.position, Quaternion.identity);
                padLight.SetActive(false);
                speaker.PlayOneShot(clickSound,.36f);
                Current = Phase.Docked;
                bench.caption.text = "2 / 5    SU DOLUMU";
                bench.copy.text = "Beher yerine oturdu. Su doldur düğmesiyle sanal istasyonu çalıştır.";
                bench.actionLabel.text = "Su doldur";
                bench.action.gameObject.SetActive(true);
                break;
            case Phase.Filling:
                float move = Mathf.SmoothStep(0,1,elapsed/.42f) - Mathf.SmoothStep(0,1,(elapsed-2.3f)/.45f);
                spout.localPosition = parked + Vector3.back * (.15f * move);
                float level = Mathf.Clamp01((elapsed-.42f)/1.85f);
                bool flowing = level > 0 && level < 1;
                if (flowing && !stream.gameObject.activeSelf) speaker.PlayOneShot(fillSound,.6f);
                stream.gameObject.SetActive(flowing);
                SetWater(level);
                float amount = bench.beaker.Capacity*.5f*level - bench.beaker.CurrentAmount;
                if (amount > 0) bench.beaker.AddChemical(manager.CurrentExperiment.targetChemical,amount);
                if (elapsed < 2.78f) break;
                Current = Phase.Ready;
                AllowGrab(bench.token,true);
                manager.StartExperiment();
                break;
            case Phase.Ready:
                if (manager.CurrentStep == ExperimentManager.Step.Release)
                    ringMaterial.SetColor("_BaseColor", InTarget ? new Color(.16f,1,.19f) : original);
                break;
        }
    }

    public bool InTarget
    {
        get
        {
            Vector3 d = tip.position - bench.marker.position;
            return Current == Phase.Ready && !bench.beaker.IsEmpty && d.y > -.035f && d.y < .12f &&
                   d.x*d.x + d.z*d.z < .0036f;
        }
    }

    public void RememberTip() => detached = tip.position;

    public void Release(bool accepted)
    {
        bench.token.ReturnHome();
        if (!accepted) return;
        tip.gameObject.SetActive(false);
        AllowGrab(bench.token,false);
        reaction.Play(false,detached);
    }

}
