
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewExperiment",
    menuName = "ChemLabVR/Experiment Data"
)]
public class ExperimentData : ScriptableObject
{
    [Header("Experiment Information")]
    public string experimentID;
    public string experimentName;
    [TextArea(3, 6)]
    public string description;

    [Header("Scene Settings")]
    public string sceneName;

    [Header("Visual Settings")]
    public Sprite thumbnail;

    [Header("Introduction")]
    [TextArea(2, 5)] public string theory;
    [TextArea(2, 4)] public string safetyWarning;

    [Header("Simulation")]
    public ChemicalData reagent;
    public ChemicalData targetChemical;
    public enum ReactionEffect { None, Bubbles }
    public ReactionEffect effect;
    [TextArea] public string grabInstruction;
    [TextArea] public string releaseInstruction;
    [TextArea] public string observeInstruction;

    [Header("Results")]
    public string equation;
    [TextArea] public string observation;
    [TextArea] public string explanation;

    public bool IsReady =>
        reagent != null && targetChemical != null &&
        !string.IsNullOrWhiteSpace(experimentID) &&
        !string.IsNullOrWhiteSpace(experimentName) &&
        !string.IsNullOrWhiteSpace(theory) &&
        !string.IsNullOrWhiteSpace(safetyWarning) &&
        !string.IsNullOrWhiteSpace(grabInstruction) &&
        !string.IsNullOrWhiteSpace(releaseInstruction) &&
        !string.IsNullOrWhiteSpace(observeInstruction) &&
        !string.IsNullOrWhiteSpace(equation) &&
        !string.IsNullOrWhiteSpace(observation) &&
        !string.IsNullOrWhiteSpace(explanation);
}
