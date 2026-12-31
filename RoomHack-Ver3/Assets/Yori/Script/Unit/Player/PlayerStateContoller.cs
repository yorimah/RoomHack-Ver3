using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public enum PlayerStateType
{
    Action,
    Hack,
    Die,
    Pause,
    num
}

public class PlayerStateContoller
{
    IPlayerState currentState;
    IPlayerState globalState;
    public PlayerStateType stateType { get; private set; }
    public PlayerStateType previousStateType { get; private set; } = PlayerStateType.Hack;

    private Dictionary<PlayerStateType, IPlayerState> states;

    private CancellationTokenSource cancellationTokenSource;

    public PlayerStateContoller(Rigidbody2D playerRigidBody, IGetGunData gunData, Material material,
        GameObject bulletPre, IGetMoveSpeed getMoveSpeed, GameObject player, IPlayerInput playerInput, IHaveGun haveGun)
    {
        cancellationTokenSource = new CancellationTokenSource();
        states = new Dictionary<PlayerStateType, IPlayerState>()
    {
        { PlayerStateType.Action, new PlayerActionState(playerRigidBody,getMoveSpeed,this,playerInput) },
        { PlayerStateType.Hack, new PlayerHackState(this,playerInput,playerRigidBody) },
        { PlayerStateType.Pause, new PlayerPauseState(this,playerRigidBody) },
        { PlayerStateType.Die, new PlayerDieState() },
    };
        globalState = new PlayerGlobalState(gunData, material, playerInput, player, bulletPre, haveGun, this);
        stateType = PlayerStateType.Pause;
        currentState = states[stateType];
        currentState.Enter();
        globalState.Enter();
        Update();
    }

    private bool isDisposed = false;

    public async void Update()
    {
        var token = cancellationTokenSource.Token;
        while (!isDisposed && !token.IsCancellationRequested)
        {
            try
            {
                await currentState.Execute().AttachExternalCancellation(token);
                await globalState.Execute().AttachExternalCancellation(token);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    public void ChangeState(PlayerStateType type)
    {
        //Debug.Log("ステートを" + type.ToString() + "に変更！");
        if (stateType != PlayerStateType.Pause && stateType != PlayerStateType.Die)
        {
            previousStateType = stateType;
        }
        currentState?.Exit();
        currentState = states[type];
        currentState?.Enter();

        stateType = type;
    }

    public void DieChangeState()
    {
        cancellationTokenSource?.Cancel();
        ChangeState(PlayerStateType.Die);
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }
        isDisposed = true;
        currentState?.Exit();
        (globalState as PlayerGlobalState)?.Dispose();
        cancellationTokenSource?.Cancel();
        cancellationTokenSource?.Dispose();
        cancellationTokenSource = null;
    }
}
