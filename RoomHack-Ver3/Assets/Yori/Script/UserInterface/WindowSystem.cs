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
            windowRect.sizeDelta += new Vector2(0, 10);
            while (windowRect.rect.width < setWindowSize.x)
            {
                windowRect.sizeDelta += new Vector2(setWindowSize.x / 10f, 0);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            while (windowRect.rect.height < setWindowSize.y)
            {
                windowRect.sizeDelta += new Vector2(0, setWindowSize.y / 10f);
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
        float stepX = Mathf.Max(1f, windowRect.rect.width / 10f);
        float stepY = Mathf.Max(1f, windowRect.rect.height / 10f);
        var token = this.GetCancellationTokenOnDestroy();
        try
        {
            while (windowRect.rect.height > 10)
            {
                windowRect.sizeDelta = new Vector2(windowRect.sizeDelta.x, Mathf.Max(0f, windowRect.sizeDelta.y - stepY));
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            while (windowRect.rect.width > 10)
            {
                windowRect.sizeDelta = new Vector2(Mathf.Max(0f, windowRect.sizeDelta.x - stepX), windowRect.sizeDelta.y);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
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
            windowRect.localPosition = Vector3.zero;
            while (windowRect.rect.width < Screen.width)
            {
                windowRect.sizeDelta += new Vector2(Screen.width / 10f, 0);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            while (windowRect.rect.height < Screen.height)
            {
                windowRect.sizeDelta += new Vector2(0, Screen.height / 10f);
                await UniTask.WaitForSeconds(waitSeconds, ignoreTimeScale: true, cancellationToken: token);
            }
            windowRect.sizeDelta = new Vector2(Screen.width, Screen.height);
            return true;
        }
        catch (System.OperationCanceledException)
        {
            return false;
        }
    }
}

