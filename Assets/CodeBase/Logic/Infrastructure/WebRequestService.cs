using Cysharp.Threading.Tasks;
using Logic.Infrastructure.Requests;
using Logic.StaticData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

namespace Logic.Infrastructure
{
    public class WebRequestService
    {
        private readonly RequestQueue _requestQueue = new();

        private CancellationTokenSource _currentRequestCts;
        private CancellationTokenSource _queueCts;
        private IRequest _currentRequest;
        private bool _isProcessing;

        public WebRequestService()
        {
            StartQueue();
        }

        public void StartQueue()
        {
            _queueCts = new CancellationTokenSource();
        }

        public void AddRequest(IRequest request)
        {
            if (_queueCts == null
                || _queueCts.IsCancellationRequested)
                return;

             CancelRequest(request.Id);
            _requestQueue.Enqueue(request);

            if (!_isProcessing)
                ProcessQueueAsync(_queueCts.Token).Forget();
        }

        public async UniTask StopQueue()
        {
            if (_queueCts != null)
            {
                _queueCts.Cancel();
                _requestQueue.Clear();
                while (_isProcessing) await UniTask.Yield();
                _queueCts.Dispose();
                _queueCts = null;
            }
        }

        public void CancelRequest(RequestId id)
        {
            if (_currentRequest != null && _currentRequest.Id == id)
            {
                _currentRequestCts?.Cancel();
                _currentRequest.IsCanceled = true;
                _currentRequest = null;
            }

            if (_requestQueue.Contains(id))
                _requestQueue.Cancel(id);
        }

        private async UniTaskVoid ProcessQueueAsync(CancellationToken queueToken)
        {
            _isProcessing = true;

            while (!queueToken.IsCancellationRequested)
            {
                IRequest nextRequest = _requestQueue.Dequeue();
                if (nextRequest == null)
                    break;

                _currentRequest = nextRequest;
                _currentRequestCts =
                    CancellationTokenSource
                    .CreateLinkedTokenSource(queueToken);

                try
                {
                    await ProcessSingleRequest(nextRequest,
                        _currentRequestCts.Token);
                }
                catch (OperationCanceledException)
                {
                    Debug.Log("[WebRequestService] Request"
                        + $"{nextRequest.GetType().Name} was cancelled.");
                }
                catch (Exception ex)
                {
                    if (!nextRequest.IsCanceled)
                    {
                        Debug.LogError($"[WebRequestService] Unexpected error: {ex}");
                        nextRequest.OnFail?.Invoke();
                    }
                }
                finally
                {
                    _currentRequest = null;
                    _currentRequestCts?.Dispose();
                    _currentRequestCts = null;
                }
            }

            _isProcessing = false;
        }

        private async UniTask ProcessSingleRequest(IRequest request, CancellationToken cancellationToken)
        {
            if (request.IsCanceled || cancellationToken.IsCancellationRequested)
                return;

            using (UnityWebRequest webRequest = UnityWebRequest.Get(request.Url))
            {
                await webRequest.SendWebRequest().WithCancellation(cancellationToken);

                if (request.IsCanceled || cancellationToken.IsCancellationRequested)
                    return;

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    request.Callback?.Invoke(webRequest);
                }
                else
                {
                    Debug.LogError($"[WebRequestService] Request failed: {webRequest.error}");
                    request.OnFail?.Invoke();
                }
            }
        }

        private class RequestQueue
        {
            private Queue<IRequest> _pending = new();
            private Dictionary<RequestId, IRequest> _typeMap = new();

            public IRequest Dequeue()
            {
                while (_pending.Count > 0)
                {
                    var request = _pending.Dequeue();
                    if (!request.IsCanceled)
                    {
                        _typeMap.Remove(request.Id);
                        return request;
                    }
                }
                return null;
            }

            public void Enqueue(IRequest request)
            {
                _typeMap.Add(request.Id, request);
                _pending.Enqueue(request);

            }

            public void Cancel(RequestId id)
            {
                _typeMap[id].IsCanceled = true;
                _typeMap.Remove(id);
            }

            public bool Contains(RequestId id)
                => _typeMap.ContainsKey(id);

            public void Clear()
            {
                foreach (var req in _pending)
                    req.IsCanceled = true;
                _pending.Clear();
                _typeMap.Clear();
            }
        }
    }
}