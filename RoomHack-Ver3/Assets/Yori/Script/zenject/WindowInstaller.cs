using UnityEngine;
using Zenject;

public class WindowInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        GameCommonBindings.BindCommon(Container);
        Container.BindInterfacesTo<WindowListHolder>().AsSingle();
    }
}