using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class RequestManagerBase<T> : MonoBehaviour where T : RequestBase
{
	public int MaxActiveRequestsCount = 1;

	private int _totalRequestCount;

	private List<RequestBase> _pendingRequests = new List<RequestBase>();

	private List<RequestBase> _runningRequests = new List<RequestBase>();

	protected List<RequestBase> _completedRequests = new List<RequestBase>();

	public int PendingRequestCount => _pendingRequests.Count;

	public int RunningRequestCount => _runningRequests.Count;

	public int CompletedRequestCount => _completedRequests.Count;

	public bool HasCompletedRequest => CompletedRequestCount > 0;

	public bool HasRequests => PendingRequestCount + RunningRequestCount > 0;

	protected virtual void Update()
	{
		if (_runningRequests.Count < MaxActiveRequestsCount)
		{
			int num = math.min(_pendingRequests.Count, MaxActiveRequestsCount - _runningRequests.Count);
			for (int i = 0; i < num; i++)
			{
				RequestBase requestBase = _pendingRequests[0];
				_pendingRequests.RemoveAt(0);
				Run(requestBase);
				_runningRequests.Add(requestBase);
			}
		}
		for (int j = 0; j < _runningRequests.Count; j++)
		{
			UpdateRequest(_runningRequests[j] as T);
		}
	}

	private void Run(RequestBase request)
	{
		request.StartTime = Time.realtimeSinceStartup;
		request.StartFrame = Time.frameCount;
		RunRequest(request as T);
	}

	private void LateUpdate()
	{
		for (int i = 0; i < _runningRequests.Count; i++)
		{
			RequestBase requestBase = _runningRequests[i];
			if (IsCompleted(requestBase as T))
			{
				requestBase.Complete();
				_runningRequests.RemoveAt(i--);
				_completedRequests.Add(requestBase);
				requestBase.CallCompleteEventCallback();
				Complete((T)requestBase);
			}
		}
	}

	public T CreateRequest()
	{
		T val = (T)Activator.CreateInstance(typeof(T));
		val.RequestID = ++_totalRequestCount;
		val.RegisterTime = Time.realtimeSinceStartup;
		val.RegisterFrame = Time.frameCount;
		_pendingRequests.Add(val);
		return val;
	}

	public T CreateRequest(ulong objectGUID, bool removePending)
	{
		T val = (T)Activator.CreateInstance(typeof(T));
		val.RequestID = ++_totalRequestCount;
		val.RegisterTime = Time.realtimeSinceStartup;
		val.RegisterFrame = Time.frameCount;
		val.ObjectGUID = objectGUID;
		if (removePending)
		{
			for (int num = _pendingRequests.Count - 1; num >= 0; num--)
			{
				if (_pendingRequests[num].ObjectGUID == objectGUID)
				{
					_pendingRequests.RemoveAt(num);
				}
			}
		}
		_pendingRequests.Add(val);
		return val;
	}

	public void RemovePendingRequest(ulong objectGUID)
	{
		for (int num = _pendingRequests.Count - 1; num >= 0; num--)
		{
			if (_pendingRequests[num].ObjectGUID == objectGUID)
			{
				_pendingRequests.RemoveAt(num);
			}
		}
	}

	public T GetRequestByID(int requestID)
	{
		for (int i = 0; i < _runningRequests.Count; i++)
		{
			if (_runningRequests[i].RequestID == requestID)
			{
				return _runningRequests[i] as T;
			}
		}
		for (int j = 0; j < _pendingRequests.Count; j++)
		{
			if (_pendingRequests[j].RequestID == requestID)
			{
				return _pendingRequests[j] as T;
			}
		}
		return null;
	}

	public T GetResults(int requestID)
	{
		for (int i = 0; i < _completedRequests.Count; i++)
		{
			RequestBase requestBase = _completedRequests[i];
			if (requestBase.RequestID == requestID)
			{
				_completedRequests.RemoveAt(i);
				return requestBase as T;
			}
		}
		return null;
	}

	public T GetAnyResults()
	{
		int num = 0;
		if (num < _completedRequests.Count)
		{
			RequestBase requestBase = _completedRequests[num];
			_completedRequests.RemoveAt(num);
			return requestBase as T;
		}
		return null;
	}

	public void SetOnCompleteCallback(int requestID, RequestBase.RequestCompleteAction action)
	{
		foreach (RequestBase pendingRequest in _pendingRequests)
		{
			if (pendingRequest.RequestID == requestID)
			{
				pendingRequest.SetCompleteCallback(action);
			}
		}
	}

	public void ForceRunRequest(int requestID)
	{
		for (int i = 0; i < _pendingRequests.Count; i++)
		{
			RequestBase requestBase = _pendingRequests[i];
			if (requestBase.RequestID == requestID)
			{
				Run(requestBase);
				requestBase.Complete();
				requestBase.CallCompleteEventCallback();
				Complete((T)requestBase);
				_pendingRequests.RemoveAt(i);
				break;
			}
		}
	}

	public void StopAllPendingRequests()
	{
		_pendingRequests.Clear();
	}

	protected virtual void RunRequest(T request)
	{
	}

	protected virtual void UpdateRequest(T request)
	{
	}

	protected virtual bool IsCompleted(T request)
	{
		return false;
	}

	protected virtual void Complete(T request)
	{
	}
}
