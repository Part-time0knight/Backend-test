using Core.MVVM.View;
using Logic.Presentation.Elements;
using Logic.Presentation.ViewModel;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Logic.Presentation.View
{
    public class WeatherView : AbstractPayloadView<WeatherViewModel>
    {
        [SerializeField] private TMP_Text _weatherDescription;
        [SerializeField] private RawImage _weatherIcon;
        [SerializeField] private RectTransform _panel;

        private LoadAnimation.Pool _loadAnimationPool;
        private LoadAnimation _loadText;
        private LoadAnimation _loadIcon;

        [Inject]
        private void Construct(LoadAnimation.Pool pool,
            WeatherViewModel viewModel)
        {
            _loadAnimationPool = pool;
            base.Construct(viewModel);
            _viewModel.OnWeatherLoad += UpdateText;
            _viewModel.OnIconLoad += UpdateIcon;
            _viewModel.OnStartLoad += InvokeLoad;
        }

        protected override void OnDestroy()
        {
            _viewModel.OnWeatherLoad -= UpdateText;
            _viewModel.OnStartLoad -= InvokeLoad;
            _viewModel.OnIconLoad -= UpdateIcon;
            base.OnDestroy();
        }

        private void InvokeLoad()
        {
            _weatherDescription.gameObject.SetActive(false);
            _weatherIcon.gameObject.SetActive(false);

            if (_loadText)
            {
                _loadAnimationPool.Despawn(_loadText);
                _loadText = null;
            }

            _loadText = _loadAnimationPool.Spawn(_panel,
                _weatherDescription.transform.localPosition);

            if (_loadIcon)
            {
                _loadAnimationPool.Despawn(_loadIcon);
                _loadIcon = null;
            }

            _loadIcon = _loadAnimationPool.Spawn(_panel,
                _weatherIcon.transform.localPosition);
        }

        private void UpdateIcon(Texture2D texture)
        {
            if (_loadIcon)
            {
                _loadAnimationPool.Despawn(_loadIcon);
                _loadIcon = null;
            }
            _weatherIcon.gameObject.SetActive(true);
            _weatherIcon.texture = texture;
        }

        private void UpdateText(string text)
        {
            if (_loadText)
            {
                _loadAnimationPool.Despawn(_loadText);
                _loadText = null;
            }

            _weatherDescription.gameObject.SetActive(true);
            _weatherDescription.text = text;
        }
    }
}