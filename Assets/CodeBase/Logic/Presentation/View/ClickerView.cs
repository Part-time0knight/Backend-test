using Core.MVVM.View;
using Logic.Presentation.Elements;
using Logic.Presentation.ViewModel;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Logic.Presentation.View
{
    public class ClickerView : AbstractPayloadView<ClickerViewModel>
    {
        [SerializeField] private ClickButton _button;
        [SerializeField] private TMP_Text _coinCounter;
        [SerializeField] private TMP_Text _energyCounter;
        [SerializeField] private RectTransform _particlesContainer;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _clickClip;
        [SerializeField] private Vector2 AddAnimationOffset = new(80f, 0);

        private ClickerParticles.Pool _particlesPool;
        private AddAnimation.Pool _addPool;

        [Inject]
        private void Construct(ClickerViewModel viewModel,
            ClickerParticles.Pool pPool,
            AddAnimation.Pool addPool)
        {
            base.Construct(viewModel);
            _button.OnClick += CallClick;
            _viewModel.OnPress += InvokeClick;
            _viewModel.OnShow += InvokeShow;
            _viewModel.OnInteractiveUpdate += InvokeInteractive;
            _viewModel.OnAutoPress += InvokeAutoClick;

            _particlesPool = pPool;
            _addPool = addPool;
        }

        protected override void OnDestroy()
        {
            _viewModel.OnPress -= InvokeClick;
            _viewModel.OnShow -= InvokeShow;
            _viewModel.OnInteractiveUpdate -= InvokeInteractive;
            _viewModel.OnAutoPress -= InvokeAutoClick;
            _button.OnClick -= CallClick;
            base.OnDestroy();
        }

        private void InvokeShow(ClickerViewModel.Dto dto)
        {
            _coinCounter.text = dto.Coins;
            _energyCounter.text = dto.Energy;
            ShowIncomeAnimation(dto);
        }

        private void CallClick()
            => _viewModel.Press();

        private void InvokeClick(ClickerViewModel.Dto dto)
        {
            _coinCounter.text = dto.Coins;
            _energyCounter.text = dto.Energy;
            _particlesPool.Spawn(_particlesContainer);
            ShowIncomeAnimation(dto);
            _audioSource.PlayOneShot(_clickClip);
        }

        private void InvokeInteractive(bool active)
            => _button.Interactable = active;

        private void InvokeAutoClick()
        {
            _button.SimulatePress();
        }

        private void ShowIncomeAnimation(ClickerViewModel.Dto dto)
        {
            if (dto.CoinsIncome != null)
                _addPool.Spawn(_coinCounter.transform,
                    _coinCounter.transform.localPosition + (Vector3)AddAnimationOffset,
                    _coinCounter.color,
                    dto.CoinsIncome);

            if (dto.EnergyIncome != null)
                _addPool.Spawn(_energyCounter.transform,
                    _energyCounter.transform.localPosition + (Vector3)AddAnimationOffset,
                    _energyCounter.color,
                    dto.EnergyIncome);
        }
    }
}