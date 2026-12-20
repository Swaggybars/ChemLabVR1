
using UnityEngine;

public class LiquidContainer : MonoBehaviour
{
    [Header("Chemical Information")]
    [SerializeField] private ChemicalData chemical;

    [Header("Container Capacity")]
    [SerializeField] private float capacity = 500f;

    [Header("Current Amount")]
    [SerializeField] private float currentAmount = 0f;

    public ChemicalData Chemical => chemical;
    public float Capacity => capacity;
    public float CurrentAmount => currentAmount;

    public bool IsEmpty => currentAmount <= 0f;

    public float RemainingCapacity => capacity - currentAmount;

    public bool AddChemical(ChemicalData newChemical, float amount)
    {
        if (newChemical == null || amount <= 0f)
            return false;

        if (!IsEmpty && chemical != newChemical)
        {
            Debug.LogWarning("Farklı kimyasallar doğrudan karıştırılamaz!");
            return false;
        }

        if (amount > RemainingCapacity)
        {
            Debug.LogWarning("Kabın kapasitesi yetersiz!");
            return false;
        }

        chemical = newChemical;
        currentAmount += amount;

        return true;
    }

    public float RemoveChemical(float amount)
    {
        if (amount <= 0f || IsEmpty)
            return 0f;

        float removedAmount = Mathf.Min(amount, currentAmount);

        currentAmount -= removedAmount;

        if (currentAmount <= 0f)
        {
            currentAmount = 0f;
            chemical = null;
        }

        return removedAmount;
    }

    // Only a reaction model may replace a single reagent with a mixed solution.
    internal void SetMixtureVolume(float amount)
    {
        chemical = null;
        currentAmount = Mathf.Clamp(amount,0,capacity);
    }

    public void ClearContainer()
    {
        chemical = null;
        currentAmount = 0f;
    }
}
