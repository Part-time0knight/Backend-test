using Game.Logic.Misc;
using System;
using UnityEngine;

namespace Logic.Model
{
    public class Weather
    {
        private const float _timeToUpdate = 5f;

        public event Action OnUpdate;

        private Timer _timer;

        public Weather() 
        {
            _timer = new();
        }

        public void Start()
        {
            _timer
                .Initialize(_timeToUpdate, Update)
                .Play();
        }
          
        public void Stop()
        {
            _timer.Stop();
        }

        private void Update()
        {
            OnUpdate?.Invoke();
        }
    }
}