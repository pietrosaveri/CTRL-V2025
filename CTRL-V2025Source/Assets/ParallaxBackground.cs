using UnityEngine;
using Unity.Cinemachine;

public class ParallaxCinemachine : MonoBehaviour
{
    [SerializeField] private Transform start;
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layerTransform;
        public float parallaxFactor = 0.5f; // 0 = far, 1 = near
    }

    public ParallaxLayer[] layers;

    void OnAwake()
    {
        if (start == null)
        {
            start = transform;
        }
    }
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

        // Apply parallax movement
        foreach (var layer in layers)
        {
            
            layer.layerTransform.position = Vector3.Lerp(start.position, cam.transform.position, layer.parallaxFactor);
        }
    }
}