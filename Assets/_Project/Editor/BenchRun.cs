using System;
using System.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Oculus.Interaction;
using Object = UnityEngine.Object;

public static class BenchRun
{
    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Run this check in Unity batch mode.");
        ExperimentFlowCheck.Run();
        for (int i=0;i<9;i++)
        for (int j=0;j<9;j++)
        {
            var a = (ChemicalData.Hazard)(1<<i);
            var b = (ChemicalData.Hazard)(1<<j);
            if (StorageGuide.Intersection(a,b) != StorageGuide.Intersection(b,a))
                throw new Exception("Asymmetric storage matrix");
        }
        if (StorageGuide.Intersection(ChemicalData.Hazard.Corrosive,ChemicalData.Hazard.Corrosive)!='+' ||
            StorageGuide.Intersection(ChemicalData.Hazard.Flammable,ChemicalData.Hazard.Irritant)!='!' ||
            StorageGuide.Intersection(ChemicalData.Hazard.Flammable,ChemicalData.Hazard.Oxidizer)!='-' ||
            StorageGuide.Intersection(ChemicalData.Hazard.None,ChemicalData.Hazard.Health)!='?')
            throw new Exception("Storage matrix");
        Debug.Log("MATRIX PASS");
        var slow = PeroxideEffect.Model(5,false);
        var fast = PeroxideEffect.Model(5,true);
        if (slow.fraction>=fast.fraction || slow.temperature>=fast.temperature ||
            PeroxideEffect.Model(0,true).fraction!=0 ||
            Mathf.Abs(PeroxideEffect.Model(2000000,true).fraction-PeroxideEffect.Model(2000000,false).fraction)>.0001f)
            throw new Exception("Catalyst changed final yield");
        Debug.Log("KINETICS PASS");
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
        // This batch run injects synthetic controller and grab events without an XR runtime.
        var xr = UnityEngine.XR.Management.XRGeneralSettings.Instance;
        if (xr) {
            SessionState.SetBool("BenchXR", xr.InitManagerOnStart);
            xr.InitManagerOnStart = false;
        }
        SessionState.SetBool("BenchRun", true);
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Init()
    {
        if(!Application.isBatchMode) return;
        EditorApplication.playModeStateChanged += state =>
        {
            int result = SessionState.GetInt("BenchExit",-1);
            if (state == PlayModeStateChange.EnteredEditMode && result >= 0)
            {
                var xr = UnityEngine.XR.Management.XRGeneralSettings.Instance;
                if (xr) xr.InitManagerOnStart = SessionState.GetBool("BenchXR", true);
                EditorApplication.delayCall += () => EditorApplication.Exit(result);
            }
        };
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Play()
    {
        if (!Application.isBatchMode || !SessionState.GetBool("BenchRun",false)) return;
        SessionState.SetBool("BenchRun",false);
        var run = new GameObject("Batch Check").AddComponent<SceneLoader>();
        Object.DontDestroyOnLoad(run.gameObject);
        run.StartCoroutine(Guard(Test()));
    }

    static IEnumerator Guard(IEnumerator test)
    {
        int result = 0;
        void CheckTracking(string message, string stack, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Assert || type == LogType.Error ||
                message.StartsWith("The character with Unicode value") ||
                (message.Contains("HandAnchor") && message.Contains("NaN")))
                result = 1;
        }
        Application.logMessageReceived += CheckTracking;
        while(true)
        {
            try { if (!test.MoveNext()) break; }
            catch(Exception ex) { Debug.LogException(ex);result=1;break; }
            yield return test.Current;
        }
        Application.logMessageReceived -= CheckTracking;
        Debug.Log("LAB E2E RESULT "+result);
        SessionState.SetInt("BenchExit",result);
        EditorApplication.ExitPlaymode();
    }

    static void Scene(string name)
    {
        string actual=SceneManager.GetActiveScene().name;
        if(actual!=name) throw new Exception("Expected "+name+" got "+actual);
        if (name == "MainMenu" || name == "ScenarioSelection")
        {
            var driver = Camera.main.GetComponent<UnityEngine.SpatialTracking.TrackedPoseDriver>();
            if (!driver || driver.trackingType != UnityEngine.SpatialTracking.TrackedPoseDriver.TrackingType.RotationOnly)
                throw new Exception("Menu translation is not locked: " + name);
        }
        Debug.Log("SCENE PASS "+name);
    }

