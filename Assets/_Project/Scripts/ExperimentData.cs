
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

    [Header("Visual Settings")]
    public Sprite thumbnail;

    [Header("Introduction")]
    [TextArea(2, 5)] public string theory;
    [TextArea(2, 4)] public string safetyWarning;

    [Header("Simulation")]
    public ChemicalData reagent;
    public ChemicalData targetChemical;
    public enum ReactionEffect { None, Bubbles, SodiumWater, Neutralisation, Peroxide, DryIce, Copper, Sugar, Pressure, Thermite }
    public ReactionEffect effect;
    public ChemicalData.Hazard additionalHazards;
    public string hazardSummary;
    [TextArea] public string storageNote;
    public bool Enclosed => effect is ReactionEffect.Copper or ReactionEffect.Sugar or ReactionEffect.Thermite;
    [Header("Guided session")]
    public string vesselId;
    public string toolId, toolLabel;
    public bool showSample;
    public string materials;
    public Question prediction;
    public Question assessment;

    [System.Serializable]
    public class Question
    {
        public string prompt;
        public string[] choices;
        public int correct;
        public string feedback;
        public bool IsValid => !string.IsNullOrWhiteSpace(prompt) && choices?.Length == 3 &&
            System.Array.TrueForAll(choices, s => !string.IsNullOrWhiteSpace(s)) &&
            correct >= 0 && correct < choices.Length && !string.IsNullOrWhiteSpace(feedback);
    }

    [Header("Instructions")]
    [TextArea] public string grabInstruction;
    [TextArea] public string releaseInstruction;
    [TextArea] public string observeInstruction;

    [Header("Results")]
    public string equation;
    [TextArea] public string energyNote;
    [TextArea] public string observation;
    [TextArea] public string explanation;

    public bool IsReady =>
        !string.IsNullOrWhiteSpace(vesselId) && !string.IsNullOrWhiteSpace(toolId) &&
        !string.IsNullOrWhiteSpace(materials) && prediction?.IsValid == true && assessment?.IsValid == true &&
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
