using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Logic.Presentation.Elements
{
    public class LoadAnimation : MonoBehaviour
    {  
        [SerializeField] private Image _icon;
        [SerializeField] private float _speed;

        private Tween _rotationTween;

        public void Play()
        {
            Stop();
            _icon.transform.localRotation = Quaternion.identity;
            _rotationTween = _icon.transform
                .DORotate(new Vector3(0, 0, 360), _speed, RotateMode.FastBeyond360)
                .SetLoops(-1, LoopType.Restart)
                .SetEase(Ease.Linear);
        }

        public void Stop()
        {
            if (_rotationTween != null && _rotationTween.IsActive())
            {
                _rotationTween.Kill();
                _rotationTween = null;
            }
        }

        public class Pool : MonoMemoryPool<Transform, Vector2, LoadAnimation>
        {
            protected override void OnDespawned(LoadAnimation item)
            {
                item.Stop();
                base.OnDespawned(item);
            }

            protected override void Reinitialize(Transform parent, Vector2 position, LoadAnimation item)
            {
                base.Reinitialize(parent, position, item);
                item.transform.SetParent(parent, false);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = position;
                item.Play();
            }
        }
    }
}