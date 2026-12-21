using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform target;
    
    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position;
        }
    }
}
