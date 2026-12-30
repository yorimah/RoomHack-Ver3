using UnityEngine;

public class CameraEffectController : MonoBehaviour
{
    [SerializeField]
    GameObject actionCamera;

    [SerializeField]
    GameObject hackCamera;

    private void Update()
    {
        if (GameTimer.Instance == null || actionCamera == null || hackCamera == null)
        {
            return;
        }

        bool isHack = GameTimer.Instance.IsHackTime;
        if (actionCamera.activeSelf == isHack)
        {
            actionCamera.SetActive(!isHack);
        }
        if (hackCamera.activeSelf != isHack)
        {
            hackCamera.SetActive(isHack);
        }
    }
}
