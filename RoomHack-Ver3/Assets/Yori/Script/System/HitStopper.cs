
using System.Collections;
using UnityEngine;

public class HitStopper : MonoBehaviour
{
    public static HitStopper Instance { get; private set; }
    // Prefab/Scene 側の CinemachineVirtualCamera 参照を壊さないため維持（CinemachineCamera へ移行時に更新）
#pragma warning disable CS0618
    [SerializeField, Header("cinemachine")]
    private Unity.Cinemachine.CinemachineVirtualCamera mainCamera;
#pragma warning restore CS0618
    private Unity.Cinemachine.CinemachineImpulseSource cinemachineImpulse;
    private Coroutine hitStopCoroutine;
    private bool isHitStopping = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (mainCamera != null)
        {
            cinemachineImpulse = mainCamera.GetComponent<Unity.Cinemachine.CinemachineImpulseSource>();
        }
    }

    private void OnDestroy()
    {
        if (isHitStopping && GameTimer.Instance != null)
        {
            RestoreTimeScale();
        }
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void StopTime(float duration)
    {
        if (duration <= 0f)
        {
            return;
        }
        if (hitStopCoroutine != null)
        {
            StopCoroutine(hitStopCoroutine);
        }
        hitStopCoroutine = StartCoroutine(HitStopCoroutine(duration));
    }

    private IEnumerator HitStopCoroutine(float duration)
    {
        isHitStopping = true;
        GameTimer.Instance.SetCustomTimeScale(0);
        yield return new WaitForSecondsRealtime(duration);
        RestoreTimeScale();
        hitStopCoroutine = null;
    }

    private void RestoreTimeScale()
    {
        isHitStopping = false;
        if (GameTimer.Instance.IsHackTime)
        {
            GameTimer.Instance.SetHackModeTimeScale();
        }
        else
        {
            GameTimer.Instance.SetActionModeTimeScale();
        }
    }
}
