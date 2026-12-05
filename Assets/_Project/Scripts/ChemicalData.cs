
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewChemical",
    menuName = "ChemLabVR/Chemical Data"
)]
public class ChemicalData : ScriptableObject
{
    public enum PhysicalState
    {
        Solid,
        Liquid,
        Gas
    }

    [Header("Chemical Information")]
    public string chemicalID;
    public string chemicalName;
    public string chemicalFormula;

    [TextArea(3, 6)]
    public string description;

    [Header("Physical Properties")]
    public PhysicalState physicalState;
    public Color displayColor = Color.white;

    [Header("Simulation Safety")]
    [TextArea(2, 4)]
    public string simulationWarning;
}
