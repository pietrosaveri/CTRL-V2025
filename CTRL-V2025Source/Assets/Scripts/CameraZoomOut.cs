using GameSettings;
using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraZoomOut : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float zoomOutSize = 8f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float returnSpeed = 20f;

    private CinemachineCamera cam;
    private float restingSize;
    private float targetSize;

    private enum ZoomState { Idle, Zooming, Returning }
    private ZoomState state = ZoomState.Idle;

    void Awake()
    {
        cam = GetComponent<CinemachineCamera>();
        restingSize = cam.Lens.OrthographicSize;
        targetSize = restingSize;
    }

    void Update()
    {
        bool holdingZoom = Input.GetKey(KeyBindingsManager.Instance.GetKey(PlayerAction.ShowMap));
        bool cancelZoom = AnyOtherInput();

        // ─────────────────────────────
        // STATE MACHINE
        // ─────────────────────────────
        switch (state)
        {
            case ZoomState.Idle:
                if (holdingZoom && !cancelZoom)
                    state = ZoomState.Zooming;
                break;

            case ZoomState.Zooming:
                if (!holdingZoom || cancelZoom)
                    state = ZoomState.Returning;
                break;

            case ZoomState.Returning:
                if (Mathf.Abs(cam.Lens.OrthographicSize - restingSize) < 0.01f)
                    state = ZoomState.Idle;
                break;
        }

        // ─────────────────────────────
        // TARGET SIZE
        // ─────────────────────────────
        targetSize = (state == ZoomState.Zooming) ? zoomOutSize : restingSize;

        // ─────────────────────────────
        // APPLY ZOOM
        // ─────────────────────────────
        float speed = (state == ZoomState.Zooming) ? zoomSpeed : returnSpeed;
        cam.Lens.OrthographicSize = Mathf.MoveTowards(
            cam.Lens.OrthographicSize,
            targetSize,
            speed * Time.deltaTime
        );
    }

    private bool AnyOtherInput()
    {
        // Cancel zoom if any movement or jump happens
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        bool moving = Mathf.Abs(horizontal) > 0.01f || Mathf.Abs(vertical) > 0.01f;
        bool jumping = Input.GetButton("Jump");

        return moving || jumping;
    }
}
