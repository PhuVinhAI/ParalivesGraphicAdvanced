using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine.Networking;

public static class UnityWebRequestExtensions
{
	public static TaskAwaiter<UnityWebRequest.Result> GetAwaiter(this UnityWebRequestAsyncOperation asyncOp)
	{
		TaskCompletionSource<UnityWebRequest.Result> tcs = new TaskCompletionSource<UnityWebRequest.Result>();
		if (asyncOp == null || asyncOp.webRequest == null)
		{
			return default(TaskAwaiter<UnityWebRequest.Result>);
		}
		asyncOp.completed += delegate
		{
			try
			{
				UnityWebRequest webRequest = asyncOp.webRequest;
				if (webRequest != null)
				{
					tcs.TrySetResult(webRequest.result);
				}
				else
				{
					tcs.TrySetException(new ObjectDisposedException("UnityWebRequest"));
				}
			}
			catch (Exception exception)
			{
				tcs.TrySetException(exception);
			}
		};
		if (asyncOp.isDone)
		{
			tcs.TrySetResult(asyncOp.webRequest.result);
		}
		return tcs.Task.GetAwaiter();
	}
}
