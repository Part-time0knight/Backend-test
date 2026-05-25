using Core.MVVM.Windows;
using Logic.Infrastructure;
using Logic.Misc;
using Logic.Model;
using Logic.Presentation.Elements;
using Logic.Presentation.ViewModel;
using UnityEngine;
using Zenject;

namespace Installers
{
    public class SceneInstaller : MonoInstaller
    {
        [SerializeField] private LoadAnimation _loadPrefab;
        

        public override void InstallBindings()
        {
            ModelInstaller();
            InfrastructureInstaller();
            ViewModelInstaller();
            PoolsInstaller();

            Container
                .BindInterfacesAndSelfTo<Popup>()
                .AsSingle()
                .NonLazy();
        }

        private void PoolsInstaller()
        {
            Container
                .BindMemoryPool<LoadAnimation, LoadAnimation.Pool>()
                .FromComponentInNewPrefab(_loadPrefab);
        }

        private void ModelInstaller()
        {
            Container
                .BindInterfacesAndSelfTo<Weather>()
                .AsSingle()
                .NonLazy();
            Container
                .BindInterfacesAndSelfTo<Clicker>()
                .AsSingle()
                .NonLazy();
        }

        private void InfrastructureInstaller()
        {
            Container
                .BindInterfacesAndSelfTo<WindowFsm>()
                .AsSingle()
                .NonLazy();

            Container
                .BindInterfacesAndSelfTo<EntryPoint>()
                .AsSingle()
                .NonLazy();
        }

        private void ViewModelInstaller()
        {
            Container
                .BindInterfacesAndSelfTo<WeatherViewModel>()
                .AsSingle()
                .NonLazy();
            Container
                .BindInterfacesAndSelfTo<DogViewModel>()
                .AsSingle()
                .NonLazy();
            Container
                .BindInterfacesAndSelfTo<PopupViewModel>()
                .AsSingle()
                .NonLazy();
            Container
                .BindInterfacesAndSelfTo<ClickerViewModel>()
                .AsSingle()
                .NonLazy();
            Container
                .BindInterfacesAndSelfTo<NavigationViewModel>()
                .AsSingle()
                .NonLazy();
        }
    }
}