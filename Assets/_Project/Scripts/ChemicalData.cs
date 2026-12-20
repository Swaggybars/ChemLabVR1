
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

    [System.Flags]
    public enum Hazard
    {
        None = 0, Gas = 1, Corrosive = 2, Flammable = 4, Environment = 8, Irritant = 16,
        Oxidizer = 32, Health = 64, Toxic = 128, Explosive = 256
    }
    public enum Family { Unspecified, Acid, Base, WaterReactive, Water, Peroxide, ManganeseDioxide }
    public Hazard hazards;
    public Family storageFamily;

    [Header("Simulation Safety")]
    [TextArea(2, 4)]
    public string simulationWarning;
}