    internal static IEnumerator Test()
    {
        yield return new WaitForSeconds(.35f);
        Scene("MainMenu");
        var ui = Object.FindAnyObjectByType<GazeMenu>();
        var face = ui.GetComponent<Canvas>().worldCamera.transform;
        var launch = GameObject.Find("Deneyleri keşfet").GetComponentInParent<Button>().transform;
        var hand = face.position + new Vector3(.21f,-.23f,.28f);
        var ray = new Ray(hand, launch.position-hand);
        ui.TestPointer(ray,true,1);
        ui.TestPointer(ray,true,0);
        ui.TestPointer(new Ray(hand, Vector3.down),true,1);
        yield return null;
        Scene("MainMenu");
        ui.TestPointer(ray,true,0);
        ui.TestPointer(ray,true,1);
        yield return new WaitForSeconds(.35f);
        Scene("ScenarioSelection");
        ui = Object.FindAnyObjectByType<GazeMenu>();
        hand = ui.GetComponent<Canvas>().worldCamera.transform.position + new Vector3(-.21f,-.23f,.28f);
        ray = new Ray(hand, GameObject.Find("Ana menü").transform.position-hand);
        ui.TestPointer(ray,false,0);
        ui.TestPointer(ray,false,1);
        yield return new WaitForSeconds(.35f);
        Scene("MainMenu");
        GameObject.Find("Deneyleri keşfet").GetComponent<Button>().onClick.Invoke();
        yield return new WaitForSeconds(.35f);
        int failures=0;
        // Preserve pointer ordering while speeding up only the editor's simulated clock.
        if (Array.Exists(Environment.GetCommandLineArgs(), a=>a=="-benchFast")) Time.timeScale=2f;
        foreach (int scenario in new[]{4,5,6,7,8,3,2,1})
        {
            var run = RunScenario(scenario);
            bool failed=false;
            while (true)
            {
                try { if (!run.MoveNext()) break; }
                catch (Exception e)
                {
                    Debug.LogError($"EXP00{scenario} FAILED {e}");
                    failed=true;
                    failures++;
                    break;
                }
                yield return run.Current;
            }
            if (!failed) Debug.Log($"EXP00{scenario} PASS");
            else
            {
                SceneManager.LoadScene("ScenarioSelection");
                yield return new WaitForSeconds(.6f);
            }
        }
        Time.timeScale=1;
        if (failures!=0) throw new Exception("Failed scenarios: "+failures);
    }

