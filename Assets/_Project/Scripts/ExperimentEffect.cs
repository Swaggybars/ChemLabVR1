using UnityEngine;

// Visuals are replaceable. Scoring and state transitions stay in ExperimentManager.
public abstract class ExperimentEffect : MonoBehaviour
{
    public abstract ExperimentData.ReactionEffect Kind { get; }
    public bool Playing { get; protected set; }
    public virtual float InitialFraction => .5f;
    public virtual string ReplayLabel => null;
    public virtual string ReplayTitle => null;
    public virtual string ReplayDescription => null;
    public abstract void Initialize();
    public virtual void OnFilling() { }
    public virtual void Prime() { }
    public abstract void Play(bool showAlternative, Vector3? start = null);
    public abstract void Stop();
}
