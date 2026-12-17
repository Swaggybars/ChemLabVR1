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
        EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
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
                EditorApplication.delayCall += () => EditorApplication.Exit(result);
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
            if (message.Contains("HandAnchor") && message.Contains("NaN"))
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
        var pick=Object.FindAnyObjectByType<ExperimentSelectionManager>();
        if(pick.title.text!="Sodyum ve Su") throw new Exception("selection data");
        pick.enter.onClick.Invoke();
        yield return new WaitForSeconds(.55f);
        Scene("Laboratory Scene");
        if (OVRManager.instance == null || OVRManager.instance.LateControllerUpdate)
            throw new Exception("Laboratory requires regular controller tracking without a late pose write.");
        var lab=Object.FindAnyObjectByType<GuidedBench>();
        var manager=lab.GetComponent<ExperimentManager>();
        int reactions=0;
        manager.ReactionRequested+=_=>reactions++;
        var items = Object.FindObjectsByType<BenchItemReturn>();
        var bench=Drop(items);
        while(bench.MoveNext())yield return bench.Current;
        Debug.Log("DROP PASS");
        var token=lab.token;
        var station=lab.GetComponent<SodiumStation>();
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
        for(int turn=1;turn<=2;turn++)
        {
            CheckGrab(vessel,false);
            CheckGrab(g,false);
            if (!lab.beaker.IsEmpty || station.liquid.gameObject.activeSelf ||
                station.Current != SodiumStation.Phase.Closed) throw new Exception("Empty start");
            lab.action.onClick.Invoke();
            yield return new WaitForSeconds(1.1f);
            if (station.Current != SodiumStation.Phase.Place) throw new Exception("Open cabinet");
            CheckGrab(vessel,true);
            CheckGrab(g,false);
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
                if(station.Current!=SodiumStation.Phase.Place || Vector3.Distance(vessel.transform.position,shelf)>.01f)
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
            if(station.Current!=SodiumStation.Phase.Docked ||
               Vector3.Distance(vessel.transform.position,station.dock.position)>.01f)
                throw new Exception("Dock "+station.Current+" "+vessel.transform.position+" dock "+station.dock.position);
            lab.action.onClick.Invoke();
            yield return new WaitForSeconds(1.2f);
            if (!station.stream.gameObject.activeSelf || lab.beaker.IsEmpty ||
                lab.beaker.CurrentAmount>=lab.beaker.Capacity*.5f) throw new Exception("Fill animation");
            Debug.Log("FILL PASS");
            yield return new WaitForSeconds(2);
            if (station.Current!=SodiumStation.Phase.Ready || !Mathf.Approximately(lab.beaker.CurrentAmount,lab.beaker.Capacity*.5f))
                throw new Exception("Fill level");
            CheckGrab(vessel,false);
            CheckGrab(g,true);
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
            Send(PointerEventType.Move,point);
            yield return new WaitForFixedUpdate();
            Debug.Log("DROPPING "+token.transform.position+" at "+lab.marker.position);
            LetGo(point);
            yield return new WaitForSeconds(.35f);
            if(manager.CurrentStep!=ExperimentManager.Step.Observe || reactions!=turn || !lab.bubbles[0].gameObject.activeSelf)
                throw new Exception("reaction "+manager.CurrentStep+" "+token.transform.position+" "+lab.marker.position);
            if (!station.reaction.Playing || !station.reaction.bead.gameObject.activeSelf) throw new Exception("No bead");
            Debug.Log("BUBBLES PASS");
            yield return new WaitForSeconds(SodiumReaction.Duration);
            lab.action.onClick.Invoke();
            if(manager.CurrentStep!=ExperimentManager.Step.Results)throw new Exception("result");
            lab.copy.ForceMeshUpdate();
            if (lab.copy.isTextOverflowing) throw new Exception("Result text overflow");
            Debug.Log("RESULT PASS");
            yield return null;
            if (turn==1)
            {
                lab.reset.onClick.Invoke();
                yield return new WaitForSeconds(1.72f);
                if (!station.reaction.Playing || reactions!=1 || !station.reaction.glow.enabled)
                    throw new Exception("Ignition replay");
                Debug.Log("FLASH PASS");
                yield return new WaitForSeconds(4.5f);
            }
            lab.action.onClick.Invoke();
            yield return new WaitForSeconds(.35f);
            if(manager.CurrentStep!=ExperimentManager.Step.Introduction || !token.gameObject.activeSelf || Vector3.Distance(token.transform.position,origin)>.01f)
                throw new Exception("reset");
            Debug.Log("REACTION PASS "+turn);
        }
        lab.menu.onClick.Invoke();
        yield return new WaitForSeconds(.4f);
        Scene("ScenarioSelection");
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