    static IEnumerator RunScenario(int scenario)
    {
        bool acid = scenario==2;
        bool peroxide = scenario==3;
        var pick=Object.FindAnyObjectByType<ExperimentSelectionManager>();
        for(int i=1;i<scenario;i++) pick.next.onClick.Invoke();
        string[] titles = { "Sodyum ve Su","Asit ve Baz","Hidrojen Peroksit","Kuru Buz","Bakır ve Nitrik Asit",
                            "Şekerin Karbonlaşması","CO₂ ve Basınç","Termit" };
        if (pick.title.text!=titles[scenario-1]) throw new Exception("selection data: "+pick.title.text);
        pick.enter.onClick.Invoke();
        yield return new WaitForSeconds(.55f);
        Scene("Laboratory Scene");
        if (Object.FindAnyObjectByType<OVRManager>() is not {LateControllerUpdate: false})
            throw new Exception("Laboratory requires regular controller tracking without a late pose write.");
        var lab=Object.FindAnyObjectByType<GuidedBench>();
        var manager=lab.GetComponent<ExperimentManager>();
        var data = manager.CurrentExperiment;
        if(data.experimentID!=$"EXP00{scenario}") throw new Exception("Selection not transferred");
        int reactions=0;
        manager.ReactionRequested+=_=>reactions++;
        var effect = lab.GetComponentInChildren<SodiumReaction>(true);
        var panel = lab.GetComponentInChildren<GazeMenu>(true);
        void SelectOption(int index)
        {
            var hand = panel.transform.position - panel.transform.forward * .8f;
            var ray = new Ray(hand, lab.Choices[index].transform.position-hand);
            panel.TestPointer(ray,true,0);
            panel.TestPointer(ray,true,1);
        }
        var items = Object.FindObjectsByType<BenchItemReturn>();
        if (scenario==1 || scenario==4)
        {
            var bench=Drop(items);
            while(bench.MoveNext())yield return bench.Current;
            Debug.Log("DROP PASS");
        }
        var token=lab.token;
        var station=lab.GetComponent<ExperimentStation>();
        var vessel=lab.beaker.GetComponent<Grabbable>();
        var shelf=vessel.transform.position;
        void Vessel(PointerEventType type, Vector3 point) =>
            vessel.ProcessPointerEvent(new PointerEvent(887,type,new Pose(point,Quaternion.identity)));
        var g=token.GetComponent<Grabbable>();
        var origin=token.transform.position;
        var rot=token.transform.rotation;
        void Send(PointerEventType type,Vector3 pos) => g.ProcessPointerEvent(new PointerEvent(998,type,new Pose(pos,rot)));
        void Pick()
        {
            Send(PointerEventType.Hover,origin);
            Send(PointerEventType.Select,origin);
            if(manager.CurrentStep!=ExperimentManager.Step.Release)throw new Exception("step grab");
        }
        void LetGo(Vector3 point)
        {
            Send(PointerEventType.Unselect,point);
            Send(PointerEventType.Unhover,point);
        }
        void CheckGrab(Grabbable item, bool expected)
        {
            var controller = item.GetComponentInChildren<GrabInteractable>(true);
            var hand = item.GetComponentInChildren<Oculus.Interaction.HandGrab.HandGrabInteractable>(true);
            if (!controller || !hand || controller.isActiveAndEnabled != expected || hand.isActiveAndEnabled != expected)
                throw new Exception("Grab state " + item.name + " controller=" + controller + " hand=" + hand);
        }
        for(int turn=1;turn<=(scenario==1 ? 2 : 1);turn++)
        {
            CheckGrab(vessel,false);
            CheckGrab(g,false);
            if (!lab.beaker.IsEmpty || station.liquid.gameObject.activeSelf ||
                station.Current != ExperimentStation.Phase.Closed) throw new Exception("Empty start");
            lab.action.onClick.Invoke();
            var kitTest = Equip(lab);
            while (kitTest.MoveNext()) yield return kitTest.Current;
            yield return null;
            lab.action.onClick.Invoke();
            if(manager.CurrentStep != ExperimentManager.Step.Prediction) throw new Exception("Prediction");
            yield return null;
            Shot("Prediction",lab);
            SelectOption(scenario==1 && turn==1 ? 0 : data.prediction.correct);
            if(manager.CurrentStep != ExperimentManager.Step.Materials || manager.PredictedCorrectly != (scenario!=1 || turn==2))
                throw new Exception("Materials");
            yield return null;
            Shot("Kit"+scenario,lab);
            lab.action.onClick.Invoke();
            yield return new WaitForSeconds(1.1f);
            if (station.Current != ExperimentStation.Phase.Place) throw new Exception("Open cabinet");
            CheckGrab(vessel,true);
            Shot("ShelfA",lab,true);
            var wrong = station.cabinet.stock[1].body;
            var other = wrong.GetComponent<Grabbable>();
            var home = wrong.transform.position;
            void MoveOther(PointerEventType type, Vector3 at) =>
                other.ProcessPointerEvent(new PointerEvent(617,type,new Pose(at,Quaternion.identity)));
            MoveOther(PointerEventType.Hover,home);
            MoveOther(PointerEventType.Select,home);
            MoveOther(PointerEventType.Move,station.dock.position);
            yield return new WaitForFixedUpdate();
            if (!station.cabinet.Holding || !lab.copy.text.Contains("ERLEN")) throw new Exception("Wrong material");
            MoveOther(PointerEventType.Unselect,station.dock.position);
            MoveOther(PointerEventType.Unhover,station.dock.position);
            yield return new WaitForSeconds(.2f);
            if (station.Current!=ExperimentStation.Phase.Place || Vector3.Distance(home,wrong.transform.position)>.01f)
                throw new Exception("Wrong material return");
            Debug.Log("RETURN PASS");
            yield return null;
            CheckGrab(g,false);
            lab.action.onClick.Invoke();
            CheckGrab(g,false);
            lab.action.onClick.Invoke();
            lab.action.onClick.Invoke();
            if(station.cabinet.Shelf!=0 || !vessel.gameObject.activeSelf) throw new Exception("Shelves");
            Debug.Log("CABINET PASS");
            yield return null;
            if(turn==1)
            {
                Vessel(PointerEventType.Hover,shelf);
                Vessel(PointerEventType.Select,shelf);
                var miss = shelf + Vector3.left * .17f;
                Vessel(PointerEventType.Move,miss);
                yield return new WaitForFixedUpdate();
                Vessel(PointerEventType.Unselect,miss);
                Vessel(PointerEventType.Unhover,miss);
                yield return new WaitForSeconds(.22f);
                if(station.Current!=ExperimentStation.Phase.Place || Vector3.Distance(vessel.transform.position,shelf)>.01f)
                    throw new Exception("Beaker outside dock");
                Debug.Log("MISSED DOCK PASS");
            }
            Vessel(PointerEventType.Hover,shelf);
            Vessel(PointerEventType.Select,shelf);
            var pad=station.dock.position+Vector3.up*.058f;
            Vessel(PointerEventType.Move,pad);
            yield return new WaitForFixedUpdate();
            Vessel(PointerEventType.Unselect,pad);
            Vessel(PointerEventType.Unhover,pad);
            yield return new WaitForSeconds(.2f);
            if(station.Current!=ExperimentStation.Phase.Docked ||
               Vector3.Distance(vessel.transform.position,station.dock.position)>.01f)
                throw new Exception("Dock "+station.Current+" "+vessel.transform.position+" dock "+station.dock.position);
            lab.action.onClick.Invoke();
            yield return new WaitForSeconds(1.2f);
            if (station.stream.gameObject.activeSelf==data.Enclosed || lab.beaker.IsEmpty ||
                lab.beaker.CurrentAmount>=lab.beaker.Capacity*station.InitialFraction) throw new Exception("Fill animation");
            Debug.Log("FILL PASS");
            yield return new WaitForSeconds(2);
            if (station.Current!=ExperimentStation.Phase.Ready || !Mathf.Approximately(lab.beaker.CurrentAmount,lab.beaker.Capacity*station.InitialFraction))
                throw new Exception("Fill level");
            CheckGrab(vessel,false);
            lab.action.onClick.Invoke();
            if (!g.gameObject.activeInHierarchy || !vessel.gameObject.activeInHierarchy) throw new Exception("Shelf 2");
            CheckGrab(g,true);
            yield return null;
            Shot(scenario>=4 ? "Tool"+scenario : peroxide ? "Spatula" : acid ? "Cartridge" : "ShelfB",lab,true);
            Pick();
            Send(PointerEventType.Move,origin);
            yield return null;
            LetGo(origin);
            yield return null;
            yield return null;
            if(manager.CurrentStep!=ExperimentManager.Step.Grab || reactions!=turn-1)throw new Exception("wrong drop");
            if(Vector3.Distance(token.transform.position,origin)>.01f) throw new Exception("Tool did not return");
            yield return new WaitForFixedUpdate();
            Pick();
            var point=lab.marker.position+Vector3.up*.045f-(station.tip.position-token.transform.position);
            if (peroxide)
            {
                Send(PointerEventType.Move,point+Vector3.left*.157f);
                yield return new WaitForFixedUpdate();
                if (station.InTarget) throw new Exception("Control accepted spatula");
            }
            Send(PointerEventType.Move,point);
            yield return new WaitForFixedUpdate();
            Debug.Log("DROPPING "+token.transform.position+" at "+lab.marker.position);
            LetGo(point);
            yield return new WaitForSeconds(.35f);
            if (scenario>=4)
            {
                if(!station.Playing || manager.CurrentStep!=ExperimentManager.Step.Observe || reactions!=1)
                    throw new Exception("Observation did not start");
                lab.action.onClick.Invoke();
                if (manager.CurrentStep!=ExperimentManager.Step.Observe) throw new Exception("Early advance");
                var visual=CheckVisual(lab,station,scenario);
                while(visual.MoveNext()) yield return visual.Current;
                if (station.Playing || !lab.action.interactable) throw new Exception("Observation stuck");
            }
            else if (peroxide)
            {
                var reaction = station.reaction as PeroxideEffect;
                if (!reaction || !reaction.Comparing || !station.Playing || reactions!=1 ||
                    manager.CurrentStep!=ExperimentManager.Step.Observe || !lab.action.interactable ||
                    effect.bead.gameObject.activeSelf || effect.glow.enabled) throw new Exception("Peroxide start");
                yield return new WaitForSeconds(1.3f);
                lab.action.onClick.Invoke();
                if (manager.CurrentStep!=ExperimentManager.Step.Observe || reaction.BubbleCount<15 ||
                    !station.Meter.Visible || station.Meter.Temperature<=25 || reaction.ControlFraction>.001f)
                    throw new Exception("Compared samples");
                var first = station.Meter.OxygenFraction;
                var count = reaction.BubbleCount;
                yield return new WaitForSeconds(.48f);
                if (!reaction.Paused || station.Meter.OxygenFraction!=first || reaction.BubbleCount!=count)
                    throw new Exception("Paused observation changed");
                Shot("OxygenPaused",lab);
                lab.action.onClick.Invoke();
                yield return null;
                if (reaction.Paused) throw new Exception("Resume");
                Debug.Log("OXYGEN PAUSE PASS");
                Debug.Log($"OXYGEN start fraction={first} bubbles={reaction.BubbleCount} temp={station.Meter.Temperature}");
                Shot("MeterOxygen",lab,true);
                Shot("OxygenInfo",lab);
                yield return new WaitForSeconds(5);
                if (station.Meter.OxygenFraction<=first || reaction.BubbleCount==0)
                    throw new Exception("Oxygen evolution");
                Shot("MeterSlow",lab,true);
                yield return new WaitForSeconds(5);
                Debug.Log($"OXYGEN end fraction={station.Meter.OxygenFraction} temp={station.Meter.Temperature}");
                if (station.Playing || reaction.BubbleCount!=0 || station.Meter.OxygenFraction<.9f ||
                    station.Meter.OxygenFraction>=1 || reaction.ControlFraction>.001f ||
                    lab.beaker.CurrentAmount>=lab.beaker.Capacity*.5f || lab.beaker.IsEmpty)
                    throw new Exception("Peroxide end");
                Shot("OxygenComparison",lab);
                Debug.Log("PEROXIDE PASS");
            }
            else if (acid)
            {
                if (manager.CurrentStep!=ExperimentManager.Step.Observe || reactions!=1 || !station.Meter.Visible ||
                    station.Meter.PH>.01f || effect.bead.gameObject.activeSelf || lab.bubbles[0].gameObject.activeSelf)
                    throw new Exception("Acid start");
                for(int dose=1; dose<=6; dose++)
                {
                    lab.action.onClick.Invoke();
                    lab.action.onClick.Invoke();
                    if (!station.Playing || lab.action.interactable) throw new Exception("Dose lock");
                    yield return new WaitForSeconds(1.25f);
                    if (station.Playing || !lab.action.interactable) throw new Exception("Dose not finished");
                    float ph=station.Meter.PH;
                    Debug.Log($"DOSE {dose} pH={ph} temp={station.Meter.Temperature} volume={lab.beaker.CurrentAmount}");
                    if (dose==5 && (Mathf.Abs(ph-7)>.001f || Mathf.Abs(station.Meter.Temperature-31.82f)>.02f ||
                        station.Meter.Indicator.g<.8f || Mathf.Abs(lab.beaker.CurrentAmount-lab.beaker.Capacity*.6f)>.01f))
                        throw new Exception("Equivalence");
                    if (dose==6 && (Mathf.Abs(ph-12.39f)>.01f || station.Meter.Indicator.b<.8f ||
                        Mathf.Abs(station.Meter.Temperature-31.65f)>.02f)) throw new Exception("Excess");
                    Shot("Dose"+dose,lab);
                    Shot("Meter"+dose,lab,true);
                }
                Debug.Log("NEUTRALISATION PASS");
            }
            else
            {
                if(manager.CurrentStep!=ExperimentManager.Step.Observe || reactions!=turn || !lab.bubbles[0].gameObject.activeSelf)
                    throw new Exception("reaction "+manager.CurrentStep+" "+token.transform.position+" "+lab.marker.position);
                if (!station.reaction.Playing || !effect.bead.gameObject.activeSelf) throw new Exception("No bead");
                Debug.Log("BUBBLES PASS");
                yield return new WaitForSeconds(SodiumReaction.Duration);
            }
            lab.action.onClick.Invoke();
            if(manager.CurrentStep!=ExperimentManager.Step.Assessment)throw new Exception("question");
            yield return null;
            Shot("Question",lab);
            SelectOption(scenario==1 && turn==1 ? 2 : data.assessment.correct);
            if(manager.CurrentStep!=ExperimentManager.Step.Feedback || manager.AnsweredCorrectly != (scenario!=1 || turn==2))
                throw new Exception("feedback");
            lab.copy.ForceMeshUpdate();
            if(lab.copy.isTextOverflowing)throw new Exception("Feedback overflow");
            yield return null;
            Shot("Feedback"+turn,lab);
            lab.action.onClick.Invoke();
            if(manager.CurrentStep!=ExperimentManager.Step.Results)throw new Exception("result");
            lab.copy.ForceMeshUpdate();
            if (lab.copy.isTextOverflowing) throw new Exception("Result text overflow");
            Debug.Log("RESULT PASS");
            yield return null;
            if (acid) Shot("AcidResult",lab);
            if (scenario>=4)
            {
                Shot("Result"+scenario,lab);
                if (!station.HasReplay) throw new Exception("Missing replay");
                lab.reset.onClick.Invoke();
                yield return new WaitForSeconds(.6f);
                if (!station.Playing || reactions!=1) throw new Exception("Replay start");
                yield return new WaitForSeconds(scenario==7 ? 14.3f : 10.7f);
                if (station.Playing || reactions!=1 || manager.CurrentStep!=ExperimentManager.Step.Results ||
                    !lab.action.gameObject.activeSelf) throw new Exception("Replay end");
            }
            if (peroxide)
            {
                Shot("PeroxideResult",lab);
                lab.reset.onClick.Invoke();
                yield return new WaitForSeconds(1.2f);
                if (!station.Playing || reactions!=1 || ((PeroxideEffect)station.reaction).BubbleCount==0 ||
                    station.Meter.OxygenFraction>.5f) throw new Exception("Peroxide replay");
                yield return new WaitForSeconds(PeroxideEffect.Duration);
                if (reactions!=1 || manager.CurrentStep!=ExperimentManager.Step.Results || !lab.action.gameObject.activeSelf)
                    throw new Exception("Peroxide replay end");
                Debug.Log("OXYGEN REPLAY PASS");
            }
            if (scenario==1 && turn==1)
            {
                lab.reset.onClick.Invoke();
                yield return new WaitForSeconds(1.72f);
                if (!station.reaction.Playing || reactions!=1 || !effect.glow.enabled)
                    throw new Exception("Ignition replay");
                Debug.Log("FLASH PASS");
                yield return new WaitForSeconds(4.5f);
            }
            lab.action.onClick.Invoke();
            yield return new WaitForSeconds(.35f);
            if(manager.CurrentStep!=ExperimentManager.Step.Introduction || manager.Worn!=0 || manager.Answer!=-1 || manager.Prediction!=-1 || Vector3.Distance(token.transform.position,origin)>.01f)
                throw new Exception("reset");
            if(peroxide && ((PeroxideEffect)station.reaction).Comparing) throw new Exception("Comparison reset");
            if(station.Meter.Visible || !lab.beaker.IsEmpty) throw new Exception("Probe reset");
            Debug.Log("REACTION PASS "+turn);
        }
        lab.action.onClick.Invoke();
        var restart = Equip(lab);
        while (restart.MoveNext()) yield return restart.Current;
        lab.action.onClick.Invoke();
        SelectOption(1);
        lab.action.onClick.Invoke();
        yield return new WaitForSeconds(1);
        if (station.Current!=ExperimentStation.Phase.Place) throw new Exception("Restart preparation");
        lab.action.onClick.Invoke();
        lab.reset.onClick.Invoke();
        if (manager.CurrentStep!=ExperimentManager.Step.Introduction || station.cabinet.Shelf!=0 ||
            station.Current!=ExperimentStation.Phase.Closed || manager.Prediction!=-1 || manager.Worn!=0)
            throw new Exception("Mid-session reset");
        Debug.Log("MID RESET PASS");
        lab.menu.onClick.Invoke();
        yield return new WaitForSeconds(.4f);
        Scene("ScenarioSelection");
    }

