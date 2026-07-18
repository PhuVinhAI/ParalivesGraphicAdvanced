using System;
using TriLibCore.Interfaces;

namespace TriLibCore.General;

public class ContextualizedAction : IContextualizedAction
{
	public readonly Action Action;

	public bool Completed => false;

	public ContextualizedAction(Action action)
	{
		Action = action;
	}

	public void Invoke()
	{
		Action();
	}

	public AssetLoaderContext GetContext()
	{
		return null;
	}

	public override string ToString()
	{
		if (Action == null)
		{
			return "Invalid Action";
		}
		return ((Action.Target != null) ? Action.Target.GetType().Name : "No-Target") + "." + Action.Method.Name;
	}
}
public class ContextualizedAction<T> : IContextualizedAction
{
	public readonly Action<T> Action;

	public readonly T Context;

	public bool Completed
	{
		get
		{
			if (Context is IAwaitable awaitable)
			{
				return awaitable.Completed;
			}
			return false;
		}
	}

	public ContextualizedAction(Action<T> action, T context)
	{
		Action = action;
		Context = context;
	}

	public void Invoke()
	{
		Action(Context);
		if (Context is IAwaitable awaitable)
		{
			awaitable.Completed = true;
		}
	}

	public AssetLoaderContext GetContext()
	{
		return (Context as IAssetLoaderContext)?.Context;
	}

	public override string ToString()
	{
		if (Action == null)
		{
			return "Invalid Action";
		}
		return ((Action.Target != null) ? Action.Target.GetType().Name : "No-Target") + "." + Action.Method.Name;
	}
}
