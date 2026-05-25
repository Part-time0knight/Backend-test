using Core.MVVM.View;
using Logic.Presentation.Elements;
using Logic.Presentation.ViewModel;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Logic.Presentation.View
{
    public class DogView : AbstractPayloadView<DogViewModel>
    {
        [SerializeField] private RectTransform _container;

        private LoadAnimation.Pool _loadPool;
        private BreedPanel.Pool _breedPool;
        private readonly List<BreedPanel> _panels = new();
        private readonly List<LoadAnimation> _loads = new();
        private LoadAnimation _loadPopup;

        [Inject]
        private void Construct(DogViewModel viewModel,
            LoadAnimation.Pool loadPool,
            BreedPanel.Pool breedPool)
        {
            base.Construct(viewModel);
            _loadPool = loadPool;
            _breedPool = breedPool;
            _viewModel.OnShow += InvokeShow;
            _viewModel.OnLoad += InvokeLoad;
            _viewModel.OnLoadPopUp += InvokeLoadPopup;
            _viewModel.EndLoadPopUp += InvokeEndLoadPopup;
        }

        protected override void OnDestroy()
        {
            _viewModel.OnShow -= InvokeShow;
            _viewModel.OnLoad -= InvokeLoad;
            _viewModel.OnLoadPopUp -= InvokeLoadPopup;
            _viewModel.EndLoadPopUp -= InvokeEndLoadPopup;
            base.OnDestroy();
        }

        private void InvokeShow(int count)
        {
            foreach (var panel in _panels)
            {
                panel.OnClick -= InvokeClick;
                _breedPool.Despawn(panel);
            }

            foreach (var load in _loads)
                _loadPool.Despawn(load);
            
            _loads.Clear();
            _panels.Clear();

            for (int i = 0; i < count; i++)
            {
                var panel = _breedPool.Spawn(_container);
                var load = _loadPool.Spawn(panel.transform, Vector2.zero);
                panel.OnClick += InvokeClick;
                panel.transform.SetSiblingIndex(i);
                _panels.Add(panel);
                _loads.Add(load);
            }
        }

        private void InvokeLoad(List<DogViewModel.Dto> dtos)
        {
            for (int i = 0; i < _panels.Count; i++)
            {
                _panels[i].Set(dtos[i]);
                _loadPool.Despawn(_loads[i]);
            }
            _loads.Clear();
        }

        private void InvokeClick(string id, int number)
        {
            _viewModel.ShowPopup(id, number);
        }

        private void InvokeLoadPopup(int index)
        {
            if (_loadPopup != null)
                _loadPool.Despawn(_loadPopup);
            _loadPopup = null;

            _loadPopup = _loadPool.Spawn(_panels[index].transform, new(300, 0));
        }

        private void InvokeEndLoadPopup()
        {
            if (_loadPopup != null)
                _loadPool.Despawn(_loadPopup);
            _loadPopup = null;
        }
    }
}