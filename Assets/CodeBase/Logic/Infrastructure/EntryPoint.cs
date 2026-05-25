using Core.MVVM.Windows;
using Logic.Model;
using Logic.Presentation.View;
using UnityEngine;
using Zenject;

namespace Logic.Infrastructure
{
    public class EntryPoint : IInitializable
    {
        private readonly IWindowResolve _resolver;
        private readonly IWindowFsm _windowFsm;

        public EntryPoint(IWindowResolve resolver,
            IWindowFsm windowFsm)
        {
            _resolver = resolver;
            _windowFsm = windowFsm;
        }

        public void Initialize()
        {
            WindowResolve();
            _windowFsm.OpenWindow(typeof(ClickerView), inHistory: true);
            _windowFsm.OpenWindow(typeof(NavigationView));
        }

        private void WindowResolve()
        {
            _resolver.CleanUp();

            _resolver.Set<WeatherView>();
            _resolver.Set<DogView>();
            _resolver.Set<PopupView>();
            _resolver.Set<ClickerView>();
            _resolver.Set<NavigationView>();
        }
    }
}