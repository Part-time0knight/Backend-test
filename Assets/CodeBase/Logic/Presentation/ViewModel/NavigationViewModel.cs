using Core.MVVM.ViewModel;
using Core.MVVM.Windows;
using Logic.Presentation.View;
using System;
using UnityEngine;

namespace Logic.Presentation.ViewModel
{
    public class NavigationViewModel : AbstractViewModel
    {
        protected override Type Window => typeof(NavigationView);

        public NavigationViewModel(IWindowFsm windowFsm) : base(windowFsm)
        {
        }

        public override void InvokeOpen()
        {
            _windowFsm.OpenWindow(Window);
        }

        public override void InvokeClose()
        {
            _windowFsm.CloseWindow(Window);
        }

        public void OpenClicker()
        {
            _windowFsm.OpenWindow(typeof(ClickerView), inHistory: true);
        }

        public void OpenWeather()
        {
            _windowFsm.OpenWindow(typeof(WeatherView), inHistory: true);
        }

        public void OpenDogs()
        {
            _windowFsm.OpenWindow(typeof(DogView), inHistory: true);
        }
    }
}