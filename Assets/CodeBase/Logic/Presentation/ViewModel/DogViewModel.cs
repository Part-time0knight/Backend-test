using Core.MVVM.ViewModel;
using Core.MVVM.Windows;
using Logic.Infrastructure;
using Logic.Infrastructure.Requests;
using Logic.Misc;
using Logic.Presentation.View;
using Logic.StaticData;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

namespace Logic.Presentation.ViewModel
{
    public class DogViewModel : AbstractViewModel
    {
        public const int PanelCount = 10;
        
        public event Action<int> OnShow;
        public event Action<List<Dto>> OnLoad;
        public event Action<int> OnLoadPopUp;
        public event Action EndLoadPopUp;

        protected override Type Window => typeof(DogView);
        private readonly WebRequestService _requestService;
        private readonly LinksSO _links;
        private readonly Popup _popup;
        private List<Dto> _breeds;

        public DogViewModel(IWindowFsm windowFsm,
            WebRequestService requestService,
            LinksSO links,
            Popup popup) : base(windowFsm)
        {
            _requestService = requestService;
            _links = links;
            _popup = popup;
        }

        public override void InvokeOpen()
        {
            _windowFsm.OpenWindow(Window, inHistory: true);
        }

        public override void InvokeClose()
        {
            _windowFsm.CloseWindow();
        }

        public void ShowPopup(string id, int number)
        {
            if (string.IsNullOrEmpty(id)) return;
            int n = number - 1;

            OnLoadPopUp?.Invoke(n);
            CallFactRequest(id, n);
        }

        protected override void HandleOpenedWindow(Type uiWindow)
        {
            base.HandleOpenedWindow(uiWindow);
            if (uiWindow != Window) return;
            CallBreedsRequest();
            OnShow?.Invoke(PanelCount);
        }

        protected override void HandleClosedWindow(Type uiWindow)
        {
            base.HandleClosedWindow(uiWindow);
            if (uiWindow != Window) return;
            _requestService.CancelRequest(RequestId.DogBreeds);
            _requestService.CancelRequest(RequestId.DogFact);
        }

        private void CallFactRequest(string id, int n)
        {
            Request request = new()
            {
                Id = RequestId.DogFact,
                Url = _links.BreedUrl + $"/{id}",
                Callback = GetFactRequest,
                OnFail = FactRequestFail,
            };

            _requestService.AddRequest(request);
        }

        private void GetFactRequest(UnityWebRequest webRequest)
        {
            string name;
            string description;

            try
            {
                string json = webRequest.downloadHandler.text;
                JObject root = JObject.Parse(json);

                JToken data = root["data"];
                if (data == null) return;

                name = data["attributes"]?["name"]?.ToString();
                description = data["attributes"]?["description"]?.ToString();
                _popup.Show(name, description);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"BreedFactParser: ошибка при разборе JSON: {ex.Message}");
            }
            EndLoadPopUp?.Invoke();
        }

        private void FactRequestFail()
        {
            EndLoadPopUp?.Invoke();
        }

        private void CallBreedsRequest()
        {
            Request request = new()
            {
                Id = RequestId.DogBreeds,
                Url = _links.BreedUrl,
                Callback = GetRequst,
                OnFail = RequestFail,
            };

            _requestService.AddRequest(request);
        }

        private void GetRequst(UnityWebRequest webRequest)
        {
            var breeds = Parser(webRequest);
            _breeds = breeds.Take(PanelCount).ToList();
            OnLoad?.Invoke(_breeds);
        }

        private List<Dto> Parser(UnityWebRequest webRequest)
        {
            var breedNames = new List<Dto>();

            try
            {
                string json = webRequest.downloadHandler.text;
                JObject root = JObject.Parse(json);

                JArray dataArray = root["data"] as JArray;

                if (dataArray == null) return breedNames;

                int i = 0;
                foreach (JToken breedToken in dataArray)
                {
                    Dto dto = new Dto()
                    {
                        Name = breedToken["attributes"]?["name"]?.ToString(),
                        Id = breedToken["id"]?.ToString(),
                        Number = ++i,
                    };
                    if (string.IsNullOrEmpty(dto.Name) 
                        || string.IsNullOrEmpty(dto.Id)) continue;

                    breedNames.Add(dto);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"BreedParser: JSON error: {ex.Message}");
            }

            return breedNames;
        }

        private void RequestFail()
        {
            List<Dto> dtoList = new();
            for (int i = 0; i < PanelCount; i++)
            {
                Dto dto = new()
                {
                    Name = "Error",
                    Number = i + 1,
                };
                dtoList.Add(dto);
            }
            OnLoad?.Invoke(dtoList);
        }

        public class Dto
        {
            public string Name;
            public string Id;
            public int Number;
        }
    }
}