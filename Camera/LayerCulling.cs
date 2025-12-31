using UnityEngine;

public class LayerCulling : MonoBehaviour
{
    void Start()
    {
        Camera cam = GetComponent<Camera>();
        float[] distances = new float[32];

        distances[8] = 30f;

        distances[9] = 100f;

        distances[10] = 150f;

        cam.layerCullDistances = distances;

        cam.layerCullSpherical = true;
    }    
}
