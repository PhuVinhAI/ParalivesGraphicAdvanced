using System;
using System.Threading;
using System.Threading.Tasks;
using TriLibCore.General;
using TriLibCore.Interfaces;

namespace TriLibCore.Utils;

public static class ThreadUtils
{
	public static Task RequestNewThreadFor<T>(T context, ref CancellationToken cancellationToken, Action<T> onStart, Action<T> onComplete = null, Action<IContextualizedError> onError = null, int timeout = 0, string name = null, bool startImmediately = true, Action<T> onCompleteSameThread = null) where T : class, IAssetLoaderContext
	{
		if (cancellationToken == CancellationToken.None)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			if (timeout != 0)
			{
				cancellationTokenSource.CancelAfter(timeout * 1000);
			}
			cancellationToken = cancellationTokenSource.Token;
			context.Context.CancellationTokenSource = cancellationTokenSource;
		}
		if (context.Context.Async)
		{
			Task task = new Task(delegate
			{
				if (!string.IsNullOrWhiteSpace(name))
				{
					Thread.CurrentThread.Name = name;
				}
				try
				{
					new ContextualizedAction<T>(onStart, context).Invoke();
					if (onCompleteSameThread != null)
					{
						onCompleteSameThread(context);
					}
					if (onComplete != null)
					{
						Dispatcher.InvokeAsync(onComplete, context);
					}
				}
				catch (Exception ex2)
				{
					ContextualizedError<T> context2 = (ex2 as ContextualizedError<T>) ?? new ContextualizedError<T>(ex2, context);
					Dispatcher.InvokeAsyncUnchecked(onError ?? new Action<IContextualizedError>(ReThrow), context2);
				}
			}, cancellationToken);
			if (startImmediately)
			{
				task.Start();
			}
			context.Context.Tasks.Add(task);
			return task;
		}
		try
		{
			onStart(context);
			if (onCompleteSameThread != null)
			{
				onCompleteSameThread(context);
			}
			if (onComplete != null)
			{
				onComplete(context);
			}
		}
		catch (Exception ex)
		{
			if (onError == null)
			{
				throw (ex as ContextualizedError<T>) ?? new ContextualizedError<T>(ex, context);
			}
			ContextualizedError<T> obj = (ex as ContextualizedError<T>) ?? new ContextualizedError<T>(ex, context);
			onError(obj);
		}
		return null;
	}

	public static Task RunThreadSimple(Action onStart, int timeout = 0, string name = null, bool startImmediately = true)
	{
		Task task = new Task(delegate
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				Thread.CurrentThread.Name = name;
			}
			onStart();
		});
		task.Start();
		return task;
	}

	public static Task RunThread<T>(T context, ref CancellationToken cancellationToken, Action<T> onStart, Action<T> onComplete = null, Action<IContextualizedError> onError = null, int timeout = 0, string name = null, bool startImmediately = true) where T : IAssetLoaderContext
	{
		if (cancellationToken == CancellationToken.None)
		{
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			if (timeout != 0)
			{
				cancellationTokenSource.CancelAfter(timeout * 1000);
			}
			cancellationToken = cancellationTokenSource.Token;
			context.Context.CancellationTokenSource = cancellationTokenSource;
		}
		Task task = new Task(delegate
		{
			if (!string.IsNullOrWhiteSpace(name))
			{
				Thread.CurrentThread.Name = name;
			}
			try
			{
				new ContextualizedAction<T>(onStart, context).Invoke();
				if (onComplete != null)
				{
					Dispatcher.InvokeAsync(onComplete, context);
				}
			}
			catch (Exception ex)
			{
				if (onError != null)
				{
					ContextualizedError<T> context2 = (ex as ContextualizedError<T>) ?? new ContextualizedError<T>(ex, context);
					Dispatcher.InvokeAsyncUnchecked(onError, context2);
				}
				else
				{
					ContextualizedError<T> context3 = (ex as ContextualizedError<T>) ?? new ContextualizedError<T>(ex, context);
					Dispatcher.InvokeAsyncUnchecked(ReThrow, context3);
				}
			}
		}, cancellationToken);
		if (startImmediately)
		{
			task.Start();
		}
		context.Context.Tasks.Add(task);
		return task;
	}

	private static void ReThrow(IContextualizedError contextualizedError)
	{
		throw contextualizedError.GetInnerException();
	}
}
