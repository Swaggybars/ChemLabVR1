using Oculus.Interaction;
using UnityEngine;
using Kind = ExperimentData.ReactionEffect;

// Only the VR station handles equipment preparation. The data preview stays independent.
public sealed class ExperimentStation : MonoBehaviour
{
    public EquipmentCabinet cabinet;
    public enum Phase { Closed, Opening, Place, Docked, Filling, Ready }
    public Phase Current { get; private set; }
    public Transform shutter, dock, spout, stream, liquid, tip;
    public GameObject padLight;
    public ExperimentEffect reaction { get; private set; }
    public bool Playing => reaction && reaction.Playing;
    public bool HasReplay => reaction && !string.IsNullOrEmpty(reaction.ReplayLabel);
    public AudioClip slideSound, fillSound, clickSound;

    public LabMeasurements Meter { get; private set; }
    public float InitialFraction => reaction ? reaction.InitialFraction : .5f;
    private bool Enclosed => manager.CurrentExperiment.Enclosed;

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
        var data = flow.CurrentExperiment;
        if (data.effect is not (Kind.None or Kind.Bubbles or Kind.SodiumWater))
        {
            // The second tool bay reuses the Meta hand/controller setup of the tongs.
            var bay = System.Array.Find(cabinet.stock, x => x.id == "tongs");
            bay.id = data.toolId;
            bay.label = string.IsNullOrWhiteSpace(data.toolLabel) ? data.reagent.chemicalFormula : data.toolLabel;
            switch (data.effect)
            {
                case Kind.Neutralisation: gameObject.AddComponent<NeutralisationEffect>(); break;
                case Kind.Peroxide: gameObject.AddComponent<PeroxideEffect>(); break;
                case Kind.DryIce: gameObject.AddComponent<DryIceEffect>(); break;
                case Kind.Copper: gameObject.AddComponent<CopperEffect>(); break;
                case Kind.Sugar: gameObject.AddComponent<SugarEffect>(); break;
                case Kind.Pressure: gameObject.AddComponent<PressureEffect>(); break;
                case Kind.Thermite: gameObject.AddComponent<ThermiteEffect>(); break;
            }
            if (Enclosed) spout.gameObject.SetActive(false);
            foreach (var text in GetComponentsInChildren<TMPro.TMP_Text>(true))
                if (text.text == "H₂O") text.text = Enclosed ? "VR" : data.effect == Kind.Pressure ? "SİRKE" : data.targetChemical.chemicalFormula;
            // Clear serialized sodium-only visuals before the shared station is displayed.
            var sodium = GetComponentInChildren<SodiumReaction>(true);
            if (sodium) sodium.Initialize();
        }
        cabinet.Initialize(shutter.parent, view, flow.CurrentExperiment);
        // Keep the liquid, target and release point on the equipment selected by the recipe.
        liquid.SetParent(bench.beaker.transform, false);
        bench.marker.SetParent(bench.beaker.transform, false);
        vessel = bench.beaker.GetComponent<BenchItemReturn>();
        vessel.GetComponent<Grabbable>().WhenPointerEventRaised += VesselEvent;
        speaker = GetComponent<AudioSource>();
        parked = spout.localPosition;
        liquidSize = liquid.localScale;
        ring = bench.marker.GetComponent<LineRenderer>();
        ringMaterial = ring.material;
        original = ringMaterial.GetColor("_BaseColor");
        // The scene can host several effects, but only the selected one runs.
        reaction = System.Array.Find(GetComponentsInChildren<ExperimentEffect>(true),
            effect => effect.Kind == flow.CurrentExperiment.effect);
        Meter = gameObject.AddComponent<LabMeasurements>();
        Meter.Initialize(this,view,GetComponent<LabProps>());
        if (reaction) reaction.Initialize();
        else if (flow.CurrentExperiment.effect != ExperimentData.ReactionEffect.Bubbles &&
                 flow.CurrentExperiment.effect != ExperimentData.ReactionEffect.None)
            throw new System.InvalidOperationException("Eksik görsel efekt: " + flow.CurrentExperiment.effect);
    }

    private void OnDestroy()
    {
        if (vessel) vessel.GetComponent<Grabbable>().WhenPointerEventRaised -= VesselEvent;
        if (ringMaterial) Destroy(ringMaterial);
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
        if (reaction) reaction.Stop();
        shutter.localRotation = Quaternion.identity;
        spout.localPosition = parked;
        stream.gameObject.SetActive(false);
        padLight.SetActive(false);
        cabinet.Reset();
        bench.beaker.ClearContainer();
        SetLevel(0);
        tip.gameObject.SetActive(manager.CurrentExperiment.showSample);
        ringMaterial.SetColor("_BaseColor",original);
    }

    public void SetLevel(float fraction)
    {
        liquid.gameObject.SetActive(fraction > 0);
        liquid.localScale = new Vector3(liquidSize.x, Mathf.Max(.001f, fraction)*liquidSize.y, liquidSize.z);
        liquid.localPosition = new Vector3(0,.007f + liquid.localScale.y,0);
    }

    public void Begin()
    {
        if (manager.CurrentStep != ExperimentManager.Step.Preparation || Current != Phase.Closed) return;
        speaker.PlayOneShot(slideSound, .48f);
        elapsed = 0;
        Current = Phase.Opening;
        bench.caption.text = "1 / 5    MALZEME DOLABI";
        bench.copy.text = "Sağındaki dolap açılıyor. Listendeki ilk malzemeyi bul.";
        bench.action.gameObject.SetActive(false);
        bench.reset.gameObject.SetActive(true);
    }

    public void Fill()
    {
        if (Current != Phase.Docked) return;
        Current = Phase.Filling;
        elapsed = 0;
        bench.action.gameObject.SetActive(false);
        bench.copy.text = Enclosed ? "Kapalı gösterim hazırlanıyor. Gözlem alanını izle." : "Dolum başladı. Kaptaki sıvı seviyesini izle.";
    }

    public void Tick()
    {
        cabinet.Tick();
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
                    cabinet.RequestVessel();
                    bench.ShowShelf();
                    bench.copy.text = "İlk malzemeyi kavra ve soldaki ışıklı tabana dik bırak.";
                }
                break;
            case Phase.Place:
                if (vessel.IsHeld) { dockPending = returnPending = false; break; }
                if (returnPending)
                {
                    returnPending = false;
                    vessel.ReturnHome();
                    bench.copy.text = "Malzeme dolaba döndü. Tabanın ortasına dik olarak bırakmayı dene.";
                }
                if (!dockPending) break;
                dockPending = false;
                cabinet.Dock();
                vessel.MoveTo(dock.position, Quaternion.identity);
                padLight.SetActive(false);
                speaker.PlayOneShot(clickSound,.36f);
                Current = Phase.Docked;
                bench.caption.text = Enclosed ? "2 / 5    KAPALI GÖSTERİM" : "2 / 5    DOLUM   /   " + manager.CurrentExperiment.targetChemical.chemicalName;
                bench.copy.text = Enclosed ? "Hazne yerine oturdu. Sanal sistemi etkinleştir." : "Kap yerine oturdu. Doldur düğmesiyle istasyonu çalıştır.";
                bench.actionLabel.text = Enclosed ? "Etkinleştir" : "Doldur";
                bench.action.gameObject.SetActive(true);
                break;
            case Phase.Filling:
                float move = Mathf.SmoothStep(0,1,elapsed/.42f) - Mathf.SmoothStep(0,1,(elapsed-2.3f)/.45f);
                spout.localPosition = parked + Vector3.back * (.15f * move);
                float level = Mathf.Clamp01((elapsed-.42f)/1.85f);
                bool flowing = level > 0 && level < 1;
                if (!Enclosed && flowing && !stream.gameObject.activeSelf) speaker.PlayOneShot(fillSound,.6f);
                stream.gameObject.SetActive(!Enclosed && flowing);
                SetLevel(Enclosed ? 0 : level*2*InitialFraction);
                if (reaction && flowing) reaction.OnFilling();
                float amount = bench.beaker.Capacity*InitialFraction*level - bench.beaker.CurrentAmount;
                if (amount > 0) bench.beaker.AddChemical(manager.CurrentExperiment.targetChemical,amount);
                if (elapsed < 2.78f) break;
                Current = Phase.Ready;
                if (reaction) reaction.Prime();
                cabinet.RequestTool();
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
            Vector3 d = ReleasePoint - bench.marker.position;
            return Current == Phase.Ready && !bench.beaker.IsEmpty && d.y > -.035f && d.y < .12f &&
                   d.x*d.x + d.z*d.z < .0036f;
        }
    }

    private Vector3 ReleasePoint => tip.IsChildOf(bench.token.transform) ? tip.position : bench.token.transform.position;

    public void RememberTip() => detached = ReleasePoint;

    public void Release(bool accepted)
    {
        bench.token.ReturnHome();
        if (!accepted) return;
        tip.gameObject.SetActive(false);
        cabinet.Lock();
        if (manager.CurrentExperiment.effect is Kind.DryIce or Kind.Copper or Kind.Sugar or Kind.Pressure or Kind.Thermite) bench.token.gameObject.SetActive(false);
        if (reaction) reaction.Play(false,detached);
    }

}