    static IEnumerator CheckVisual(GuidedBench lab, ExperimentStation station, int scenario)
    {
        if (station.reaction is PressureEffect pressure)
        {
            for(int i=0;i<3;i++)
            {
                yield return new WaitForSeconds(PressureEffect.Duration+.18f);
                Shot("MeterPressure"+i,lab,true);
                if (pressure.Mode!=i || pressure.Playing || pressure.BalloonVisible!=(i==1) ||
                    (i==0 && pressure.PressureRatio!=1) || (i==1 && pressure.VolumeRatio<=1.4f) ||
                    (i==2 && (pressure.PressureRatio<1.5f || pressure.VolumeRatio!=1))) throw new Exception("Gas model "+i);
                if (i<2) lab.action.onClick.Invoke();
            }
            yield break;
        }
        yield return new WaitForSeconds(2.2f);
        Shot("MeterPhase"+scenario,lab,true);
        Shot("PanelPhase"+scenario,lab);
        switch(station.reaction)
        {
            case DryIceEffect ice when ice.MistCount<=0 || ice.SolidFraction>=1: throw new Exception("Dry ice");
            case CopperEffect copper when !copper.HoodClosed || copper.GasIntensity<=0: throw new Exception("Hood");
            case SugarEffect sugar when !sugar.Enclosed: throw new Exception("Enclosure");
            case ThermiteEffect screen when !screen.MonitorVisible || screen.HeatFraction<=0: throw new Exception("Monitor");
        }
        yield return new WaitForSeconds(5.1f);
        Shot("MeterLate"+scenario,lab,true);
        if (scenario==8) Shot("PanelLate8",lab);
        yield return new WaitForSeconds(3);
        switch(station.reaction)
        {
            case DryIceEffect ice when ice.SolidFraction>.01f || station.Meter.Temperature>=25: throw new Exception("Sublimation");
            case CopperEffect copper when copper.GasIntensity>.01f || copper.MetalFraction>.01f ||
                station.Meter.Indicator.b<.8f: throw new Exception("Copper products");
            case SugarEffect sugar when sugar.Expansion<.98f || sugar.Charring<.98f: throw new Exception("Sugar product");
        }
    }

