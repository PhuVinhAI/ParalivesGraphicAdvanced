using System.Runtime.ExceptionServices;
using System.Threading.Tasks;

namespace System.Net;

internal class WebCompletionSource
{
	private enum State
	{
		Running,
		Completed,
		Canceled,
		Faulted
	}

	private class Result
	{
		public State State { get; }

		public ExceptionDispatchInfo Error { get; }

		public Result(State state, ExceptionDispatchInfo error)
		{
			State = state;
			Error = error;
		}
	}

	private TaskCompletionSource<Result> completion;

	public bool IsCompleted => completion.Task.IsCompleted;

	public WebCompletionSource()
	{
		completion = new TaskCompletionSource<Result>();
	}

	public bool TrySetCompleted()
	{
		return completion.TrySetResult(new Result(State.Completed, null));
	}

	public bool TrySetCanceled()
	{
		OperationCanceledException source = new OperationCanceledException();
		Result result = new Result(State.Canceled, ExceptionDispatchInfo.Capture(source));
		return completion.TrySetResult(result);
	}

	public bool TrySetException(Exception error)
	{
		Result result = new Result(State.Faulted, ExceptionDispatchInfo.Capture(error));
		return completion.TrySetResult(result);
	}

	public void ThrowOnError()
	{
		if (completion.Task.IsCompleted)
		{
			completion.Task.Result.Error?.Throw();
		}
	}

	public async Task<bool> WaitForCompletion(bool throwOnError)
	{
		Result result = await completion.Task.ConfigureAwait(continueOnCapturedContext: false);
		if (result.State == State.Completed)
		{
			return true;
		}
		if (throwOnError)
		{
			result.Error.Throw();
		}
		return false;
	}
}
