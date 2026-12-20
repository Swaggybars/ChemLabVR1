using Oculus.Interaction;
using UnityEngine;
using static LabProps;

public sealed class WearableKit : MonoBehaviour
{
    public readonly BenchItemReturn[] Items = new BenchItemReturn[4];
    readonly Vector3[] home = new Vector3[4];
    readonly Transform[] worn = new Transform[4];
    readonly bool[] pending = new bool[4], accepted = new bool[4];
    readonly string[] instructions = { "Gözlüğü yüzünün önüne", "Önlüğü göğsüne", "Sol eldiveni sol bileğine", "Sağ eldiveni sağ bileğine" };
    public bool Holding => System.Array.Exists(Items, item => item && item.IsHeld);
    GuidedBench lab;
    ExperimentManager flow;
    OVRCameraRig rig;
    Transform rack, eye;
    LabProps palette;
    // Keep Meta's animated finger joints. Only change the hand material while equipped.
    readonly System.Collections.Generic.Dictionary<SkinnedMeshRenderer,Material[]> originals = new();
    HandVisual[] hands;
    int lastWorn = -1;

    void GloveMaterials(int mask)
    {
        if (mask == lastWorn) return;
        lastWorn = mask;
        foreach (var pair in originals)
            if (pair.Key) pair.Key.sharedMaterials = pair.Value;
        originals.Clear();
        if ((mask & 12)==0) return;
        hands ??= FindObjectsByType<HandVisual>(FindObjectsInactive.Include);
        foreach (var visual in hands)
        {
            if (!visual || visual.Hand == null) continue;
            int bit = visual.Hand.Handedness == Oculus.Interaction.Input.Handedness.Left ? 4 : 8;
            if ((mask & bit)==0) continue;
            foreach (var mesh in visual.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (!mesh || originals.ContainsKey(mesh)) continue;
                originals.Add(mesh,mesh.sharedMaterials);
                mesh.sharedMaterial = palette.Blue;
            }
        }
    }

    void OnDestroy() => GloveMaterials(0);

