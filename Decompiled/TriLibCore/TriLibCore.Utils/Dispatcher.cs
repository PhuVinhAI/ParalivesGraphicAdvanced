using System;
using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Utils;

public class Dispatcher : MonoBehaviour
{
	private static Dispatcher _instance;

	private static bool _instanceExists;

	private static readonly object LockObject = new object();

	private static readonly Queue<IContextualizedAction> Actions = new Queue<IContextualizedAction>();

	public static void CheckInstance()
	{
		if (!_instanceExists)
		{
			GameObject obj = new GameObject("Dispatcher");
			obj.AddComponent<Dispatcher>();
			obj.hideFlags = HideFlags.DontSave;
			_instanceExists = true;
		}
	}

	public static void InvokeAsyncAndWait<T>(Action<T> action, T context) where T : class, IAwaitable, IAssetLoaderContext
	{
		context.Completed = false;
		InvokeAsync(action, context);
		while (!context.Completed)
		{
			context.Context.CancellationToken.ThrowIfCancellationRequested();
		}
	}

	public static void ExecuteQueue(IList<IContextualizedAction> customQueue, IAssetLoaderContext assetLoaderContext)
	{
		if (customQueue.Count == 0)
		{
			return;
		}
		for (int i = 0; i < customQueue.Count; i++)
		{
			InvokeContextualizedActionAsyncOrSync(customQueue[i], assetLoaderContext.Context.Async);
		}
		int num = 0;
		while (num < customQueue.Count)
		{
			num = 0;
			for (int j = 0; j < customQueue.Count; j++)
			{
				if (customQueue[j].Completed)
				{
					num++;
				}
			}
			assetLoaderContext.Context.CancellationToken.ThrowIfCancellationRequested();
		}
		customQueue.Clear();
	}

	public static void InvokeAsync<T>(Action<T> action, T context) where T : IAssetLoaderContext
	{
		ContextualizedAction<T> contextualizedAction = new ContextualizedAction<T>(action, context);
		T context2 = contextualizedAction.Context;
		InvokeContextualizedActionAsyncOrSync(contextualizedAction, ((context2 == null) ? ((bool?)null) : context2.Context?.Async) ?? true);
	}

	private static void InvokeContextualizedActionAsyncOrSync(IContextualizedAction action, bool async)
	{
		if (async)
		{
			InvokeContextualizedActionAsync(action);
		}
		else
		{
			action.Invoke();
		}
	}

	public static void InvokeAsyncUnchecked<T>(Action<T> action, T context)
	{
		InvokeContextualizedActionAsync(new ContextualizedAction<T>(action, context));
	}

	public static void InvokeAsync(Action action)
	{
		InvokeContextualizedActionAsync(new ContextualizedAction(action));
	}

	private static void InvokeContextualizedActionAsync(IContextualizedAction action)
	{
		lock (LockObject)
		{
			Actions.Enqueue(action);
		}
	}

	private void Awake()
	{
		if ((bool)_instance)
		{
			UnityEngine.Object.DestroyImmediate(this);
			return;
		}
		_instance = this;
		_instanceExists = true;
	}

	private void OnDestroy()
	{
		if (_instance == this)
		{
			_instance = null;
			_instanceExists = false;
		}
	}

	private void Update()
	{
		lock (LockObject)
		{
			while (Actions.Count > 0)
			{
				IContextualizedAction contextualizedAction = Actions.Dequeue();
				try
				{
					contextualizedAction.Invoke();
				}
				catch (Exception ex)
				{
					AssetLoaderContext assetLoaderContext = (contextualizedAction as ContextualizedAction<AssetLoaderContext>)?.Context ?? contextualizedAction?.GetContext();
					Action<IContextualizedError> action = assetLoaderContext?.HandleError ?? assetLoaderContext?.OnError;
					if (action != null)
					{
						IContextualizedError obj = (ex as IContextualizedError) ?? new ContextualizedError<AssetLoaderContext>(ex, assetLoaderContext);
						action(obj);
						break;
					}
					throw ex;
				}
			}
		}
	}
}
