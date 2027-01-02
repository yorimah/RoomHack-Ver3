using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class PlayerDieState : IPlayerState
{
    public PlayerDieState()
    {

    }
    public void Enter()
    {
        
    }

    public UniTask Execute()
    {
        return UniTask.CompletedTask;
    }

    public void Exit()
    {
    }
}

