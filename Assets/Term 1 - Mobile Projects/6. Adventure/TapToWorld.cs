using UnityEngine;
using UnityEngine.Events;

public class TapToWorld : MonoBehaviour
{
    public UnityEvent<Vector3> onTap;

    new private Camera camera;

    void Awake()
    {
        camera = Camera.main;
    }

    public void PerformTap(Vector2 screenPosition)
    {
        if (Physics.Raycast(camera.ScreenPointToRay(screenPosition), out RaycastHit hit))
        {
            onTap.Invoke(hit.point);
        }
    }
}
