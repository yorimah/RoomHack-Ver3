using UnityEngine;
using Zenject;

public class InputInstaller : MonoInstaller<InputInstaller>
{
    public GameObject missilePre;
    public override void InstallBindings()
    {
        GameCommonBindings.BindCommon(Container);
        Container.BindInterfacesTo<PlayerInput>().AsSingle();      // PlayerInputをシングルトンとして運用
        Container.BindFactory<float, Vector2, IPosition, Vector2, Missile, Missile.Factory>()
                       .FromComponentInNewPrefab(missilePre);
    }
}