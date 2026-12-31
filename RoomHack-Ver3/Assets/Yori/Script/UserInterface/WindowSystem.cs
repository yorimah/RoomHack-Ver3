using Cysharp.Threading.Tasks;
using UnityEngine;
public enum WindowState
{
    Closing,
    Closed,
    Opening,
    Opened,
    Maximized,
}
public class WindowSystem : MonoBehaviour
{
    protected float waitSeconds = 0.01f;

    public WindowState State { get; private set; } = WindowState.Closed;

    [SerializeField]
    protected RectTransform windowRect;

    Vector2 prevSize;
    Vector2 prevPos;

    [SerializeField, Header("windowSize")]
    private Vector2 setWindowSize;

    public void InitWindow(RectTransform _windowRect)
    {
        windowRect = _windowRect;
    }
    public async UniTask Open()
    {
        if (State != WindowState.Closed || windowRect == null) return;

        State = WindowState.Opening;
        bool completed = await PlayOpenAnim();
        if (!completed) return;
        OnOpened();
        State = WindowState.Opened;
    }
    protected virtual void OnOpened()
    {
        // デフォルト：何もしない
    }
    public async UniTask Close()
    {
        if (State != WindowState.Opened && State != WindowState.Maximized) return;

        State = WindowState.Closing;
        bool completed = await PlayCloseAnim();
        if (!completed) return;
        OnClosed();
        if (windowRect != null)
        {
            windowRect.localPosition = Vector3.zero;
        }
        State = WindowState.Closed;
    }
    protected virtual void OnClosed()
    {
        // デフォルト
    }

    public async UniTask Minimize()
    {
        if (State != WindowState.Opened) return;
        State = WindowState.Closing;
        bool completed = await PlayCloseAnim();
        if (!completed) return;
        State = WindowState.Closed;
    }

    public async UniTask ToggleMaximize()
    {
        if (windowRect == null) return;
        if (State == WindowState.Maximized)
        {
            Restore();
            State = WindowState.Opened;
        }
        else if (State == WindowState.Opened)
        {
            SaveCurrent();
            State = WindowState.Opening;
            bool completed = await PlayMaximizeAnim();
            if (!completed) return;
            State = WindowState.Maximized;
        }
    }

    void SaveCurrent()
    {
        prevSize = windowRect.sizeDelta;
        prevPos = windowRect.localPosition;
    }

    void Restore()
    {
        windowRect.sizeDelta = prevSize;
        windowRect.localPosition = prevPos;
    }

    private const int AnimSteps = 10;

    private Vector2 GetMaximizeTargetSize()
    {
        if (windowRect != null && windowRect.parent is RectTransform parentRect
            && parentRect.rect.width > 0f && parentRect.rect.height > 0f)
        {
            return parentRect.rect.size;
        }
        Canvas canvas = windowRect != null ? windowRect.GetComponentInParent<Canvas>() : null;
        float scaleFactor = (canvas != null && canvas.scaleFactor > 0f) ? canvas.scaleFactor : 1f;
        return new Vector2(Screen.width, Screen.height) / scaleFactor;
    }

    async UniTask<bool> PlayOpenAnim()
    {
        if (windowRect == null || setWindowSize.x <= 0f || setWindowSize.y <= 0f)
        {
            if (windowRect != null) windowRect.sizeDelta = setWindowSize;
            return windowRect != null;
        }
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            float startWidth = windowRect.sizeDelta.x;
            float startHeight = Mathf.Max(10f, windowRect.sizeDelta.y);
            windowRect.sizeDelta = new Vector2(startWidth, startHeight);

            for (int i = 1; i <= AnimSteps; i++)
            {
                float t = i / (float)AnimSteps;
                float w = Mathf.Lerp(startWidth, setWindowSize.x, t);
                windowRect.sizeDelta = new Vector2(w, startHeight);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            for (int i = 1; i <= AnimSteps; i++)
            {
                float t = i / (float)AnimSteps;
                float h = Mathf.Lerp(startHeight, setWindowSize.y, t);
                windowRect.sizeDelta = new Vector2(setWindowSize.x, h);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            windowRect.sizeDelta = setWindowSize;
            return true;
        }
        catch (System.OperationCanceledException)
        {
            return false;
        }
    }
    async UniTask<bool> PlayCloseAnim()
    {
        if (windowRect == null) return false;
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            float startWidth = windowRect.sizeDelta.x;
            float startHeight = windowRect.sizeDelta.y;

            for (int i = 1; i <= AnimSteps; i++)
            {
                float t = i / (float)AnimSteps;
                float h = Mathf.Lerp(startHeight, 0f, t);
                windowRect.sizeDelta = new Vector2(startWidth, Mathf.Max(0f, h));
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            for (int i = 1; i <= AnimSteps; i++)
            {
                float t = i / (float)AnimSteps;
                float w = Mathf.Lerp(startWidth, 0f, t);
                windowRect.sizeDelta = new Vector2(Mathf.Max(0f, w), 0f);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            windowRect.sizeDelta = Vector2.zero;
            return true;
        }
        catch (System.OperationCanceledException)
        {
            return false;
        }
    }
    async UniTask<bool> PlayMaximizeAnim()
    {
        if (windowRect == null || Screen.width <= 0 || Screen.height <= 0) return false;
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            Vector2 targetSize = GetMaximizeTargetSize();
            float startWidth = windowRect.sizeDelta.x;
            float startHeight = windowRect.sizeDelta.y;
            windowRect.localPosition = Vector3.zero;

            for (int i = 1; i <= AnimSteps; i++)
            {
                float t = i / (float)AnimSteps;
                float w = Mathf.Lerp(startWidth, targetSize.x, t);
                windowRect.sizeDelta = new Vector2(w, startHeight);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            for (int i = 1; i <= AnimSteps; i++)
            {
                float t = i / (float)AnimSteps;
                float h = Mathf.Lerp(startHeight, targetSize.y, t);
                windowRect.sizeDelta = new Vector2(targetSize.x, h);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            windowRect.sizeDelta = targetSize;
            return true;
        }
        catch (System.OperationCanceledException)
        {
            return false;
        }
    }
}

