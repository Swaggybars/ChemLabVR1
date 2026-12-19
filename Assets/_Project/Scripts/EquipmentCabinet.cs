using System;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using TMPro;
using UnityEngine;

// Two physical bays are shared by all shelves. The catalogue belongs to the lab.
[Serializable]
public sealed class EquipmentCabinet
{
    [Serializable]
    public class Item
    {
        public string id, label;
        public BenchItemReturn body;
        public Vector3 offset;
        public float displayScale = 1;
        [NonSerialized] public bool returning;
    }

    public Item[] stock;
    public TMP_Text leftLabel, rightLabel;
    public GameObject toolStand;
    public int Shelf { get; private set; }
    public int ShelfCount => (stock.Length + 1) / 2;
    public bool Holding => Array.Exists(stock, x => x.body && x.body.IsHeld);
    public string Status => $"RAF {Shelf+1}/{ShelfCount}    {leftLabel.text}   /   {rightLabel.text}";
    private BenchItemReturn vessel, tool;
    private bool docked;
    private Item expected;
    private Action<string> message;

    public void Initialize(Transform cabinet, GuidedBench view, ExperimentData data)
    {
        var container = Array.Find(stock, x => x.id == data.vesselId);
        var source = Array.Find(stock, x => x.id == data.toolId);
        if (container == null || source == null || container == source)
            throw new InvalidOperationException("Eksik dolap bağlantısı: " + data.experimentID);
        vessel = container.body;
        tool = source.body;
        view.beaker = vessel.GetComponent<LiquidContainer>();
        view.token = tool;
        message = text => view.copy.text = text;
        for (int i=0; i<stock.Length; i++)
        {
            var entry = stock[i];
            var body = entry.body;
            // Restored tube prefabs originally lived under a disabled rack.
            if (!body.transform.parent.gameObject.activeInHierarchy)
                body.transform.SetParent(view.transform, true);
            if (entry.displayScale > 0) body.transform.localScale *= entry.displayScale;
            body.gameObject.SetActive(true);
            Vector3 slot = new Vector3(i%2 == 0 ? -.111f : .092f, .041f, -.015f);
            body.SetHome(cabinet.TransformPoint(slot + entry.offset), body.transform.rotation);
            if (body == vessel || body == tool) continue;
            body.GetComponent<Grabbable>().WhenPointerEventRaised += evt =>
            {
                if (evt.Type == PointerEventType.Select)
                    message($"Bu adımda {entry.label} gerekmiyor. Bırakınca rafa dönecek.");
                if (evt.Type == PointerEventType.Unselect || evt.Type == PointerEventType.Cancel)
                    entry.returning = true;
            };
        }
        Reset();
    }

    public void Tick()
    {
        foreach (var item in stock)
        {
            if (!item.returning || item.body.IsHeld) continue;
            item.returning = false;
            item.body.ReturnHome();
            if (expected != null) message($"Sıradaki malzeme: {expected.label}. Gerekirse diğer rafa geç.");
        }
    }

    public void Reset()
    {
        Shelf = 0;
        docked = false;
        expected = null;
        foreach (var item in stock)
        {
            item.returning = false;
            item.body.ReturnHome();
        }
        Show();
    }

    public void RequestVessel() { expected = Array.Find(stock, x => x.body == vessel); Show(); }
    public void Dock() { docked = true; Lock(); }
    public void RequestTool() { expected = Array.Find(stock, x => x.body == tool); Show(); }
    public void Lock() { expected = null; Show(); }

    public void Next()
    {
        if (Holding || expected == null) return;
        Shelf = (Shelf+1) % ShelfCount;
        Show();
    }

    private void Show()
    {
        int start = Shelf*2;
        leftLabel.text = stock[start].label;
        rightLabel.text = start+1 < stock.Length ? stock[start+1].label : "";
        toolStand.SetActive(start+1 < stock.Length && stock[start+1].body == tool);
        for (int i=0; i<stock.Length; i++)
        {
            var body = stock[i].body;
            bool placed = docked && body == vessel;
            bool visible = i/2 == Shelf || placed;
            body.gameObject.SetActive(visible);
            bool allow = visible && !placed && expected != null && (body != tool || expected.body == tool);
            foreach (var hand in body.GetComponentsInChildren<HandGrabInteractable>(true)) hand.enabled = allow;
            foreach (var controller in body.GetComponentsInChildren<GrabInteractable>(true)) controller.enabled = allow;
        }
    }
}
