using UnityEngine;

public class CameraDistanceCull : MonoBehaviour
{
    [System.Serializable]
    public struct LayerDistance
    {
        public string layerName;
        public float cullDistance;
    }
    
    public LayerDistance[] layerDistances;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var camera = GetComponent<Camera>();

        // We must assign to an array and then assign the array to the camera
        var layerCullDistances = new float[32];

        // Declare this outside the loop - we allocate once and reuse
        int layerIndex;
        
        foreach (var layerDistance in layerDistances)
        {
            // Try getting the layer from the name
            layerIndex = LayerMask.NameToLayer(layerDistance.layerName);

            print(layerIndex);

            // If the layer doesn't exist, log a warning and skip it
            if (layerIndex == -1)
            {
                Debug.LogWarning($"Layer '{layerDistance.layerName}' not found.");
                continue;
            }

            // Set the cull distance for this layer
            layerCullDistances[layerIndex] = layerDistance.cullDistance;
        }

        camera.layerCullDistances = layerCullDistances;
    }
}
