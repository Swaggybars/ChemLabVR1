using Oculus.Interaction;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Step = ExperimentManager.Step;

[RequireComponent(typeof(ExperimentManager))]
public sealed class GuidedBench : MonoBehaviour
{
    public BenchItemReturn token;
    public LiquidContainer beaker;
    public Transform marker;
    public TMP_Text symbol, heading, copy, caption, actionLabel;
    public Button action, reset, menu;
    public Transform[] bubbles;

    private ExperimentManager manager;
    private Grabbable grab;
    private BenchItemReturn[] equipment;
    private ExperimentData Data => manager.CurrentExperiment;
    private bool releasePending;
    private ChemicalData releasedInto;
    private float elapsed;

    private void Start()
    {
        manager = GetComponent<ExperimentManager>();
        equipment = GetComponentsInChildren<BenchItemReturn>(true);
        grab = token.GetComponent<Grabbable>();
        if (!Data || !Data.IsReady)
        {
            copy.text = "Deney verisi eksik.";
            action.interactable = false;
            reset.interactable = false;
            return;
        }
        grab.WhenPointerEventRaised += HandleGrab;
        manager.Changed += Refresh;
        action.onClick.AddListener(Advance);
        reset.onClick.AddListener(ResetBench);
        menu.onClick.AddListener(() => UnityEngine.SceneManagement.SceneManager.LoadScene("ScenarioSelection"));
        ResetBench();
    }

    private void OnDestroy()
    {
        if (grab) grab.WhenPointerEventRaised -= HandleGrab;
        if (manager) manager.Changed -= Refresh;
    }

    private void HandleGrab(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select)
        {
            releasePending = false;
            manager.TryGrab(Data.reagent);
        }
        else if (evt.Type == PointerEventType.Unselect && !token.IsHeld)
        {
            // Record the hit before throw velocity moves the token on the next physics step.
            Vector3 delta = token.transform.position - marker.position;
            bool inside = !beaker.IsEmpty && Vector3.Dot(beaker.transform.up, Vector3.up) > .8f &&
                Mathf.Abs(delta.y) < .135f && delta.x * delta.x + delta.z * delta.z < .009f;
            releasedInto = inside ? beaker.Chemical : null;
            releasePending = manager.CurrentStep == Step.Release;
        }
        else if (evt.Type == PointerEventType.Cancel && !token.IsHeld)
        {
            releasePending = false;
            manager.TryRelease(Data.reagent, null);
        }
    }

    private void Update()
    {
        if (!Data || !Data.IsReady) return;
        bool held = false;
        foreach (var item in equipment) held |= item.IsHeld;
        reset.interactable = !held;
        menu.interactable = !held;
        if (manager.CurrentStep == Step.Introduction) action.interactable = !held;

        if (releasePending && !token.IsHeld)
        {
            releasePending = false;
            if (manager.TryRelease(Data.reagent, releasedInto))
            {
                token.gameObject.SetActive(false);
            }
            else
            {
                caption.text = "Hedefin dışında kaldı. Simgeyi yeniden kavra.";
            }
        }

        if (manager.CurrentStep != Step.Observe) return;
        elapsed += Time.deltaTime;
        action.interactable = elapsed >= 2f;
        if (Data.effect != ExperimentData.ReactionEffect.Bubbles) return;
        for (int i = 0; i < bubbles.Length; i++)
        {
            var bubble = bubbles[i];
            float t = Mathf.Repeat(elapsed * .68f + i * .167f, 1f);
            float angle = i * 2.4f + t;
            bubble.position = marker.position + new Vector3(Mathf.Cos(angle)*.033f, t*.17f-.064f, Mathf.Sin(angle)*.033f);
            bubble.localScale = Vector3.one * (.015f * Mathf.Sin(t*Mathf.PI));
            bubble.gameObject.SetActive(elapsed < 5f);
        }
    }

    private void Advance()
    {
        if (manager.CurrentStep == Step.Introduction) manager.StartExperiment();
        else if (manager.CurrentStep == Step.Observe && elapsed >= 2f) manager.CompleteExperiment();
        else if (manager.CurrentStep == Step.Results) ResetBench();
    }

    private void ResetBench()
    {
        foreach (var item in equipment) if (item.IsHeld) return;
        releasePending = false;
        token.gameObject.SetActive(true);
        foreach (var item in equipment) item.ReturnHome();
        if (beaker.Chemical != Data.targetChemical || beaker.IsEmpty)
        {
            beaker.ClearContainer();
            beaker.AddChemical(Data.targetChemical, beaker.Capacity * .5f);
        }
        symbol.text = Data.reagent.chemicalFormula;
        manager.ResetExperiment();
    }

    private void Refresh()
    {
        var step = manager.CurrentStep;
        marker.gameObject.SetActive(step == Step.Release || step == Step.Observe);
        foreach (var bubble in bubbles) bubble.gameObject.SetActive(false);
        action.gameObject.SetActive(step != Step.Grab && step != Step.Release);
        reset.gameObject.SetActive(step != Step.Introduction && step != Step.Results);
        heading.text = Data.experimentName;
        action.interactable = true;
        switch (step)
        {
            case Step.Introduction:
                copy.text = Data.theory + "\n<color=#FFDA95>" + Data.safetyWarning + "</color>";
                caption.text = $"{Data.reagent.chemicalName} ({Data.reagent.chemicalFormula})    +    {Data.targetChemical.chemicalName} ({Data.targetChemical.chemicalFormula})";
                actionLabel.text = "Deneyi başlat";
                break;
            case Step.Grab:
                caption.text = "1 / 3     KAVRAMA";
                copy.text = Data.grabInstruction + "\n" + Data.reagent.description;
                break;
            case Step.Release:
                caption.text = "2 / 3     HEDEF";
                copy.text = Data.releaseInstruction + "\n" + Data.targetChemical.description;
                break;
            case Step.Observe:
                elapsed = 0;
                caption.text = "3 / 3     GÖZLEM";
                copy.text = Data.observeInstruction;
                actionLabel.text = "Sonucu gör";
                action.interactable = false;
                break;
            case Step.Results:
                caption.text = Data.equation;
                copy.text = Data.observation + "\n" + Data.explanation;
                actionLabel.text = "Tekrar dene";
                break;
        }
    }
}
