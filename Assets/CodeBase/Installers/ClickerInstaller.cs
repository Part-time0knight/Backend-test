using Logic.Presentation.Elements;
using UnityEngine;
using Zenject;

public class ClickerInstaller : MonoInstaller
{
    [SerializeField] private ClickerParticles _particlesPrefab;
    [SerializeField] private AddAnimation _addPrefab;

    public override void InstallBindings()
    {
        Container
            .BindMemoryPool<ClickerParticles, ClickerParticles.Pool>()
            .FromComponentInNewPrefab(_particlesPrefab);
        Container
            .BindMemoryPool<AddAnimation, AddAnimation.Pool>()
            .FromComponentInNewPrefab(_addPrefab);
    }
}