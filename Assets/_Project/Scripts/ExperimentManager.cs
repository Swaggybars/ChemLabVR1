using System;
using UnityEngine;

[DisallowMultipleComponent]
public class ExperimentManager : MonoBehaviour
{
    public enum ExperimentState { NotStarted, Running, Completed }
    public enum Step { Introduction, Briefing, Safety, Prediction, Materials, Preparation, Grab, Release, Observe, Assessment, Feedback, Results }

    public static readonly string[] Protection = { "Gözlük", "Önlük", "Sol eldiven", "Sağ eldiven" };
    public int Worn { get; private set; }
    public bool Protected => Worn == (1 << Protection.Length) - 1;
    public int Prediction { get; private set; } = -1;
    public int Answer { get; private set; } = -1;
    public bool PredictedCorrectly => Prediction == experimentData.prediction.correct;
    public bool AnsweredCorrectly => Answer == experimentData.assessment.correct;
    private bool guided;

    [SerializeField] private ExperimentData experimentData;

    public event Action Changed;
    public event Action<ExperimentData> ReactionRequested;

    public ExperimentData CurrentExperiment => experimentData;

    private void Awake()
    {
        var selection = ExperimentSelectionManager.TakeSelection();
        if (selection != null) TrySelectExperiment(selection);
    }
    public Step CurrentStep { get; private set; } = Step.Introduction;
    public ExperimentState CurrentState => CurrentStep switch
    {
        Step.Introduction => ExperimentState.NotStarted,
        Step.Results => ExperimentState.Completed,
        _ => ExperimentState.Running
    };

    public bool TrySelectExperiment(ExperimentData data)
    {
        if (CurrentState == ExperimentState.Running || data == null || !data.IsReady)
            return false;

        experimentData = data;
        ResetExperiment();
        return true;
    }

    public void BeginGuided()
    {
        if (CurrentStep != Step.Introduction || !experimentData || !experimentData.IsReady) return;
        guided = true;
        SetStep(Step.Briefing);
    }

    internal void Wear(int index)
    {
        if (CurrentStep != Step.Safety || index < 0 || index >= Protection.Length || (Worn & (1<<index)) != 0) return;
        Worn |= 1 << index;
        Changed?.Invoke();
    }

    public void Choose(int index)
    {
        if (index < 0 || index >= 3) return;
        switch (CurrentStep)
        {
            case Step.Prediction:
                Prediction = index;
                SetStep(Step.Materials);
                break;
            case Step.Assessment:
                Answer = index;
                SetStep(Step.Feedback);
                break;
        }
    }

    public void ContinueGuide()
    {
        if (CurrentStep == Step.Briefing) SetStep(Step.Safety);
        else if (CurrentStep == Step.Safety && Protected) SetStep(Step.Prediction);
        else if (CurrentStep == Step.Materials) SetStep(Step.Preparation);
        else if (CurrentStep == Step.Feedback) SetStep(Step.Results);
    }

    // The isolated desktop preview can still exercise the reaction directly.
    public void StartExperiment()
    {
        if (CurrentStep != (guided ? Step.Preparation : Step.Introduction))
            return;

        if (experimentData == null || !experimentData.IsReady)
        {
            Debug.LogWarning("Deney verisi eksik. ExperimentData alanlarını kontrol edin.", this);
            return;
        }

        SetStep(Step.Grab);
    }

    public bool TryGrab(ChemicalData chemical)
    {
        if (CurrentStep != Step.Grab || chemical == null || chemical != experimentData.reagent)
            return false;

        SetStep(Step.Release);
        return true;
    }

    // A null target represents a drop outside a container or into an empty one.
    public bool TryRelease(ChemicalData chemical, ChemicalData target)
    {
        if (CurrentStep != Step.Release || chemical == null || chemical != experimentData.reagent)
            return false;

        if (target == null || target != experimentData.targetChemical)
        {
            SetStep(Step.Grab);
            return false;
        }

        SetStep(Step.Observe);
        if (CurrentStep == Step.Observe)
            ReactionRequested?.Invoke(experimentData);
        return true;
    }

    public void CompleteExperiment()
    {
        if (CurrentStep == Step.Observe)
            SetStep(guided ? Step.Assessment : Step.Results);
    }

    public void ResetExperiment()
    {
        guided = false;
        Worn = 0;
        Prediction = Answer = -1;
        SetStep(Step.Introduction);
    }

    private void SetStep(Step next)
    {
        CurrentStep = next;
        Changed?.Invoke();
    }
}
