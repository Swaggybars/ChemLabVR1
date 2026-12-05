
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
}
