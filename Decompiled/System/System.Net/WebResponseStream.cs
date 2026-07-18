using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net;

internal class WebResponseStream : WebConnectionStream
{
	private BufferOffsetSize readBuffer;

	private long contentLength;

	private long totalRead;

	private bool nextReadCalled;

	private int stream_length;

	private WebCompletionSource pendingRead;

	private object locker = new object();

	private int nestedRead;

	private bool read_eof;

	internal readonly string ME;

	public WebRequestStream RequestStream { get; }

	public WebHeaderCollection Headers { get; private set; }

	public HttpStatusCode StatusCode { get; private set; }

	public string StatusDescription { get; private set; }

	public Version Version { get; private set; }

	public bool KeepAlive { get; private set; }

	public override long Length => stream_length;

	public override bool CanRead => true;

	public override bool CanWrite => false;

	protected bool ChunkedRead { get; private set; }

	protected MonoChunkStream ChunkStream { get; private set; }

	private bool ExpectContent
	{
		get
		{
			if (base.Request.Method == "HEAD")
			{
				return false;
			}
			if (StatusCode >= HttpStatusCode.OK && StatusCode != HttpStatusCode.NoContent)
			{
				return StatusCode != HttpStatusCode.NotModified;
			}
			return false;
		}
	}

	public WebResponseStream(WebRequestStream request)
		: base(request.Connection, request.Operation, request.InnerStream)
	{
		RequestStream = request;
		request.InnerStream.ReadTimeout = ReadTimeout;
	}