    static IEnumerator Equip(GuidedBench lab)
    {
        var flow = lab.GetComponent<ExperimentManager>();
        var kit = lab.GetComponent<WearableKit>();
        string rule = flow.CurrentExperiment.effect==ExperimentData.ReactionEffect.Thermite ? "UZAKTAN İZLE" : "AYRI DEPOLA";
        if (flow.CurrentStep!=ExperimentManager.Step.Briefing || !lab.copy.text.Contains(rule))
            throw new Exception("Briefing");
        yield return null;
        Shot("Brief"+flow.CurrentExperiment.experimentID,lab);
        lab.reset.onClick.Invoke();
        yield return null;
        Shot("Matrix",lab);
        lab.reset.onClick.Invoke();
        yield return null;
        Shot("Signs",lab);
        lab.reset.onClick.Invoke();
        yield return null;
        Shot("Signs2",lab);
        lab.action.onClick.Invoke();
        if (flow.CurrentStep!=ExperimentManager.Step.Briefing) throw new Exception("Poster return");
        lab.action.onClick.Invoke();
        flow.Choose(0);
        flow.ContinueGuide();
        if (flow.CurrentStep!=ExperimentManager.Step.Safety || lab.action.interactable || flow.Worn!=0)
            throw new Exception("Safety bypass");
        yield return new WaitForSeconds(.25f);
        Shot("Safety",lab);
        Shot("Gear",lab,true);
        for (int i=-1;i<4;i++)
        {
            int idx = Mathf.Max(0,i);
            var item = kit.Items[idx];
            var g = item.GetComponent<Grabbable>();
            if (!g.GetComponentInChildren<GrabInteractable>()?.isActiveAndEnabled ?? true)
                throw new Exception("PPE controller " + idx);
            if (!g.GetComponentInChildren<Oculus.Interaction.HandGrab.HandGrabInteractable>()?.isActiveAndEnabled ?? true)
                throw new Exception("PPE hands " + idx);
            var origin = item.transform.position;
            var target = i<0 ? origin+Vector3.up*.32f : kit.Target(idx);
            void Send(PointerEventType type,Vector3 p) =>
                g.ProcessPointerEvent(new PointerEvent(806,type,new Pose(p,Quaternion.identity)));
            Send(PointerEventType.Hover,origin);
            Send(PointerEventType.Select,origin);
            Send(PointerEventType.Move,target);
            yield return new WaitForFixedUpdate();
            if (!kit.Holding) throw new Exception("PPE not held");
            Send(PointerEventType.Unselect,target);
            Send(PointerEventType.Unhover,target);
            yield return new WaitForSeconds(.12f);
            if (flow.Worn!=(1<<(i+1))-1 || lab.action.interactable!=(i==3))
                throw new Exception("PPE gate " + i + " bits=" + flow.Worn);
        }
        Debug.Log("PPE PASS");
    }

