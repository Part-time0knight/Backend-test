using Game.Logic.Misc;
using System;
using UnityEngine;
using Zenject;

namespace Logic.Presentation.Elements
{
    public class ClickerParticles : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particleSystem;

        public class Pool : MonoMemoryPool<Transform, ClickerParticles>
        {
            protected override void Reinitialize(Transform p1, ClickerParticles item)
            {
                base.Reinitialize(p1, item);
                item.transform.SetParent(p1, false);
                Action callback = () =>
                {
                    Despawn(item);
                };
                Timer timer = new Timer();
                timer
                    .Initialize(item._particleSystem.main.duration, callback)
                    .Play();
            }
        }
    }
}