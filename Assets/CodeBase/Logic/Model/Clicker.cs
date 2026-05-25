using Game.Logic.Misc;
using System;
using UnityEngine;
using Zenject;

namespace Logic.Model
{
    public class Clicker : IInitializable
    {
        public event Action OnPress;
        public event Action OnEnergyRestore;
        public event Action<bool> OnInteractiveUpdate;
        public event Action OnAutoPress;

        public int Energy => _energy;
        public int Coins => _coins;

        public int CoinReward => _coinReward;

        public int EnergyRestore => _energyRestore;

        private readonly Timer _timerAutoPress = new();
        private readonly Timer _timerEnergy = new();

        private int _coins;
        private int _coinReward;
        private float _pressTick;

        private int _energy;
        private int _energyCost;
        private int _maxEnergy;
        private float _energyTick;
        private int _energyRestore;

        public Clicker(Settings settings)
        {
            
            _coins = settings.Coin.StartCoin;
            _coinReward = settings.Coin.CoinReward;
            _pressTick = settings.Coin.AutoPressTick;

            _energy = settings.Energy.StartEnergy;
            _energyRestore = settings.Energy.EnergyRestore;
            _energyCost = settings.Energy.EnergyCost;
            _energyTick = settings.Energy.EnergyTick;
            _maxEnergy = settings.Energy.EnergyMax;
        }

        public void Initialize()
        {
            StartAutoPress();
            StartEnergyRestore();
        }

        private void StartAutoPress()
        {
            _timerAutoPress.Initialize(_pressTick, AutoPress).Play();
        }

        private void StartEnergyRestore()
        {
            _timerEnergy.Initialize(_energyTick, InvokeEnergyRestore).Play();
        }

        public void Press()
        {
            if (_energy < _energyCost)
                return;
            _coins += _coinReward;
            _energy -= _energyCost;

            OnPress?.Invoke();

            if (_energy < _energyCost)
                OnInteractiveUpdate?.Invoke(false);
        }

        private void AutoPress()
        {
            Press();
            OnAutoPress?.Invoke();
            StartAutoPress();
        }

        private void InvokeEnergyRestore()
        {
            _energy = Mathf.Min(_energy + _energyRestore, _maxEnergy);
            if (_energy >= _energyCost)
                OnInteractiveUpdate?.Invoke(true);
            OnEnergyRestore?.Invoke();
            StartEnergyRestore();
        }

        [Serializable]
        public class Settings
        {

            [field: SerializeField] public EnergySettings Energy { get; private set; }
            [field: SerializeField] public CoinSettings Coin { get; private set; }

            [Serializable]
            public class EnergySettings
            {
                [field: SerializeField] public int StartEnergy { get; private set; }
                [field: SerializeField] public int EnergyRestore { get; private set; }
                [field: SerializeField] public int EnergyCost { get; private set; }
                [field: SerializeField] public float EnergyTick { get; private set; }
                [field: SerializeField] public int EnergyMax { get; private set; }
            }

            [Serializable]
            public class CoinSettings
            {
                [field: SerializeField] public int StartCoin { get; private set; }
                [field: SerializeField] public int CoinReward { get; private set; }
                [field: SerializeField] public float AutoPressTick { get; private set; }
            }


        }
    }
}