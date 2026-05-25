using Core.MVVM.Windows;
using Logic.Presentation.View;
using UnityEngine;

namespace Logic.Misc
{
    public class Popup
    {
        public string Title;
        public string Description;
        public IWindowFsm _windowFsm;

        public Popup(IWindowFsm windowFsm)
        {
            _windowFsm = windowFsm;
        }

        public void Show(string title, string description)
        {
            Title = title;
            Description = description;
            _windowFsm.OpenWindow(typeof(PopupView));
        }
    }
}