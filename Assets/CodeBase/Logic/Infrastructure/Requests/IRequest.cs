using Logic.StaticData;
using System;
using UnityEngine;
using UnityEngine.Networking;

namespace Logic.Infrastructure.Requests
{
    public interface IRequest
    {
        RequestId Id { get; }

        string Url { get; }

        bool IsCanceled { get; set; }

        Action<UnityWebRequest> Callback { get; }

        Action OnFail { get; }
    }
}