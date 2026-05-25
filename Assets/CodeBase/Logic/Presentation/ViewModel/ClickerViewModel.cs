using Core.MVVM.ViewModel;
using Core.MVVM.Windows;
using Logic.Model;
using Logic.Presentation.View;
using System;
using UnityEngine;

namespace Logic.Presentation.ViewModel
{
    public class ClickerViewModel : AbstractViewModel
    {
        public event Action<Dto> OnShow;
        public event Action<Dto> OnPress;
        public event Action<bool> OnInteractiveUpdate;
        public event Action OnAutoPress;

        protected override Type Window => typeof(ClickerView);

        private readonly Clicker _model;

        public ClickerViewModel(IWindowFsm windowFsm,
            Clicker model) : base(windowFsm)
        {
            _model = model;
        }

        public override void InvokeOpen()
        {
            _windowFsm.OpenWindow(Window, inHistory: true);
        }

        public override void InvokeClose()
        {
            _windowFsm.CloseWindow();
        }

        public void Press()
        {
            _model.Press();
        }

        protected override void HandleOpenedWindow(Type uiWindow)
        {
            base.HandleOpenedWindow(uiWindow);
            if (uiWindow != Window) return;
            _model.OnPress += InvokePress;
            _model.OnEnergyRestore += InvokeEnergyRestore;
            _model.OnInteractiveUpdate += InvokeInteractive;
            _model.OnAutoPress += InvokeAutoPress;
            InvokeUpdate();
        }

        protected override void HandleClosedWindow(Type uiWindow)
        {
            base.HandleClosedWindow(uiWindow);
            if (uiWindow != Window) return;
            _model.OnPress -= InvokePress;
            _model.OnEnergyRestore -= InvokeEnergyRestore;
            _model.OnInteractiveUpdate -= InvokeInteractive;
            _model.OnAutoPress -= InvokeAutoPress;
        }

        private void InvokeUpdate()
        {
            Dto dto = new()
            {
                Energy = _model.Energy.ToString(),
                Coins = _model.Coins.ToString(),
            };
            OnShow?.Invoke(dto);
        }

        private void InvokeEnergyRestore()
        {
            Dto dto = new()
            {
                Energy = _model.Energy.ToString(),
                Coins = _model.Coins.ToString(),
                EnergyIncome = "+" + _model.EnergyRestore,
            };
            OnShow?.Invoke(dto);
        }

        private void InvokePress()
        {
            Dto dto = new()
            {
                Energy = _model.Energy.ToString(),
                Coins = _model.Coins.ToString(),
                CoinsIncome = "+" + _model.CoinReward,
            };
            OnPress?.Invoke(dto);
        }

        private void InvokeInteractive(bool active)
            => OnInteractiveUpdate?.Invoke(active);

        private void InvokeAutoPress()
            => OnAutoPress?.Invoke();

        public class Dto
        {
            public string Energy;
            public string Coins;
            public string EnergyIncome;
            public string CoinsIncome;

        }
    }
}