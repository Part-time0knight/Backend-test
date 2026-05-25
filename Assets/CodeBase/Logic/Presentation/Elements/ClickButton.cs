using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Logic.Presentation.Elements
{
    public class ClickButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        public event Action OnClick;

        public bool Interactable
        { 
            get => _interactable;
            set
            {
                _interactable = value;
                _image.sprite = value ? _idle : _pressed;
            }
        }

        [SerializeField] private Sprite _idle;
        [SerializeField] private Sprite _pressed;
        [SerializeField] private Image _image;

        private bool _interactable = true;


        private void Awake()
        {
            _image.sprite = _idle;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_interactable) return;
            _image.sprite = _pressed;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_interactable) return;
            _image.sprite = _idle;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactable) return;
            OnClick?.Invoke();
        }

        public void SimulatePress()
        {
            if (!_interactable) return;
            StartCoroutine(SimulatePressCoroutine());
        }


        private IEnumerator SimulatePressCoroutine()
        {
            _image.sprite = _pressed;

            yield return new WaitForSeconds(0.1f);

            _image.sprite = _idle;
        }
    }
}