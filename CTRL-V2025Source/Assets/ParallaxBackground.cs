using UnityEngine;
using Unity.Cinemachine;

public class ParallaxCinemachine : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layerTransform;
        public float parallaxFactor = 0.5f; // 0 = far, 1 = near
    }

    public ParallaxLayer[] layers;

    private Vector3 previousCameraPos;
    private bool initialized = false;

    void OnEnable()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
    }

    void OnDisable()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
    }

    void OnCameraUpdated(CinemachineBrain brain)
    {
        // brain.OutputCamera is the active camera after the virtual camera has updated
        UnityEngine.Camera cam = brain.OutputCamera;

        if (!initialized)
        {
            previousCameraPos = cam.transform.position;
            initialized = true;
            return;
        }

        Vector3 camPos = cam.transform.position;
        Vector3 delta = camPos - previousCameraPos;

        // Apply parallax movement
        foreach (var layer in layers)
        {
            if (layer.layerTransform != null)
                layer.layerTransform.position += delta * layer.parallaxFactor;
        }

        previousCameraPos = camPos;
    }
}