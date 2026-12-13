using Zenject;

public class SceneInstaller : MonoInstaller<SceneInstaller>
{
    public override void InstallBindings()
    {
        //Controller Bindings
        Container.Bind<PrometeoCarController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<PlayerInteractionController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<GameManager>().FromComponentInHierarchy().AsSingle();
        Container.Bind<HealthManager>().FromComponentInHierarchy().AsSingle();

        //Helper Bindings
        var cameraShake = FindAnyObjectByType<CameraShake>();
        if (cameraShake != null)
        {
            Container.Bind<CameraShake>().FromInstance(cameraShake).AsSingle();
        }

        //UI Bindings
        Container.Bind<PlayerStateUI>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ThiefCounterUI>().FromComponentInHierarchy().AsSingle();
        Container.Bind<PlayerHealthUI>().FromComponentInHierarchy().AsSingle();
        Container.Bind<WinLoseUI>().FromComponentInHierarchy().AsSingle();
        Container.Bind<TimerUI>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ChatBubbleUI>().FromComponentInHierarchy().AsSingle();
    }
}