	public override async Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		int num = buffer.Length;
		if (offset < 0 || num < offset)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (size < 0 || num - offset < size)
		{
			throw new ArgumentOutOfRangeException("size");
		}
		if (Interlocked.CompareExchange(ref nestedRead, 1, 0) != 0)
		{
			throw new InvalidOperationException("Invalid nested call.");
		}
		WebCompletionSource completion = new WebCompletionSource();
		while (!cancellationToken.IsCancellationRequested)
		{
			WebCompletionSource webCompletionSource = Interlocked.CompareExchange(ref pendingRead, completion, null);
			if (webCompletionSource == null)
			{
				break;
			}
			await webCompletionSource.WaitForCompletion(throwOnError: true).ConfigureAwait(continueOnCapturedContext: false);
		}
		int oldBytes = 0;
		int nbytes = 0;
		Exception throwMe = null;
		try
		{
			(oldBytes, nbytes) = await HttpWebRequest.RunWithTimeout((CancellationToken ct) => ProcessRead(buffer, offset, size, ct), ReadTimeout, delegate
			{
				base.Operation.Abort();
				base.InnerStream.Dispose();
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception error)
		{
			throwMe = GetReadException(WebExceptionStatus.ReceiveFailure, error, "ReadAsync");
		}
		if (throwMe != null)
		{
			lock (locker)
			{
				completion.TrySetException(throwMe);
				pendingRead = null;
				nestedRead = 0;
			}
			closed = true;
			base.Operation.CompleteResponseRead(ok: false, throwMe);
			throw throwMe;
		}
		lock (locker)
		{
			pendingRead.TrySetCompleted();
			pendingRead = null;
			nestedRead = 0;
		}
		if (totalRead >= contentLength && !nextReadCalled && !nextReadCalled)
		{
			nextReadCalled = true;
			base.Operation.CompleteResponseRead(ok: true);
		}
		return oldBytes + nbytes;
	}

	private async Task<(int, int)> ProcessRead(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		if (totalRead >= contentLength)
		{
			read_eof = true;
			contentLength = totalRead;
			return (0, 0);
		}
		int oldBytes = 0;
		int num = readBuffer?.Size ?? 0;
		if (num > 0)
		{
			int num2 = ((num > size) ? size : num);
			Buffer.BlockCopy(readBuffer.Buffer, readBuffer.Offset, buffer, offset, num2);
			readBuffer.Offset += num2;
			readBuffer.Size -= num2;
			offset += num2;
			size -= num2;
			totalRead += num2;
			if (totalRead >= contentLength)
			{
				contentLength = totalRead;
				read_eof = true;
			}
			if (size == 0 || totalRead >= contentLength)
			{
				return (0, num2);
			}
			oldBytes = num2;
		}
		if (contentLength != long.MaxValue && contentLength - totalRead < size)
		{
			size = (int)(contentLength - totalRead);
		}
		if (read_eof)
		{
			contentLength = totalRead;
			return (oldBytes, 0);
		}
		int num3 = await InnerReadAsync(buffer, offset, size, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (num3 <= 0)
		{
			read_eof = true;
			contentLength = totalRead;
			return (oldBytes, 0);
		}
		totalRead += num3;
		return (oldBytes, num3);
	}

	internal async Task<int> InnerReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		base.Operation.ThrowIfDisposed(cancellationToken);
		int nbytes = 0;
		bool done = false;
		if (!ChunkedRead || (!ChunkStream.DataAvailable && ChunkStream.WantMore))
		{
			nbytes = await base.InnerStream.ReadAsync(buffer, offset, size, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!ChunkedRead)
			{
				return nbytes;
			}
			done = nbytes == 0;
		}
		try
		{
			ChunkStream.WriteAndReadBack(buffer, offset, size, ref nbytes);
			if (!done && nbytes == 0 && ChunkStream.WantMore)
			{
				nbytes = await EnsureReadAsync(buffer, offset, size, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (Exception ex)
		{
			if (ex is WebException || ex is OperationCanceledException)
			{
				throw;
			}
			throw new WebException("Invalid chunked data.", ex, WebExceptionStatus.ServerProtocolViolation, null);
		}
		if ((done || nbytes == 0) && ChunkStream.ChunkLeft != 0)
		{
			throw new WebException("Read error", null, WebExceptionStatus.ReceiveFailure, null);
		}
		return nbytes;
	}

	private async Task<int> EnsureReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		byte[] morebytes = null;
		int nbytes;
		for (nbytes = 0; nbytes == 0; nbytes += ChunkStream.Read(buffer, offset + nbytes, size - nbytes))
		{
			if (!ChunkStream.WantMore)
			{
				break;
			}
			if (cancellationToken.IsCancellationRequested)
			{
				break;
			}
			int num = ChunkStream.ChunkLeft;
			if (num <= 0)
			{
				num = 1024;
			}
			else if (num > 16384)
			{
				num = 16384;
			}
			if (morebytes == null || morebytes.Length < num)
			{
				morebytes = new byte[num];
			}
			int num2 = await base.InnerStream.ReadAsync(morebytes, 0, num, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num2 <= 0)
			{
				return 0;
			}
			ChunkStream.Write(morebytes, 0, num2);
		}
		return nbytes;
	}

	private bool CheckAuthHeader(string headerName)
	{
		string text = Headers[headerName];
		if (text != null)
		{
			return text.IndexOf("NTLM", StringComparison.Ordinal) != -1;
		}
		return false;
	}

	private bool IsNtlmAuth()
	{
		if (base.Request.Proxy != null && !base.Request.Proxy.IsBypassed(base.Request.Address) && CheckAuthHeader("Proxy-Authenticate"))
		{
			return true;
		}
		return CheckAuthHeader("WWW-Authenticate");
	}

	private async Task Initialize(BufferOffsetSize buffer, CancellationToken cancellationToken)
	{
		string text = Headers["Transfer-Encoding"];
		bool num = text != null && text.IndexOf("chunked", StringComparison.OrdinalIgnoreCase) != -1;
		string text2 = Headers["Content-Length"];
		if (!num && !string.IsNullOrEmpty(text2))
		{
			if (!long.TryParse(text2, out contentLength))
			{
				contentLength = long.MaxValue;
			}
		}
		else
		{
			contentLength = long.MaxValue;
		}
		if (Version == HttpVersion.Version11 && RequestStream.KeepAlive)
		{
			KeepAlive = true;
			string text3 = Headers[base.ServicePoint.UsesProxy ? "Proxy-Connection" : "Connection"];
			if (text3 != null)
			{
				text3 = text3.ToLower();
				KeepAlive = text3.IndexOf("keep-alive", StringComparison.Ordinal) != -1;
				if (text3.IndexOf("close", StringComparison.Ordinal) != -1)
				{
					KeepAlive = false;
				}
			}
		}
		if (!int.TryParse(text2, out stream_length))
		{
			stream_length = -1;
		}
		string me = "WebResponseStream.Initialize()";
		string text4 = null;
		if (ExpectContent)
		{
			text4 = Headers["Transfer-Encoding"];
		}
		ChunkedRead = text4 != null && text4.IndexOf("chunked", StringComparison.OrdinalIgnoreCase) != -1;
		if (!ChunkedRead)
		{
			readBuffer = buffer;
			try
			{
				if (contentLength > 0 && readBuffer.Size >= contentLength && !IsNtlmAuth())
				{
					await ReadAllAsync(resending: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (Exception error)
			{
				throw GetReadException(WebExceptionStatus.ReceiveFailure, error, me);
			}
		}
		else if (ChunkStream == null)
		{
			try
			{
				ChunkStream = new MonoChunkStream(buffer.Buffer, buffer.Offset, buffer.Offset + buffer.Size, Headers);
			}
			catch (Exception error2)
			{
				throw GetReadException(WebExceptionStatus.ServerProtocolViolation, error2, me);
			}
		}
		else
		{
			ChunkStream.ResetBuffer();
			try
			{
				ChunkStream.Write(buffer.Buffer, buffer.Offset, buffer.Size);
			}
			catch (Exception error3)
			{
				throw GetReadException(WebExceptionStatus.ServerProtocolViolation, error3, me);
			}
		}
		if (ExpectContent)
		{
			return;
		}
		if (!closed && !nextReadCalled)
		{
			if (contentLength == long.MaxValue)
			{
				contentLength = 0L;
			}
			nextReadCalled = true;
		}
		base.Operation.CompleteResponseRead(ok: true);
	}

	internal async Task ReadAllAsync(bool resending, CancellationToken cancellationToken)
	{
		if (read_eof || totalRead >= contentLength || nextReadCalled)
		{
			if (!nextReadCalled)
			{
				nextReadCalled = true;
				base.Operation.CompleteResponseRead(ok: true);
			}
			return;
		}
		Task timeoutTask = Task.Delay(ReadTimeout);
		WebCompletionSource completion = new WebCompletionSource();
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			WebCompletionSource webCompletionSource = Interlocked.CompareExchange(ref pendingRead, completion, null);
			if (webCompletionSource == null)
			{
				break;
			}
			Task<bool> task = webCompletionSource.WaitForCompletion(throwOnError: true);
			if (await Task.WhenAny(task, timeoutTask).ConfigureAwait(continueOnCapturedContext: false) == timeoutTask)
			{
				throw new WebException("The operation has timed out.", WebExceptionStatus.Timeout);
			}
		}
		cancellationToken.ThrowIfCancellationRequested();
		try
		{
			if (totalRead >= contentLength)
			{
				return;
			}
			if (contentLength == long.MaxValue && !ChunkedRead)
			{
				if (resending)
				{
					Close();
					return;
				}
				KeepAlive = false;
			}
			if (contentLength == long.MaxValue)
			{
				MemoryStream ms = new MemoryStream();
				BufferOffsetSize buffer = null;
				if (readBuffer != null && readBuffer.Size > 0)
				{
					ms.Write(readBuffer.Buffer, readBuffer.Offset, readBuffer.Size);
					readBuffer.Offset = 0;
					readBuffer.Size = readBuffer.Buffer.Length;
					if (readBuffer.Buffer.Length >= 8192)
					{
						buffer = readBuffer;
					}
				}
				if (buffer == null)
				{
					buffer = new BufferOffsetSize(new byte[8192], copyBuffer: false);
				}
				while (true)
				{
					int num;
					int read = (num = await InnerReadAsync(buffer.Buffer, buffer.Offset, buffer.Size, cancellationToken));
					if (num == 0)
					{
						break;
					}
					ms.Write(buffer.Buffer, buffer.Offset, read);
				}
				int new_size = (int)ms.Length;
				contentLength = new_size;
				readBuffer = new BufferOffsetSize(ms.GetBuffer(), 0, new_size, copyBuffer: false);
			}
			else
			{
				int new_size = (int)(contentLength - totalRead);
				byte[] b = new byte[new_size];
				int readSize = 0;
				if (readBuffer != null && readBuffer.Size > 0)
				{
					readSize = readBuffer.Size;
					if (readSize > new_size)
					{
						readSize = new_size;
					}
					Buffer.BlockCopy(readBuffer.Buffer, readBuffer.Offset, b, 0, readSize);
				}
				int remaining = new_size - readSize;
				int num2 = -1;
				while (remaining > 0 && num2 != 0)
				{
					num2 = await InnerReadAsync(b, readSize, remaining, cancellationToken);
					remaining -= num2;
					readSize += num2;
				}
				readBuffer = new BufferOffsetSize(b, 0, new_size, copyBuffer: false);
			}
			totalRead = 0L;
			nextReadCalled = true;
			completion.TrySetCompleted();
		}
		catch (Exception error)
		{
			completion.TrySetException(error);
			throw;
		}
		finally
		{
			pendingRead = null;
		}
		base.Operation.CompleteResponseRead(ok: true);
	}

	public override Task WriteAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
	{
		return Task.FromException(new NotSupportedException("The stream does not support writing."));
	}

	protected override void Close_internal(ref bool disposed)
	{
		if (!closed && !nextReadCalled)
		{
			nextReadCalled = true;
			if (totalRead >= contentLength)
			{
				disposed = true;
				base.Operation.CompleteResponseRead(ok: true);
			}
			else
			{
				closed = true;
				disposed = true;
				base.Operation.CompleteResponseRead(ok: false);
			}
		}
	}

	private WebException GetReadException(WebExceptionStatus status, Exception error, string where)
	{
		error = GetException(error);
		_ = $"Error getting response stream ({where}): {status}";
		if (error == null)
		{
			return new WebException($"Error getting response stream ({where}): {status}", status);
		}
		if (error is WebException result)
		{
			return result;
		}
		if (base.Operation.Aborted || error is OperationCanceledException || error is ObjectDisposedException)
		{
			return HttpWebRequest.CreateRequestAbortedException();
		}
		return new WebException($"Error getting response stream ({where}): {status} {error.Message}", status, WebExceptionInternalStatus.RequestFatal, error);
	}

	internal async Task InitReadAsync(CancellationToken cancellationToken)
	{
		BufferOffsetSize buffer = new BufferOffsetSize(new byte[4096], copyBuffer: false);
		ReadState state = ReadState.None;
		int position = 0;
		while (true)
		{
			base.Operation.ThrowIfClosedOrDisposed(cancellationToken);
			int num = await base.InnerStream.ReadAsync(buffer.Buffer, buffer.Offset, buffer.Size, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (num == 0)
			{
				throw GetReadException(WebExceptionStatus.ReceiveFailure, null, "ReadDoneAsync2");
			}
			if (num < 0)
			{
				break;
			}
			buffer.Offset += num;
			buffer.Size -= num;
			if (state == ReadState.None)
			{
				try
				{
					int num2 = position;
					if (!GetResponse(buffer, ref position, ref state))
					{
						position = num2;
					}
				}
				catch (Exception error)
				{
					throw GetReadException(WebExceptionStatus.ServerProtocolViolation, error, "ReadDoneAsync4");
				}
			}
			switch (state)
			{
			case ReadState.Aborted:
				throw GetReadException(WebExceptionStatus.RequestCanceled, null, "ReadDoneAsync5");
			case ReadState.Content:
				buffer.Size = buffer.Offset - position;
				buffer.Offset = position;
				try
				{
					base.Operation.ThrowIfDisposed(cancellationToken);
					await Initialize(buffer, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					return;
				}
				catch (Exception error2)
				{
					throw GetReadException(WebExceptionStatus.ReceiveFailure, error2, "ReadDoneAsync6");
				}
			}
			int num3 = num * 2;
			if (num3 > buffer.Size)
			{
				byte[] array = new byte[buffer.Buffer.Length + num3];
				Buffer.BlockCopy(buffer.Buffer, 0, array, 0, buffer.Offset);
				buffer = new BufferOffsetSize(array, buffer.Offset, array.Length - buffer.Offset, copyBuffer: false);
			}
			state = ReadState.None;
			position = 0;
		}
		throw GetReadException(WebExceptionStatus.ServerProtocolViolation, null, "ReadDoneAsync3");
	}

	private bool GetResponse(BufferOffsetSize buffer, ref int pos, ref ReadState state)
	{
		string output = null;
		bool flag = false;
		bool flag2 = false;
		do
		{
			if (state == ReadState.Aborted)
			{
				throw GetReadException(WebExceptionStatus.RequestCanceled, null, "GetResponse");
			}
			if (state == ReadState.None)
			{
				if (!WebConnection.ReadLine(buffer.Buffer, ref pos, buffer.Offset, ref output))
				{
					return false;
				}
				if (output == null)
				{
					flag2 = true;
					continue;
				}
				flag2 = false;
				state = ReadState.Status;
				string[] array = output.Split(' ');
				if (array.Length < 2)
				{
					throw GetReadException(WebExceptionStatus.ServerProtocolViolation, null, "GetResponse");
				}
				if (string.Compare(array[0], "HTTP/1.1", ignoreCase: true) == 0)
				{
					Version = HttpVersion.Version11;
					base.ServicePoint.SetVersion(HttpVersion.Version11);
				}
				else
				{
					Version = HttpVersion.Version10;
					base.ServicePoint.SetVersion(HttpVersion.Version10);
				}
				StatusCode = (HttpStatusCode)uint.Parse(array[1]);
				if (array.Length >= 3)
				{
					StatusDescription = string.Join(" ", array, 2, array.Length - 2);
				}
				else
				{
					StatusDescription = string.Empty;
				}
				if (pos >= buffer.Offset)
				{
					return true;
				}
			}
			flag2 = false;
			if (state != ReadState.Status)
			{
				continue;
			}
			state = ReadState.Headers;
			Headers = new WebHeaderCollection();
			List<string> list = new List<string>();
			bool flag3 = false;
			while (!flag3 && WebConnection.ReadLine(buffer.Buffer, ref pos, buffer.Offset, ref output))
			{
				if (output == null)
				{
					flag3 = true;
				}
				else if (output.Length > 0 && (output[0] == ' ' || output[0] == '\t'))
				{
					int num = list.Count - 1;
					if (num < 0)
					{
						break;
					}
					string value = list[num] + output;
					list[num] = value;
				}
				else
				{
					list.Add(output);
				}
			}
			if (!flag3)
			{
				return false;
			}
			foreach (string item in list)
			{
				int num2 = item.IndexOf(':');
				if (num2 == -1)
				{
					throw new ArgumentException("no colon found", "header");
				}
				string name = item.Substring(0, num2);
				string value2 = item.Substring(num2 + 1).Trim();
				if (WebHeaderCollection.AllowMultiValues(name))
				{
					Headers.AddInternal(name, value2);
				}
				else
				{
					Headers.SetInternal(name, value2);
				}
			}
			if (StatusCode == HttpStatusCode.Continue)
			{
				base.ServicePoint.SendContinue = true;
				if (pos >= buffer.Offset)
				{
					return true;
				}
				if (base.Request.ExpectContinue)
				{
					base.Request.DoContinueDelegate((int)StatusCode, Headers);
					base.Request.ExpectContinue = false;
				}
				state = ReadState.None;
				flag = true;
				continue;
			}
			state = ReadState.Content;
			return true;
		}
		while (flag2 || flag);
		throw GetReadException(WebExceptionStatus.ServerProtocolViolation, null, "GetResponse");
	}
}
