using UnityEngine;

public class CanvasCameraChanger : MonoBehaviour
{
    [SerializeField, Header("要アタッチ")]
    Camera actionCamera;

    [SerializeField, Header("要アタッチ")]
    Camera hackCamera;

    Canvas hackCanvas;

    private void Start()
    {
        hackCanvas = GetComponent<Canvas>();
    }

    private void Update()
    {
        if (GameTimer.Instance == null || hackCanvas == null)
        {
            return;
        }

        Camera targetCamera = GameTimer.Instance.IsHackTime ? hackCamera : actionCamera;
        if (hackCanvas.worldCamera != targetCamera)
        {
            hackCanvas.worldCamera = targetCamera;
        }
    }

}
