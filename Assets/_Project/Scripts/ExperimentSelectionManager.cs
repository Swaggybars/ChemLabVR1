
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ExperimentSelectionManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button experimentButtonPrefab;
    [SerializeField] private RectTransform buttonContainer;

    [Header("Experiment List")]
    [SerializeField] private ExperimentData[] experiments;

    private void Start()
    {
        GenerateExperimentButtons();
    }

    private void GenerateExperimentButtons()
    {
        if (experimentButtonPrefab == null || buttonContainer == null)
        {
            Debug.LogError("Buton prefabı veya container atanmamış!");
            return;
        }

        int visibleCount = 0;
        for (int i = 0; i < experiments.Length; i++)
        {
            ExperimentData experiment = experiments[i];

            if (experiment == null || !experiment.IsReady)
                continue;

            Button newButton = Instantiate(
                experimentButtonPrefab,
                buttonContainer
            );

            RectTransform buttonRect =
                newButton.GetComponent<RectTransform>();

            buttonRect.anchoredPosition =
                new Vector2(0, -visibleCount * 170f);
            visibleCount++;

            TMP_Text buttonText =
                newButton.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
                buttonText.text = experiment.experimentName;

            newButton.onClick.AddListener(() =>
            {
                if (string.IsNullOrEmpty(experiment.sceneName))
                {
                    Debug.LogError("Deney sahnesinin adı boş!");
                    return;
                }

                SceneManager.LoadScene(experiment.sceneName);
            });
        }
    }
}
