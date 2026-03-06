using UnityEngine;

public class Curve : MonoBehaviour
{
    public AnimationCurve colorCurve = null;
    public AnimationCurve islandCurve = null;
    [SerializeField, Range(0, 1)] 
    private float val = 0;

    [ContextMenu("Log")]

    private void Log()
    {
        Debug.Log(islandCurve.Evaluate(val));
    }
}
