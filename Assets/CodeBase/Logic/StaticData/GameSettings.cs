using Logic.Model;
using UnityEngine;

namespace Logic.StaticData
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Data/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        [field: SerializeField] public Clicker.Settings ClickerSettings { get; private set; } 
    }
}