using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using Zenject;

namespace Logic.Presentation.Elements
{
    public class AddAnimation : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private float _duration = 0.5f;
        [SerializeField] private float _moveUpBy = 60f;

        private Action _callback;

        private void Play(Color color, string text = null)
        {
            if (string.IsNullOrEmpty(text)) return;

            transform.localPosition = new(transform.localPosition.x,
                transform.localPosition.y - _moveUpBy/2f);

            _text.text = text;
            _text.color = new(color.r, color.g, color.b, 1);

            Sequence sequence = DOTween.Sequence();
            sequence.Join(_rectTransform.DOAnchorPosY(_rectTransform.localPosition.y
                + _moveUpBy, _duration));
            sequence.Join(_text.DOFade(0f, _duration));
            sequence.OnComplete(() => _callback.Invoke());
        }

        public class Pool : MonoMemoryPool<Transform, Vector2, Color, string, AddAnimation>
        {
            protected override void Reinitialize(Transform parent,
                Vector2 position, Color color, string text, AddAnimation item)
            {
                base.Reinitialize(parent, position, color, text, item);
                item.transform.SetParent(parent, false);
                item.transform.localPosition = position;
                item.Play(color, text);
                item._callback = () => Despawn(item);
            }
        }
    }
}