    static void Shot(string name, GuidedBench lab, bool shelf=false)
    {
        Canvas.ForceUpdateCanvases();
        lab.copy.ForceMeshUpdate();
        if (lab.copy.isTextOverflowing) throw new Exception("Text overflow: "+name);
        if (!Array.Exists(Environment.GetCommandLineArgs(), s=>s=="-benchShots")) return;
        var cam = new GameObject("Snapshot").AddComponent<Camera>();
        cam.enabled = false;
        cam.nearClipPlane=.02f;
        cam.transform.position = new Vector3(-1.68f,1.623f,6.04f);
        cam.transform.LookAt(shelf ? new Vector3(name=="Gear" ? -1.68f : name.StartsWith("Meter") ? -1.86f : -1.54f, name=="Gear" ? 1.29f : 1.13f,6.425f) : lab.heading.transform.parent.position);
        cam.fieldOfView=name.StartsWith("Meter") ? 44 : shelf ? 68 : 44;
        var rt=new RenderTexture(900,550,24);
        var previous=RenderTexture.active;
        var frame=new Texture2D(900,550,TextureFormat.RGB24,false);
        try
        {
            cam.targetTexture=rt;
            cam.Render();
            RenderTexture.active=rt;
            frame.ReadPixels(new Rect(0,0,900,550),0,0);
            frame.Apply();
            System.IO.File.WriteAllBytes("Library/Guide"+name+".png",frame.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active=previous;
            cam.targetTexture=null;
            Object.Destroy(rt);
            Object.Destroy(frame);
            Object.Destroy(cam.gameObject);
        }
    }

    static IEnumerator Drop(BenchItemReturn[] items)
    {
        yield return null;
        yield return new WaitForFixedUpdate();
        if(items.Length != 2) throw new Exception("count "+items.Length);
        var eye = GameObject.Find("CenterEyeAnchor");
        Debug.Log("EYE "+eye.transform.position+" "+eye.transform.forward);
        foreach(var item in items)
        {
            var rb = item.GetComponent<Rigidbody>();
            var g = item.GetComponent<Grabbable>();
            var col = item.GetComponent<Collider>();
            Debug.Log("ITEM "+item.name+" pos="+rb.position.ToString("F4")+" collider="+col.bounds.ToString("F4")+" size="+item.transform.lossyScale+" rot="+item.transform.eulerAngles);
            int count = 0;
            item.Returned += () => count++;
            var home = rb.position;
            var rot = rb.rotation;
            void Send(PointerEventType type,Vector3 pos) => g.ProcessPointerEvent(new PointerEvent(345,type,new Pose(pos,rot)));
            Send(PointerEventType.Hover,home);
            Send(PointerEventType.Select,home);
            var away = new Vector3(home.x,home.y,5.75f);
            Send(PointerEventType.Move,away);
            yield return new WaitForSeconds(0.55f);
            if(count != 0 || !item.IsHeld || rb.position.z > 6) throw new Exception("hold "+item.name+" "+rb.position);
            Send(PointerEventType.Unselect,away);
            Send(PointerEventType.Unhover,away);
            rb.isKinematic = true;
            rb.position = away;
            yield return new WaitForSeconds(0.6f);
            if(count!=1 || Vector3.Distance(home,rb.position)>0.01f || Vector3.Distance(home,item.transform.position)>.01f) throw new Exception("suspended "+item.name+" "+item.transform.position);
            rb.position = home + Vector3.up * 0.02f;
            yield return new WaitForSeconds(0.55f);
            if(count!=1) throw new Exception("on bench");
            rb.position = home + Vector3.down * 0.34f;
            yield return new WaitForSeconds(0.12f);
            if(count!=2) throw new Exception("below");
            rb.position = away;
            rb.isKinematic = false;
            yield return new WaitForSeconds(0.65f);
            if(count!=3 || Vector3.Distance(home,rb.position)>0.01f || Vector3.Distance(home,item.transform.position)>.01f)
                throw new Exception("fall "+item.name+" "+item.transform.position+" expected "+home);
            Debug.Log("PASS "+item.name);
        }
    }
}
