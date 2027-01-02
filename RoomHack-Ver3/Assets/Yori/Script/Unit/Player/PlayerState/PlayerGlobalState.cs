using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerGlobalState : IPlayerState
{
    private PlayerShot playerShot;
    PlayerStateContoller playerStateContoller;
    public PlayerGlobalState(IGetGunData gunData, Material material, IPlayerInput playerInput,
        GameObject player, GameObject bulletPre, IHaveGun haveGun, PlayerStateContoller _playerStateContoller)
    {
        playerShot = new PlayerShot(gunData, material, player, bulletPre, playerInput, haveGun);
        playerStateContoller = _playerStateContoller;
    }

    public void Enter()
    {

    }

    public UniTask Execute()
    {
        if (playerStateContoller.stateType == PlayerStateType.Die)
        {
            return UniTask.CompletedTask;
        }
        if (GameTimer.Instance.playTime <= 0)
        {
            if (playerStateContoller.stateType != PlayerStateType.Pause)
            {
                playerStateContoller.ChangeState(PlayerStateType.Pause);
            }
            return UniTask.CompletedTask;
        }
        playerShot.Shot();
        return UniTask.CompletedTask;
    }

    public void Exit()
    {

    }

    public void Dispose()
    {
        playerShot?.Dispose();
    }
}
