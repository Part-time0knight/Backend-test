using UnityEngine;
using Zenject;

public class DogBreedsInstaller : MonoInstaller
{
    [SerializeField] private BreedPanel _breedPanelPrefab;

    public override void InstallBindings()
    {
        Container
            .BindMemoryPool<BreedPanel, BreedPanel.Pool>()
            .FromComponentInNewPrefab(_breedPanelPrefab);
    }
}