using UnityEngine;

namespace Logic.StaticData
{
    [CreateAssetMenu(fileName = "LinksSO", menuName = "Data/LinksSO")]
    public class LinksSO : ScriptableObject
    {
        [field: SerializeField] public string WeatherUrl { get; private set; }
        [field: SerializeField] public string BreedUrl { get; private set; }
    }
}