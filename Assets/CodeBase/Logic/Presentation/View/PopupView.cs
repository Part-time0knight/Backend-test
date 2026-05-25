using Core.MVVM.View;
using Logic.Presentation.ViewModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Logic.Presentation.View
{
    public class PopupView : AbstractPayloadView<PopupViewModel>
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _description;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _bgButton;

        [Inject]
        protected override void Construct(PopupViewModel viewModel)
        {
            base.Construct(viewModel);
            _closeButton.onClick.AddListener(InvokeClick);
            _bgButton.onClick.AddListener(InvokeClick);
            _viewModel.OnShow += InvokeOpen;
        }

        protected override void OnDestroy()
        {
            _viewModel.OnShow -= InvokeOpen;
            _closeButton?.onClick.RemoveListener(InvokeClick);
            _bgButton?.onClick.RemoveListener(InvokeClick);
            base.OnDestroy();
        }

        private void InvokeOpen(PopupViewModel.Dto dto)
        {
            _title.text = dto.Title;
            _description.text = dto.Description;
        }

        private void InvokeClick()
        {
            _viewModel.InvokeClose();
        }
    }
}