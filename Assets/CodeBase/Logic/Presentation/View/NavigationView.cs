using Core.MVVM.View;
using Logic.Presentation.ViewModel;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Logic.Presentation.View
{
    public class NavigationView : AbstractPayloadView<NavigationViewModel>
    {
        [SerializeField] private Button _clicker;
        [SerializeField] private Button _weather;
        [SerializeField] private Button _dogs;

        [Inject]
        protected override void Construct(NavigationViewModel viewModel)
        {
            base.Construct(viewModel);
            _clicker.onClick.AddListener(InvokeOpenClicker);
            _weather.onClick.AddListener(InvokeOpenWeather);
            _dogs.onClick.AddListener(InvokeOpenDogs);
        }

        protected override void OnDestroy()
        {
            _clicker?.onClick.RemoveListener(InvokeOpenClicker);
            _weather?.onClick.RemoveListener(InvokeOpenWeather);
            _dogs?.onClick.RemoveListener(InvokeOpenDogs);

            base.OnDestroy();
        }

        private void InvokeOpenClicker()
            => _viewModel.OpenClicker();

        private void InvokeOpenWeather()
            => _viewModel.OpenWeather();

        private void InvokeOpenDogs()
            => _viewModel.OpenDogs();
    }
}