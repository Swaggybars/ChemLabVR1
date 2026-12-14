using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class ExperimentSelectionManager : MonoBehaviour
{
    [SerializeField] private ExperimentData[] experiments;
    public TMP_Text title, description, number, reagent, target;
    public Button previous, next, enter;
    public Image illustration;
    private Sprite defaultArt;
    private int index;
    private static ExperimentData pending;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSelection() => pending = null;

    public static ExperimentData TakeSelection()
    {
        var data = pending;
        pending = null;
        return data;
    }

    private void Start()
    {
        experiments = experiments.Where(e => e && e.IsReady).Distinct().ToArray();
        defaultArt = illustration.sprite;
        previous.gameObject.SetActive(experiments.Length > 1);
        next.gameObject.SetActive(experiments.Length > 1);
        previous.onClick.AddListener(() => Show(index - 1));
        next.onClick.AddListener(() => Show(index + 1));
        enter.onClick.AddListener(Enter);
        Show(0);
    }

    private void Show(int page)
    {
        if (experiments.Length == 0)
        {
            enter.interactable = false;
            title.text = "Hazır deney yok";
            description.text = number.text = reagent.text = target.text = "";
            return;
        }
        index = (page + experiments.Length) % experiments.Length;
        var data = experiments[index];
        title.text = data.experimentName;
        description.text = data.description;
        number.text = $"DENEY   {index + 1:00}   /   {experiments.Length:00}";
        reagent.text = data.reagent.chemicalFormula + "   " + data.reagent.chemicalName;
        target.text = data.targetChemical.chemicalFormula + "   " + data.targetChemical.chemicalName;
        illustration.sprite = data.thumbnail ? data.thumbnail : defaultArt;
    }

    private void Enter()
    {
        enter.interactable = false;
        pending = experiments[index];
        SceneManager.LoadScene("Laboratory Scene");
    }
}
