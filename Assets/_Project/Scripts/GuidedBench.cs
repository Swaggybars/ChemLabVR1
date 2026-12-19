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
    public Button[] Choices { get; } = new Button[3];
    private readonly TMP_Text[] labels = new TMP_Text[3];
    private ExperimentData Data => manager.CurrentExperiment;
    private bool releasePending;
    private ChemicalData releasedInto;
    private float elapsed;
    private ExperimentStation station;
    private TMP_Text resetLabel;
    private bool replaying;

    private void Start()
    {
        manager = GetComponent<ExperimentManager>();
        if (!Data || !Data.IsReady)
        {
            copy.text = "Deney verisi eksik.";
            action.interactable = false;
            reset.interactable = false;
            return;
        }
        station = GetComponent<ExperimentStation>();
        station.Initialize(this,manager);
        grab = token.GetComponent<Grabbable>();
        grab.WhenPointerEventRaised += HandleGrab;
        // Created before GazeMenu.Start gathers the panel's controller targets.
        for (int i = 0; i < Choices.Length; i++)
        {
            int index = i;
            var button = Choices[i] = Instantiate(reset, reset.transform.parent);
            button.name = "Seçenek " + (i+1);
            var rect = (RectTransform)button.transform;
            rect.sizeDelta = new Vector2(340,80);
            rect.anchoredPosition = new Vector2((i-1)*360, -71);
            labels[i] = button.GetComponentInChildren<TMP_Text>(true);
            labels[i].rectTransform.sizeDelta = new Vector2(320,74);
            button.onClick.AddListener(() => manager.Choose(index));
        }
        resetLabel = reset.GetComponentInChildren<TMP_Text>(true);
        manager.Changed += Refresh;
        action.onClick.AddListener(Advance);
        reset.onClick.AddListener(ResetOrReplay);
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
            station.RememberTip();
            releasedInto = station.InTarget ? beaker.Chemical : null;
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
        station.Tick();
        bool held = station.cabinet.Holding;
        reset.interactable = menu.interactable = !held;
        if (manager.CurrentStep == Step.Preparation || manager.CurrentStep == Step.Grab)
            action.interactable = !held;

        if (releasePending && !token.IsHeld)
        {
            releasePending = false;
            bool accepted = manager.TryRelease(Data.reagent, releasedInto);
            station.Release(accepted);
            if (!accepted) copy.text = "Hedef dışı. Araç dolaba döndü. " + Data.releaseInstruction;
        }

        if (replaying)
        {
            if (!station.reaction.Playing) { replaying = false; Refresh(); }
            return;
        }
        if (manager.CurrentStep != Step.Observe) return;
        elapsed += Time.deltaTime;
        if (station.reaction)
        {
            action.interactable = !station.reaction.Playing;
            if (!string.IsNullOrEmpty(Data.energyNote) && elapsed > 2.7f && caption.text != "5 / 5    ENERJİ")
            {
                caption.text = "5 / 5    ENERJİ";
                copy.text = Data.energyNote;
            }
            return;
        }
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

    public void ShowShelf()
    {
        caption.text = station.cabinet.Status;
        actionLabel.text = "Diğer raf";
        action.gameObject.SetActive(station.cabinet.ShelfCount > 1);
    }

    private void Advance()
    {
        if (station.cabinet.Holding || station.Playing) return;
        switch (manager.CurrentStep)
        {
            case Step.Introduction:
                manager.BeginGuided();
                break;
            case Step.Safety:
            case Step.Feedback:
                manager.ContinueGuide();
                break;
            case Step.Materials:
                manager.ContinueGuide();
                station.Begin();
                break;
            case Step.Preparation when station.Current == ExperimentStation.Phase.Docked:
                station.Fill();
                break;
            case Step.Preparation when station.Current == ExperimentStation.Phase.Place:
            case Step.Grab:
                station.cabinet.Next();
                ShowShelf();
                break;
            case Step.Observe when elapsed >= 2f:
                manager.CompleteExperiment();
                break;
            case Step.Results:
                ResetBench();
                break;
        }
    }

    private void ResetOrReplay()
    {
        if (!station.HasReplay || manager.CurrentStep != Step.Results) { ResetBench(); return; }
        replaying = true;
        caption.text = station.reaction.ReplayTitle;
        copy.text = station.reaction.ReplayDescription;
        action.gameObject.SetActive(false);
        reset.gameObject.SetActive(false);
        station.reaction.Play(true);
    }

    private void ResetBench()
    {
        if (station.cabinet.Holding) return;
        releasePending = replaying = false;
        station.ResetStation();
        manager.ResetExperiment();
    }

    private void ShowChoices(string[] options)
    {
        bool safety = manager.CurrentStep == Step.Safety;
        copy.rectTransform.anchoredPosition = new Vector2(-2,26);
        copy.rectTransform.sizeDelta = new Vector2(1040,92);
        for (int i = 0; i < Choices.Length; i++)
        {
            bool worn = safety && (manager.Worn & (1 << i)) != 0;
            Choices[i].gameObject.SetActive(true);
            Choices[i].interactable = !worn;
            labels[i].text = options[i] + (worn ? "  •  Hazır" : "");
            labels[i].color = worn ? new Color(.32f,.97f,.78f) : Color.white;
        }
    }

    private void Refresh()
    {
        var step = manager.CurrentStep;
        marker.gameObject.SetActive(step == Step.Release);
        foreach (var bubble in bubbles) bubble.gameObject.SetActive(false);
        foreach (var choice in Choices) choice.gameObject.SetActive(false);
        copy.rectTransform.anchoredPosition = new Vector2(-2,-22);
        copy.rectTransform.sizeDelta = new Vector2(1040,182);
        action.gameObject.SetActive(step != Step.Release && step != Step.Prediction &&
                                    step != Step.Assessment && step != Step.Preparation);
        reset.gameObject.SetActive(step != Step.Introduction && (station.HasReplay || step != Step.Results));
        resetLabel.text = station.HasReplay && step == Step.Results ? station.reaction.ReplayLabel : "Sıfırla";
        heading.text = Data.experimentName;
        action.interactable = true;
        switch (step)
        {
            case Step.Introduction:
                copy.text = Data.theory + "\n<color=#FFDA95>" + Data.safetyWarning + "</color>";
                caption.text = $"{Data.reagent.chemicalName} ({Data.reagent.chemicalFormula})    +    {Data.targetChemical.chemicalName} ({Data.targetChemical.chemicalFormula})";
                actionLabel.text = "Güvenlik";
                break;
            case Step.Safety:
                int equipped = 0;
                for (int i = 0; i < Choices.Length; i++)
                    if ((manager.Worn & (1 << i)) != 0) equipped++;
                caption.text = $"GÜVENLİK   /   KORUYUCU EKİPMAN    {equipped} / {Choices.Length}";
                copy.text = manager.Protected ? "Üç ekipman da hazır. Tahminini yapmak için devam et."
                    : "Sanal laboratuvara hazırlanmak için üç ekipmanı da seç.";
                ShowChoices(ExperimentManager.Protection);
                actionLabel.text = "Devam";
                action.interactable = manager.Protected;
                action.gameObject.SetActive(manager.Protected);
                break;
            case Step.Prediction:
                caption.text = "DENEY ÖNCESİ   /   TAHMİN";
                copy.text = Data.prediction.prompt;
                ShowChoices(Data.prediction.choices);
                break;
            case Step.Materials:
                caption.text = "MALZEME LİSTESİ";
                copy.text = Data.materials + "\nMalzemeleri sırayla al. Diğer raf düğmesiyle bölmeler arasında geçiş yap.";
                actionLabel.text = "Dolabı aç";
                break;
            case Step.Preparation:
                break;
            case Step.Grab:
                ShowShelf();
                copy.text = Data.grabInstruction + "\n" + Data.reagent.description;
                break;
            case Step.Release:
                caption.text = "4 / 5    HEDEF";
                copy.text = Data.releaseInstruction + "\n" + Data.targetChemical.description;
                break;
            case Step.Observe:
                elapsed = 0;
                caption.text = "5 / 5    GÖZLEM";
                copy.text = Data.observeInstruction;
                actionLabel.text = "Değerlendirme";
                action.interactable = false;
                break;
            case Step.Assessment:
                caption.text = "DENEY SONRASI   /   DEĞERLENDİRME";
                copy.text = Data.assessment.prompt;
                ShowChoices(Data.assessment.choices);
                break;
            case Step.Feedback:
                caption.text = manager.AnsweredCorrectly ? "DOĞRU YANIT" : "GÖZLEMİ YORUMLAYALIM";
                copy.text = "Tahminin: " + Data.prediction.choices[manager.Prediction] +
                    (manager.PredictedCorrectly ? " (doğru). " : ". ") + Data.prediction.feedback +
                    "\nYanıtın: " + Data.assessment.choices[manager.Answer] + ". " + Data.assessment.feedback;
                actionLabel.text = "Sonucu gör";
                break;
            case Step.Results:
                caption.text = Data.equation;
                copy.text = Data.observation + "\n" + Data.explanation;
                if (!string.IsNullOrEmpty(Data.energyNote)) copy.text += "\n" + Data.energyNote;
                actionLabel.text = "Tekrar dene";
                break;
        }
    }
}
