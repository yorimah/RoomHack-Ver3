using Zenject;

public class PlayerInfoInstaller : MonoInstaller<PlayerInfoInstaller>
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<PlayerStatus>().AsSingle();
    }
}