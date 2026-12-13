using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Step = ExperimentManager.Step;

/// <summary>Desktop preview only. Simulates input without a headset or a physical target.</summary>
[RequireComponent(typeof(ExperimentManager))]
public sealed class ExperimentPreview : MonoBehaviour
{
    [SerializeField] private TMP_Text panel;
    [SerializeField] private Button startButton;
    [SerializeField] private Button advanceButton;
    [SerializeField] private TMP_Text advanceLabel;
    private ExperimentManager manager;

    private void OnEnable() => Bind();
    private void OnDisable() => Unbind();

    public void Bind()
    {
        Unbind();
        manager = GetComponent<ExperimentManager>();
        manager.Changed += Refresh;
        Refresh();
    }

    public void Unbind()
    {
        if (manager != null)
            manager.Changed -= Refresh;
        manager = null;
    }

    public void Advance()
    {
        if (manager == null)
            return;

        var data = manager.CurrentExperiment;
        switch (manager.CurrentStep)
        {
            case Step.Grab:
                manager.TryGrab(data.reagent);
                break;
            case Step.Release:
                manager.TryRelease(data.reagent, data.targetChemical);
                break;
            case Step.Observe:
                manager.CompleteExperiment();
                break;
        }
    }

    private void Refresh()
    {
        var data = manager.CurrentExperiment;
        var step = manager.CurrentStep;
        bool ready = data != null && data.IsReady;
        startButton.interactable = ready && step == Step.Introduction;
        advanceButton.interactable = ready && manager.CurrentState == ExperimentManager.ExperimentState.Running;
        if (!ready)
        {
            panel.text = "Deney verisi eksik.";
            return;
        }

        advanceLabel.text = step switch
        {
            Step.Grab => "KAVRA (TEST)",
            Step.Release => "BIRAK (TEST)",
            Step.Observe => "SONUCU GÖR",
            Step.Results => "TAMAMLANDI",
            _ => "SONRAKİ ADIM"
        };

        string content = step switch
        {
            Step.Grab => data.grabInstruction,
            Step.Release => data.releaseInstruction,
            Step.Observe => data.observeInstruction + "\n" + data.observation,
            Step.Results => data.equation + "\n" + data.explanation,
            _ => $"{data.theory}\n{data.safetyWarning}\n" +
                 $"{data.reagent.chemicalName} ({data.reagent.chemicalFormula})   +   " +
                 $"{data.targetChemical.chemicalName} ({data.targetChemical.chemicalFormula})"
        };

        panel.text = $"{data.experimentName}  |  Masaüstü önizleme\n\n{content}";
    }
}