    public void Initialize(GuidedBench bench, ExperimentManager manager, LabProps props)
    {
        lab = bench;
        flow = manager;
        palette = props;
        rig = FindAnyObjectByType<OVRCameraRig>();
        eye = rig.centerEyeAnchor;
        rack = Group(transform, "Koruyucu donanım", new Vector3(-1.68f,1.24f,6.36f));
        Part(rack,props.Navy,Vector3.zero,new(.725f,.03f,.18f));
        Part(rack,props.Mint,new(0,.012f,-.09f),new(.72f,.004f,.003f));
        Part(rack,props.Navy,new(0,-.003f,-.105f),new(.725f,.04f,.01f)).localRotation = Quaternion.Euler(44,0,0);
        for (int i=0; i<Items.Length; i++)
        {
            int index = i;
            var item = Items[i] = Instantiate(bench.token, transform);
            item.name = ExperimentManager.Protection[i];
            item.gameObject.SetActive(true);
            item.enabled = false;
            HideModel(item.transform);
            item.transform.localScale = Vector3.one;
            var box = item.GetComponent<BoxCollider>();
            box.center = Vector3.zero;
            box.size = i==0 ? new(.17f,.073f,.126f) : new(.125f,.15f,.065f);
            var pos = new Vector3((i-1.5f)*.177f,i==0 ? .081f : .096f,0);
            home[i] = rack.TransformPoint(pos);
            item.SetHome(home[i], Quaternion.identity);
            if (i==0)
            {
                Part(rack,props.Steel,new(pos.x,.032f,0),new(.036f,.018f,.036f),PrimitiveType.Cylinder);
                Part(rack,props.Mint,new(pos.x,.051f,0),new(.114f,.006f,.07f));
            }
            var label = Label(rack,lab.copy,new(pos.x,.004f,-.112f),item.name,.17f,.029f);
            label.transform.parent.localRotation = Quaternion.Euler(44,0,0);
            var model = Group(item.transform, "Model",Vector3.zero);
            if (i==1) MakeCoat(model);
            else
            {
                var asset = Resources.Load<GameObject>(i==0 ? "LabKit/safety-goggles" : "LabKit/human-hand");
                var obj = Instantiate(asset,model,false);
                var renderers = obj.GetComponentsInChildren<Renderer>();
                var bounds = renderers[0].bounds;
                foreach(var r in renderers)
                {
                    bounds.Encapsulate(r.bounds);
                    var mats = r.sharedMaterials;
                    for (int j=0; j<mats.Length; j++)
                        mats[j] = i==0 ? (j>0 || r.name.Contains("lens") || r.name.Contains("glass") ? props.Mint : props.Steel) : props.Blue;
                    r.sharedMaterials = mats;
                }
                obj.transform.position -= bounds.center - model.position;
                model.localScale = Vector3.one * (.16f / Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z));
                if (i==0) model.localRotation = Quaternion.Euler(-27,180,0);
                if (i==3) model.localScale = Vector3.Scale(model.localScale,new Vector3(-1,1,1));
                if (i>=2)
                {
                    Part(model,props.Blue,new(0,-.082f,0),new(.085f,.047f,.064f),PrimitiveType.Cylinder);
                    Part(model,props.Mint,new(0,-.126f,0),new(.096f,.007f,.075f),PrimitiveType.Cylinder);
                }
            }
            if (i<2)
            {
                worn[i] = Instantiate(model, i==0 ? eye : transform,false);
                if (i==0)
                {
                    // Keep the frame behind the near plane, with an unobstructed first-person view.
                    worn[i].localPosition = new Vector3(0,0,-.02f);
                    foreach(var r in worn[i].GetComponentsInChildren<Renderer>())
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                }
                else worn[i].localScale = new Vector3(3.5f,4.4f,4f);
            }
            else
            {
                var wrist = i==2 ? rig.leftHandAnchor : rig.rightHandAnchor;
                worn[i] = Group(wrist,item.name,new(0,0,-.045f));
                Part(worn[i],props.Blue,Vector3.zero,new(.087f,.036f,.073f),PrimitiveType.Cylinder).localRotation = Quaternion.Euler(90,0,0);
                Part(worn[i],props.Mint,new(0,0,-.03f),new(.09f,.005f,.077f),PrimitiveType.Cylinder).localRotation = Quaternion.Euler(90,0,0);
            }
            worn[i].gameObject.SetActive(false);
            item.GetComponent<Grabbable>().WhenPointerEventRaised += evt => Grab(index,evt);
            item.gameObject.SetActive(false);
        }
        rack.gameObject.SetActive(false);
    }

    void MakeCoat(Transform root)
    {
        Part(root,palette.White,Vector3.zero,new(.096f,.15f,.039f));
        foreach(int side in new[]{-1,1})
        {
            Part(root,palette.White,new(side*.059f,.019f,0),new(.033f,.066f,.04f),PrimitiveType.Capsule).localRotation = Quaternion.Euler(0,0,side*12);
            Part(root,palette.Steel,new(side*.013f,.053f,-.021f),new(.016f,.055f,.004f)).localRotation = Quaternion.Euler(0,0,-side*24);
            Part(root,palette.Steel,new(side*.028f,-.034f,-.021f),new(.029f,.028f,.003f));
        }
        for (int i=0;i<4;i++) Part(root,palette.Navy,new(0,.019f-i*.021f,-.021f),Vector3.one*.006f,PrimitiveType.Sphere);
        Part(root,palette.Mint,new(.031f,.023f,-.022f),new(.022f,.011f,.002f));
    }

    public Vector3 Target(int i) => i switch {
        0 => eye.position + eye.forward*.105f,
        1 => eye.position + Vector3.down*.32f,
        2 => rig.leftHandAnchor.position,
        _ => rig.rightHandAnchor.position
    };

    void Grab(int i, PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select) pending[i] = false;
        if (Items[i].IsHeld || (evt.Type != PointerEventType.Unselect && evt.Type != PointerEventType.Cancel)) return;
        var p = Items[i].transform.position;
        var target = Target(i);
        accepted[i] = evt.Type == PointerEventType.Unselect && Vector3.Distance(p,home[i]) > .075f &&
            Vector3.Distance(p,target) < (i==0 ? .21f : i==1 ? .24f : .15f);
        pending[i] = true;
    }

    void LateUpdate()
    {
        if (!eye) return;
        if (worn[1].gameObject.activeSelf)
        {
            var yaw = Quaternion.Euler(0,eye.eulerAngles.y+180,0);
            worn[1].SetPositionAndRotation(eye.position+Vector3.down*.53f+yaw*Vector3.forward*.13f,yaw);
        }
        for (int i=0;i<Items.Length;i++)
        {
            if (!pending[i] || Items[i].IsHeld) continue;
            pending[i] = false;
            Items[i].ReturnHome();
            if (accepted[i]) flow.Wear(i);
            else lab.copy.text = instructions[i]+" yaklaştırıp bırak. Malzeme rafa döndü.";
        }
    }

    public void Refresh()
    {
        GloveMaterials(flow.Worn);
        bool safety = flow.CurrentStep == ExperimentManager.Step.Safety;
        rack.gameObject.SetActive(safety && !flow.Protected);
        string missing = "";
        for (int i=0;i<Items.Length;i++)
        {
            bool on = (flow.Worn & (1<<i)) != 0;
            Items[i].gameObject.SetActive(safety && !on);
            worn[i].gameObject.SetActive(on);
            if (!safety) pending[i] = false;
            if (!on) missing += (missing.Length==0 ? "" : " • ")+Items[i].name;
        }
        if (!safety) return;
        lab.caption.text = flow.Protected ? "KORUYUCU EKİPMAN   /   4 TAMAM" : missing;
        lab.copy.text = flow.Protected ? "Tüm ekipmanlar takıldı. Tahminini yapmak için devam et." :
            "Raftan tutup ilgili yere yaklaştır ve bırak. Gözlük yüzüne, önlük göğsüne, eldivenler kendi bileklerine gelecek.";
    }
}
