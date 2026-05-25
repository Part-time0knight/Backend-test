using Logic.Infrastructure.Requests;
using Logic.StaticData;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace Logic.Infrastructure.Requests
{
    public class Request : IRequest
    {
        public RequestId Id { get; set; }

        public string Url {  get; set; }

        public bool IsCanceled 
        {
            get => _isCanceled; 
            set => _isCanceled = value;
        }

        public Action<UnityWebRequest> Callback { get; set; }

        public Action OnFail { get; set; }

        private bool _isCanceled = false;

    }
}