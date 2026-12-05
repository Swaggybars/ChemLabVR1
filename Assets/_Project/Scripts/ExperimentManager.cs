
using UnityEngine;

public class ExperimentManager : MonoBehaviour
{
    public enum ExperimentState
    {
        NotStarted,
        Running,
        Completed
    }

    [Header("Experiment Information")]
    [SerializeField] private ExperimentData experimentData;

    [Header("Experiment Status")]
    [SerializeField] private ExperimentState currentState =
        ExperimentState.NotStarted;

    public ExperimentData CurrentExperiment => experimentData;
    public ExperimentState CurrentState => currentState;

    public void StartExperiment()
    {
        if (currentState != ExperimentState.NotStarted)
        {
            Debug.LogWarning("Deney zaten başlatılmış!");
            return;
        }

        currentState = ExperimentState.Running;

        Debug.Log(
            experimentData != null
                ? experimentData.experimentName + " deneyi başlatıldı."
                : "Deney başlatıldı."
        );
    }

    public void CompleteExperiment()
    {
        if (currentState != ExperimentState.Running)
        {
            Debug.LogWarning("Çalışan bir deney bulunmuyor!");
            return;
        }

        currentState = ExperimentState.Completed;

        Debug.Log("Deney başarıyla tamamlandı!");
    }

    public void ResetExperiment()
    {
        currentState = ExperimentState.NotStarted;

        Debug.Log("Deney sıfırlandı.");
    }
}
