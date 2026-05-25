using Logic.StaticData;
using UnityEngine;
using Zenject;

namespace Installers
{
    [CreateAssetMenu(fileName = "DataInstaller", menuName = "Installers/DataInstaller")]
    public class DataInstaller : ScriptableObjectInstaller<DataInstaller>
    {
        [SerializeField] private LinksSO _linksSO;
        [SerializeField] private GameSettings _gameSettings;

        public override void InstallBindings()
        {
            Container.BindInstance(_linksSO).AsSingle();
            Container.BindInstance(_gameSettings.ClickerSettings).AsSingle();
        }
    }
}