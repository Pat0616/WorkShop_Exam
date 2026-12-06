using UnityEngine;
using Cinemachine;

public class CameraScaleOffset : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public CinemachineVirtualCamera virtualCamera;

    [Header("Base Settings")]
    public float basePlayerScale = 0.2f;

    // Base offset
    public Vector3 baseOffset = new Vector3(5f, -10f, 0f);

    private CinemachineTransposer transposer;

    void Start()
    {
        transposer = virtualCamera.GetCinemachineComponent<CinemachineTransposer>();

        if (transposer == null)
        {
            Debug.LogError("Cinemachine Transposer not found!");
            return;
        }

        UpdateCameraOffset();
    }

    void Update()
    {
        UpdateCameraOffset();
    }

    void UpdateCameraOffset()
    {
        float currentScale = player.localScale.x;

        float scaleMultiplier = currentScale / basePlayerScale;

        transposer.m_FollowOffset = baseOffset * scaleMultiplier;
    }
}