using Logic.Presentation.ViewModel;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class BreedPanel : MonoBehaviour
{
    public event Action<string, int> OnClick;

    [SerializeField] private TMP_Text _nameTitle;
    [SerializeField] private TMP_Text _numberCounter;
    [SerializeField] private Button _button;

    private string _id;
    private int _number;

    public void Set(DogViewModel.Dto dto)
    {
        _nameTitle.gameObject.SetActive(true);
        _numberCounter.gameObject.SetActive(true);

        _nameTitle.text = dto.Name;
        _numberCounter.text = dto.Number.ToString();
        _id = dto.Id;
        _number = dto.Number;
    }

    private void Disable()
    {
        _nameTitle.gameObject.SetActive(false);
        _numberCounter.gameObject.SetActive(false);
    }

    private void Awake()
    {
        _button.onClick.AddListener(InvokeClick);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(InvokeClick);
    }

    private void InvokeClick()
    {
        OnClick?.Invoke(_id, _number);
    }

    public class Pool : MonoMemoryPool<Transform, BreedPanel>
    {
        protected override void OnDespawned(BreedPanel item)
        {
            base.OnDespawned(item);
            item.Disable();
        }

        protected override void Reinitialize(Transform parent, BreedPanel item)
        {
            base.Reinitialize(parent, item);
            item.transform.SetParent(parent, false);
        }
    }
}
