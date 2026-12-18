using UnityEngine;
using UnityEngine.Events;

public class Comparer : MonoBehaviour
{
    public enum Comparison
    {
        Less,
        LessOrEqual,
        Equal,
        GreaterOrEqual,
        Greater
    }

    [Tooltip("The value used on the right side of the comparison")]
    [SerializeField] private float threshold;
    [Tooltip("The type of comparison to perform")]
    [SerializeField] private Comparison comparison;
    [Tooltip("Event invoked with the result of the comparison")]
    public UnityEvent<bool> onCompare;

    public void Compare(float value)
    {
        bool result = false;
        switch (comparison)
        {
            case Comparison.Less:
                result = value < threshold;
                break;
            case Comparison.LessOrEqual:
                result = value <= threshold;
                break;
            case Comparison.Equal:
                result = value == threshold;
                break;
            case Comparison.GreaterOrEqual:
                result = value >= threshold;
                break;
            case Comparison.Greater:
                result = value > threshold;
                break;
        }
        onCompare.Invoke(result);
    }

    public void Compare(int value)
    {
        // We must cast this to a float manually or we will recursively call this function endlessly
        Compare((float)value);
    }
}
