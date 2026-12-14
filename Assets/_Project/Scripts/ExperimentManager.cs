using System;
using UnityEngine;

[DisallowMultipleComponent]
public class ExperimentManager : MonoBehaviour
{
    public enum ExperimentState { NotStarted, Running, Completed }
    public enum Step { Introduction, Grab, Release, Observe, Results }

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

    public void StartExperiment()
    {
        if (CurrentStep != Step.Introduction)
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
            SetStep(Step.Results);
    }

    public void ResetExperiment() => SetStep(Step.Introduction);

    private void SetStep(Step next)
    {
        CurrentStep = next;
        Changed?.Invoke();
    }
}
