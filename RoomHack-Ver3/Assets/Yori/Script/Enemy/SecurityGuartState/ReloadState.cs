using UnityEngine;
using Cysharp.Threading.Tasks;
public class ReloadState : IEnemyState
{
    private EnemyBase enemy;
    public ReloadState(EnemyBase _enemy)
    {
        enemy = _enemy;        
    }

    private float timer = 0;
    public void Enter()
    {
        timer = 0;
    }

    public void Execute()
    {
        timer += GameTimer.Instance.GetScaledDeltaTime();
        float reloadTime = enemy.gunData != null ? enemy.gunData.ReloadTime : 0f;
        if (timer >= reloadTime)
        {
            enemy.NOWBULLET = enemy.MAXBULLET;
            timer = 0;
            enemy.ChangeState(EnemyStateType.Move);
        }
    }

    public void Exit()
    {
        timer = 0;
    }
}