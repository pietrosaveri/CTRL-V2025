using GameSettings;
using UnityEngine;
using Unity.Cinemachine;
using PixelPerfectCamera = UnityEngine.Rendering.Universal.PixelPerfectCamera;

[RequireComponent(typeof(CinemachineCamera))]
public class CameraZoomOut : MonoBehaviour
{
    [Header("Zoom Settings")]
    [SerializeField] private float zoomOutSize = 8f;
    [SerializeField] private float zoomSmoothTime = 0.15f;

    [Header("References")]
    [SerializeField] private PixelPerfectCamera pixelPerfectCamera;

    private CinemachineCamera cam;
    private float restingSize;
    private float pixelPerfectRestingSize;
    private float zoomVelocity;
    private bool pixelPerfectDisabled = false;

    private enum ZoomState { Idle, Zooming, Returning }
    private ZoomState state = ZoomState.Idle;

    void Awake()
    {
        cam = GetComponent<CinemachineCamera>();
        restingSize = cam.Lens.OrthographicSize;

        if (pixelPerfectCamera != null)
            pixelPerfectRestingSize = GetPixelPerfectOrthoSize(restingSize);
        else
            pixelPerfectRestingSize = restingSize;

        if (pixelPerfectCamera == null)
            Debug.LogWarning("PixelPerfectCamera reference not assigned! Zoom will override snapping.");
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
                if (holdingZoom && !cancelZoom) state = ZoomState.Zooming;
                break;

            case ZoomState.Zooming:
                if (!holdingZoom || cancelZoom) state = ZoomState.Returning;
                break;

            case ZoomState.Returning:
                // handled after zoom applied
                break;
        }

        // ─────────────────────────────
        // TARGET SIZE BASED ON PIXEL PERFECT REFERENCE
        // ─────────────────────────────
        float targetSize = (state == ZoomState.Zooming) ? zoomOutSize : pixelPerfectRestingSize;

        cam.Lens.OrthographicSize = Mathf.SmoothDamp(
            cam.Lens.OrthographicSize,
            targetSize,
            ref zoomVelocity,
            zoomSmoothTime
        );

        // ─────────────────────────────
        // PIXEL PERFECT TOGGLE
        // ─────────────────────────────
        if (pixelPerfectCamera != null)
        {
            // Disable when zooming
            if (state == ZoomState.Zooming && !pixelPerfectDisabled)
            {
                pixelPerfectCamera.enabled = false;
                pixelPerfectDisabled = true;
            }

            // Re-enable when fully returned
            if (state == ZoomState.Returning && pixelPerfectDisabled &&
                Mathf.Abs(cam.Lens.OrthographicSize - pixelPerfectRestingSize) < 0.01f &&
                Mathf.Abs(zoomVelocity) < 0.001f)
            {
                cam.Lens.OrthographicSize = pixelPerfectRestingSize; // ensure exact alignment
                pixelPerfectCamera.enabled = true;
                pixelPerfectDisabled = false;
                state = ZoomState.Idle;
            }
        }
    }

    private float GetPixelPerfectOrthoSize(float targetSize)
    {
        if (pixelPerfectCamera == null) return targetSize;

        int ppu = pixelPerfectCamera.assetsPPU;
        float targetPixels = targetSize * 2f * ppu;
        float snappedPixels = Mathf.Round(targetPixels);
        return snappedPixels / (2f * ppu);
    }

    private bool AnyOtherInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        bool moving = Mathf.Abs(horizontal) > 0.01f || Mathf.Abs(vertical) > 0.01f;
        bool jumping = Input.GetButton("Jump");
        return moving || jumping;
    }
}
