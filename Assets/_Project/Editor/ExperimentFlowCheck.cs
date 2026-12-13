using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Step = ExperimentManager.Step;

internal static class ExperimentFlowCheck
{
    // Exercise the saved preview in isolation, without replacing the open laboratory.
    [MenuItem("ChemLabVR/Tests/Check EXP001")]
    internal static void Run()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/_Project/Scenes/Experiment_Na_Water.unity");
        try
        {
            var preview = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<ExperimentPreview>(true)).Single();
            var manager = preview.GetComponent<ExperimentManager>();
            var data = manager.CurrentExperiment;
            Check(data != null && data.IsReady && data.experimentID == "EXP001", "EXP001");
            Check(data.reagent.chemicalID == "CHEM001" && data.targetChemical.chemicalID == "CHEM002", "Chemicals");

            var serialized = new SerializedObject(preview);
            foreach (var field in new[] { "panel", "startButton", "advanceButton", "advanceLabel" })
                Check(serialized.FindProperty(field).objectReferenceValue != null, field);
            var button = (Button)serialized.FindProperty("advanceButton").objectReferenceValue;
            Check(button.onClick.GetPersistentTarget(0) == preview &&
                  button.onClick.GetPersistentMethodName(0) == nameof(preview.Advance), "Advance button");
            // Preview scenes do not run MonoBehaviour lifecycle callbacks in Edit Mode.
            preview.Bind();
            Check(!button.interactable, "Initial button state");

            var source = data.reagent;
            var target = data.targetChemical;
            int reactions = 0;
            manager.ReactionRequested += selected =>
            {
                Check(selected == data && manager.CurrentStep == Step.Observe, "Reaction timing");
                reactions++;
            };

            Check(!manager.TrySelectExperiment(null) && !manager.TryGrab(source), "Before start");
            manager.StartExperiment();
            manager.CompleteExperiment();
            Check(manager.CurrentStep == Step.Grab && !manager.TrySelectExperiment(data), "Early completion");
            Check(!manager.TryGrab(null) && !manager.TryGrab(target), "Wrong grab");
            Check(!manager.TryRelease(source, target), "Release without grab");
            Check(manager.TryGrab(source) && !manager.TryGrab(source), "Grab once");
            Check(!manager.TryRelease(target, source) && manager.CurrentStep == Step.Release, "Wrong item");
            Check(!manager.TryRelease(source, null) && manager.CurrentStep == Step.Grab, "Missed container");
            Check(manager.TryGrab(source) && !manager.TryRelease(source, source), "Wrong target");
            Check(reactions == 0 && manager.CurrentStep == Step.Grab, "Unexpected reaction");
            manager.TryGrab(source);
            manager.ResetExperiment();
            Check(!manager.TryRelease(source, target), "Reset during grab");

            for (int run = 1; run <= 2; run++)
            {
                manager.StartExperiment();
                Check(button.interactable, "Preview enabled");
                preview.Advance();
                Check(manager.CurrentStep == Step.Release, "Preview grab");
                preview.Advance();
                Check(!manager.TryRelease(source, target) && reactions == run, "Duplicate release");
                preview.Advance();
                Check(!button.interactable && manager.CurrentState == ExperimentManager.ExperimentState.Completed, "Results");
                manager.ResetExperiment();
                Check(manager.CurrentStep == Step.Introduction, "Reset after results");
            }
            preview.Unbind();
            Debug.Log("EXP001 flow checks passed.");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static void Check(bool passed, string check)
    {
        if (!passed)
            throw new InvalidOperationException("EXP001 check failed: " + check);
    }
}
