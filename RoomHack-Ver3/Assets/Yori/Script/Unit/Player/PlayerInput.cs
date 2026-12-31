using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public interface IPlayerInput
{
    public Vector2 _moveInputValue { get; }

    public event Action ChangeState;

    public bool isClick { get; }
    public bool isReload { get; }
    public Vector2 MoveValue()
    {
        return _moveInputValue;
    }

    public bool GetOnClick()
    {
        return isClick;
    }

    public bool GetOnReload()
    {
        return isReload;
    }
}
public class PlayerInput : IPlayerInput, IDisposable
{
    private GameInputs gameInput;
    private CancellationTokenSource cts;
    private bool isDisposed = false;

    public Vector2 _moveInputValue { get; private set; }

    public event Action ChangeState = delegate { };

    public bool isClick { get; private set; }
    public bool isReload { get; private set; }
    public PlayerInput()
    {
        cts = new CancellationTokenSource();
        gameInput = new GameInputs();
        // Actionイベント登録
        // Move
        gameInput.Player.Move.started += OnMove;
        gameInput.Player.Move.performed += OnMove;
        gameInput.Player.Move.canceled += OnMove;

        // Click
        gameInput.Player.Click.started += OnClick;
        gameInput.Player.Click.canceled += OffClick;

        // Reload
        gameInput.Player.Reload.started += OnReload;
        gameInput.Player.Reload.canceled += ReleseReload;
        gameInput.Enable();
        _ = Updata(cts.Token);
    }
    private void OnMove(InputAction.CallbackContext context)
    {
        // Moveアクションの入力取得
        _moveInputValue = context.ReadValue<Vector2>();
    }

    private void OnReload(InputAction.CallbackContext context)
    {
        isReload = true;
    }
    private void ReleseReload(InputAction.CallbackContext context)
    {
        isReload = false;
    }
    private void OnClick(InputAction.CallbackContext context)
    {
        if (GameTimer.Instance != null && GameTimer.Instance.playTime != 0)
        {
            isClick = true;
        }
    }

    private void OffClick(InputAction.CallbackContext context)
    {
        isClick = false;
    }

    private async UniTaskVoid Updata(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    ChangeState?.Invoke();
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }
        isDisposed = true;
        ChangeState = null;
        cts?.Cancel();
        cts?.Dispose();
        cts = null;

        if (gameInput != null)
        {
            gameInput.Player.Move.started -= OnMove;
            gameInput.Player.Move.performed -= OnMove;
            gameInput.Player.Move.canceled -= OnMove;
            gameInput.Player.Click.started -= OnClick;
            gameInput.Player.Click.canceled -= OffClick;
            gameInput.Player.Reload.started -= OnReload;
            gameInput.Player.Reload.canceled -= ReleseReload;
            gameInput.Disable();
            gameInput.Dispose();
            gameInput = null;
        }
    }

    public void OnDestroy()
    {
        Dispose();
    }
}
