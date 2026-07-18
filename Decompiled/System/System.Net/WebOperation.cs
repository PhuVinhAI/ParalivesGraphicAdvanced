using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

internal class WebOperation
{
	internal readonly int ID;

	private CancellationTokenSource cts;

	private TaskCompletionSource<WebRequestStream> requestTask;

	private TaskCompletionSource<WebRequestStream> requestWrittenTask;

	private TaskCompletionSource<WebResponseStream> responseTask;

	private TaskCompletionSource<bool> completeResponseReadTask;

	private TaskCompletionSource<(bool, WebOperation)> finishedTask;

	private WebRequestStream writeStream;

	private WebResponseStream responseStream;

	private ExceptionDispatchInfo disposedInfo;

	private ExceptionDispatchInfo closedInfo;

	private WebOperation priorityRequest;

	private volatile bool finishedReading;

	private int requestSent;

	public HttpWebRequest Request { get; }

	public WebConnection Connection { get; private set; }

	public ServicePoint ServicePoint { get; private set; }

	public BufferOffsetSize WriteBuffer { get; }

	public bool IsNtlmChallenge { get; }

	public bool Aborted
	{
		get
		{
			if (disposedInfo != null || Request.Aborted)
			{
				return true;
			}
			if (cts != null && cts.IsCancellationRequested)
			{
				return true;
			}
			return false;
		}
	}

	public bool Closed
	{
		get
		{
			if (!Aborted)
			{
				return closedInfo != null;
			}
			return true;
		}
	}

	public WebRequestStream WriteStream
	{
		get
		{
			ThrowIfDisposed();
			return writeStream;
		}
	}

	public WebOperation(HttpWebRequest request, BufferOffsetSize writeBuffer, bool isNtlmChallenge, CancellationToken cancellationToken)
	{
		Request = request;
		WriteBuffer = writeBuffer;
		IsNtlmChallenge = isNtlmChallenge;
		cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		requestTask = new TaskCompletionSource<WebRequestStream>();
		requestWrittenTask = new TaskCompletionSource<WebRequestStream>();
		completeResponseReadTask = new TaskCompletionSource<bool>();
		responseTask = new TaskCompletionSource<WebResponseStream>();
		finishedTask = new TaskCompletionSource<(bool, WebOperation)>();
	}

	public void Abort()
	{
		if (SetDisposed(ref disposedInfo).Item2)
		{
			cts?.Cancel();
			SetCanceled();
			Close();
		}
	}

	public void Close()
	{
		if (!SetDisposed(ref closedInfo).Item2)
		{
			return;
		}
		WebRequestStream webRequestStream = Interlocked.Exchange(ref writeStream, null);
		if (webRequestStream == null)
		{
			return;
		}
		try
		{
			webRequestStream.Close();
		}
		catch
		{
		}
	}

	private void SetCanceled()
	{
		requestTask.TrySetCanceled();
		requestWrittenTask.TrySetCanceled();
		responseTask.TrySetCanceled();
		completeResponseReadTask.TrySetCanceled();
	}

	private void SetError(Exception error)
	{
		requestTask.TrySetException(error);
		requestWrittenTask.TrySetException(error);
		responseTask.TrySetException(error);
		completeResponseReadTask.TrySetException(error);
	}

	private (ExceptionDispatchInfo, bool) SetDisposed(ref ExceptionDispatchInfo field)
	{
		ExceptionDispatchInfo exceptionDispatchInfo = ExceptionDispatchInfo.Capture(new WebException(global::SR.GetString("The request was canceled"), WebExceptionStatus.RequestCanceled));
		ExceptionDispatchInfo exceptionDispatchInfo2 = Interlocked.CompareExchange(ref field, exceptionDispatchInfo, null);
		return (exceptionDispatchInfo2 ?? exceptionDispatchInfo, exceptionDispatchInfo2 == null);
	}

	internal void ThrowIfDisposed()
	{
		ThrowIfDisposed(CancellationToken.None);
	}

	internal void ThrowIfDisposed(CancellationToken cancellationToken)
	{
		if (Aborted || cancellationToken.IsCancellationRequested)
		{
			ThrowDisposed(ref disposedInfo);
		}
	}

