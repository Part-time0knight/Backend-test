using Core.MVVM.ViewModel;
using Core.MVVM.Windows;
using Cysharp.Threading.Tasks;
using Logic.Infrastructure;
using Logic.Infrastructure.Dto;
using Logic.Infrastructure.Requests;
using Logic.Model;
using Logic.Presentation.View;
using Logic.StaticData;
using Newtonsoft.Json;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace Logic.Presentation.ViewModel
{
    public class WeatherViewModel : AbstractViewModel
    {
        public event Action OnStartLoad;
        public event Action<string> OnWeatherLoad;
        public event Action<Texture2D> OnIconLoad;

        protected override Type Window => typeof(WeatherView);

        private readonly WebRequestService _requestService;
        private readonly LinksSO _linksSO;
        private readonly Weather _weather;

        public WeatherViewModel(IWindowFsm windowFsm,
            WebRequestService requestService,
            LinksSO links,
            Weather weather) : base(windowFsm)
        {
            _requestService = requestService;
            _linksSO = links;
            _weather = weather;
        }

        public override void InvokeOpen()
        {
            _windowFsm.OpenWindow(Window, inHistory: true);
        }

        public override void InvokeClose()
        {
            _windowFsm.CloseWindow();
        }

        protected override void HandleOpenedWindow(Type uiWindow)
        {
            base.HandleOpenedWindow(uiWindow);
            if (uiWindow != Window) return;
            _weather.OnUpdate += CallWeatherRequest;
            _weather.Start();
            CallWeatherRequest();
            OnStartLoad?.Invoke();
        }

        protected override void HandleClosedWindow(Type uiWindow)
        {
            base.HandleClosedWindow(uiWindow);
            if (uiWindow != Window) return;
            _weather.OnUpdate -= CallWeatherRequest;
            _weather.Stop();
            _requestService.CancelRequest(RequestId.Weather);
            _requestService.CancelRequest(RequestId.WeatherIcon);
        }

        private void CallWeatherRequest()
        {
            Request request = new()
            {
                Id = RequestId.Weather,
                Url = _linksSO.WeatherUrl,
                Callback = GetRequestWeather,
                OnFail = RequestFail,
            };

            _requestService.AddRequest(request);
        }

        private void CallIconRequest(string url)
        {
            if (string.IsNullOrEmpty(url)) return;

            Request request = new()
            {
                Id = RequestId.WeatherIcon,
                Url = url,
                Callback = GetRequestIcon,
                OnFail = RequestIconFail,
            };

            _requestService.AddRequest(request);
        }

        private void GetRequestWeather(UnityWebRequest webRequest)
        {
            WeatherDto.ApiResponse response = JsonConvert
                .DeserializeObject<WeatherDto.ApiResponse>(webRequest.downloadHandler.text);

            var first = response.Properties.Periods[0];
            string description = first.ShortForecast 
                + " "
                + first.Temperature
                + first.TemperatureUnit;

            CallIconRequest(first.Icon);
            OnWeatherLoad?.Invoke(description);
        }

        private void GetRequestIcon(UnityWebRequest webRequest)
        {
            byte[] imageData = webRequest.downloadHandler.data;
            Texture2D texture = new Texture2D(2, 2);
            texture.LoadImage(imageData);
            OnIconLoad?.Invoke(texture);
        }

        private void RequestIconFail()
        {
            OnIconLoad?.Invoke(null);
        }

        private void RequestFail()
        {
            OnWeatherLoad?.Invoke($"Error");
            OnIconLoad?.Invoke(null);
        }

    }
}