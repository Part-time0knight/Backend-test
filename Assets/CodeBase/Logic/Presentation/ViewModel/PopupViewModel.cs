using Core.MVVM.ViewModel;
using Core.MVVM.Windows;
using Logic.Misc;
using Logic.Presentation.View;
using System;
using UnityEngine;

namespace Logic.Presentation.ViewModel
{
    public class PopupViewModel : AbstractViewModel
    {
        public event Action<Dto> OnShow;

        protected override Type Window => typeof(PopupView);

        private readonly Popup _popup;

        public PopupViewModel(IWindowFsm windowFsm,
            Popup popup) : base(windowFsm)
        {
            _popup = popup;
        }

        public override void InvokeOpen()
        {
            _windowFsm.OpenWindow(Window);
        }

        public override void InvokeClose()
        {
            _windowFsm.CloseWindow(Window);
        }

        protected override void HandleOpenedWindow(Type uiWindow)
        {
            base.HandleOpenedWindow(uiWindow);
            if (uiWindow != Window) return;
            InvokeShow();
        }

        private void InvokeShow()
        {
            Dto dto = new()
            {
                Title = _popup.Title,
                Description = _popup.Description,
            };
            OnShow?.Invoke(dto);
        }

        public class Dto
        {
            public string Title;
            public string Description;
        }
    }
}