	internal void ThrowIfClosedOrDisposed()
	{
		ThrowIfClosedOrDisposed(CancellationToken.None);
	}

	internal void ThrowIfClosedOrDisposed(CancellationToken cancellationToken)
	{
		if (Closed || cancellationToken.IsCancellationRequested)
		{
			ThrowDisposed(ref closedInfo);
		}
	}

	private void ThrowDisposed(ref ExceptionDispatchInfo field)
	{
		(ExceptionDispatchInfo, bool) tuple = SetDisposed(ref field);
		var (exceptionDispatchInfo, _) = tuple;
		if (tuple.Item2)
		{
			cts?.Cancel();
		}
		exceptionDispatchInfo.Throw();
	}

	internal void RegisterRequest(ServicePoint servicePoint, WebConnection connection)
	{
		if (servicePoint == null)
		{
			throw new ArgumentNullException("servicePoint");
		}
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		lock (this)
		{
			if (Interlocked.CompareExchange(ref requestSent, 1, 0) != 0)
			{
				throw new InvalidOperationException("Invalid nested call.");
			}
			ServicePoint = servicePoint;
			Connection = connection;
		}
		cts.Token.Register(delegate
		{
			Request.FinishedReading = true;
			SetDisposed(ref disposedInfo);
		});
	}

	public void SetPriorityRequest(WebOperation operation)
	{
		lock (this)
		{
			if (requestSent != 1 || ServicePoint == null || finishedReading)
			{
				throw new InvalidOperationException("Should never happen.");
			}
			if (Interlocked.CompareExchange(ref priorityRequest, operation, null) != null)
			{
				throw new InvalidOperationException("Invalid nested request.");
			}
		}
	}

	public Task<WebRequestStream> GetRequestStream()
	{
		return requestTask.Task;
	}

	public Task WaitUntilRequestWritten()
	{
		return requestWrittenTask.Task;
	}

	public Task<WebResponseStream> GetResponseStream()
	{
		return responseTask.Task;
	}

	internal async Task<(bool, WebOperation)> WaitForCompletion(bool ignoreErrors)
	{
		try
		{
			return await finishedTask.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch
		{
			if (ignoreErrors)
			{
				return (false, null);
			}
			throw;
		}
	}

	internal async void Run()
	{
		_ = 2;
		try
		{
			FinishReading();
			ThrowIfClosedOrDisposed();
			WebRequestStream requestStream = await Connection.InitConnection(this, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			ThrowIfClosedOrDisposed();
			writeStream = requestStream;
			await requestStream.Initialize(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			ThrowIfClosedOrDisposed();
			requestTask.TrySetResult(requestStream);
			WebResponseStream stream = (responseStream = new WebResponseStream(requestStream));
			await stream.InitReadAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			responseTask.TrySetResult(stream);
		}
		catch (OperationCanceledException)
		{
			SetCanceled();
		}
		catch (Exception error)
		{
			SetError(error);
		}
	}

	private async void FinishReading()
	{
		bool ok = false;
		Exception error = null;
		try
		{
			ok = await completeResponseReadTask.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			error = ex;
		}
		WebResponseStream webResponseStream;
		WebOperation webOperation;
		lock (this)
		{
			finishedReading = true;
			webResponseStream = Interlocked.Exchange(ref responseStream, null);
			webOperation = Interlocked.Exchange(ref priorityRequest, null);
			Request.FinishedReading = true;
		}
		if (error != null)
		{
			webOperation?.SetError(error);
			finishedTask.TrySetException(error);
			return;
		}
		bool item = !Aborted && ok && (webResponseStream?.KeepAlive ?? false);
		if (webOperation != null && webOperation.Aborted)
		{
			webOperation = null;
			item = false;
		}
		finishedTask.TrySetResult((item, webOperation));
	}

	internal void CompleteRequestWritten(WebRequestStream stream, Exception error = null)
	{
		if (error != null)
		{
			SetError(error);
		}
		else
		{
			requestWrittenTask.TrySetResult(stream);
		}
	}

	internal void CompleteResponseRead(bool ok, Exception error = null)
	{
		if (error != null)
		{
			completeResponseReadTask.TrySetException(error);
		}
		else
		{
			completeResponseReadTask.TrySetResult(ok);
		}
	}
}
