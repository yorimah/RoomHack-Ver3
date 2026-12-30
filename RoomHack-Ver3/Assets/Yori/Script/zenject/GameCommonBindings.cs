using Zenject;

/// <summary>
/// InputInstaller / WindowInstaller 間で重複していた共通バインドを一元化するヘルパー。
/// </summary>
public static class GameCommonBindings
{
    public static void BindCommon(DiContainer container)
    {
        container.BindInterfacesTo<PlayerStatus>().AsSingle();
        container.BindInterfacesTo<EnemyList>().AsSingle();
        container.BindInterfacesTo<ClearManager>().AsSingle();
        container.BindInterfacesTo<GunDataList>().AsSingle();
        container.BindInterfacesTo<GameTimeHolder>().AsSingle();
    }
}
