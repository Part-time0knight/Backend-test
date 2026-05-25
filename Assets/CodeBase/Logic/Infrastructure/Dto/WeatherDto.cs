using System;
using UnityEngine;

namespace Logic.Infrastructure.Dto
{
    public class WeatherDto
    {
        
        [Serializable]
        public class ApiResponse
        {
            public Properties Properties;
        }

        [Serializable]
        public class Properties
        {
            public Period[] Periods;
        }

        [Serializable]
        public class Period
        {
            public int Temperature;
            public string TemperatureUnit;
            public string Icon;
            public string ShortForecast;
        }
    }
}