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

    static IEnumerator Test()
    {
        yield return new WaitForSeconds(.35f);
        Scene("MainMenu");
        var ui = Object.FindAnyObjectByType<GazeMenu>();
        var face = ui.GetComponent<Canvas>().worldCamera.transform;
        var driver = face.GetComponent<UnityEngine.SpatialTracking.TrackedPoseDriver>();
        driver.enabled = false;
        var launch = GameObject.Find("Deneyleri keşfet").GetComponentInParent<Button>().transform;
        float deadline = Time.realtimeSinceStartup + 6f;
        while (launch && face && Time.realtimeSinceStartup < deadline)
        {
            face.LookAt(launch);
            yield return null;
        }
        yield return new WaitForSeconds(.35f);
        Scene("ScenarioSelection");
        GameObject.Find("Ana menü").GetComponent<Button>().onClick.Invoke();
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
        for(int turn=1;turn<=2;turn++)
        {
            lab.action.onClick.Invoke();
            Pick();
            Send(PointerEventType.Move,origin);
            yield return null;
            LetGo(origin);
            yield return null;
            yield return null;
            if(manager.CurrentStep!=ExperimentManager.Step.Grab || reactions!=turn-1)throw new Exception("wrong drop");
            token.ReturnHome();
            yield return new WaitForFixedUpdate();
            Pick();
            var point=lab.marker.position+Vector3.up*.07f;
            Send(PointerEventType.Move,point);
            yield return new WaitForFixedUpdate();
            Debug.Log("DROPPING "+token.transform.position+" at "+lab.marker.position);
            LetGo(point);
            yield return new WaitForSeconds(.35f);
            if(manager.CurrentStep!=ExperimentManager.Step.Observe || reactions!=turn || !lab.bubbles[0].gameObject.activeSelf)
                throw new Exception("reaction "+manager.CurrentStep+" "+token.transform.position+" "+lab.marker.position);
            yield return new WaitForSeconds(2f);
            lab.action.onClick.Invoke();
            if(manager.CurrentStep!=ExperimentManager.Step.Results)throw new Exception("result");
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
        if(items.Length != 6) throw new Exception("count");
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
