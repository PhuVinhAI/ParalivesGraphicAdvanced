using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Reflection;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http;

/// <summary>The default message handler used by <see cref="T:System.Net.Http.HttpClient" />.</summary>
public class HttpClientHandler : HttpMessageHandler
{
	private static long groupCounter;

	private bool allowAutoRedirect;

	private DecompressionMethods automaticDecompression;

	private CookieContainer cookieContainer;

	private ICredentials credentials;

	private int maxAutomaticRedirections;

	private long maxRequestContentBufferSize;

	private bool preAuthenticate;

	private IWebProxy proxy;

	private bool useCookies;

	private bool useDefaultCredentials;

	private bool useProxy;

	private ClientCertificateOption certificate;

	private bool sentRequest;

	private string connectionGroupName;

	private bool disposed;

	internal TimeSpan? Timeout;

	/// <summary>Gets or sets a value that indicates whether the handler should follow redirection responses.</summary>
	/// <returns>
	///   <see langword="true" /> if the handler should follow redirection responses; otherwise <see langword="false" />. The default value is <see langword="true" />.</returns>
	public bool AllowAutoRedirect
	{
		get
		{
			return allowAutoRedirect;
		}
		set
		{
			EnsureModifiability();
			allowAutoRedirect = value;
		}
	}

	/// <summary>Gets or sets the type of decompression method used by the handler for automatic decompression of the HTTP content response.</summary>
	/// <returns>The automatic decompression method used by the handler.</returns>
	public DecompressionMethods AutomaticDecompression
	{
		get
		{
			return automaticDecompression;
		}
		set
		{
			EnsureModifiability();
			automaticDecompression = value;
		}
	}

	/// <summary>Gets or sets a value that indicates if the certificate is automatically picked from the certificate store or if the caller is allowed to pass in a specific client certificate.</summary>
	/// <returns>The collection of security certificates associated with this handler.</returns>
	public ClientCertificateOption ClientCertificateOptions
	{
		get
		{
			return certificate;
		}
		set
		{
			EnsureModifiability();
			certificate = value;
		}
	}

	/// <summary>Gets or sets the cookie container used to store server cookies by the handler.</summary>
	/// <returns>The cookie container used to store server cookies by the handler.</returns>
	public CookieContainer CookieContainer
	{
		get
		{
			return cookieContainer ?? (cookieContainer = new CookieContainer());
		}
		set
		{
			EnsureModifiability();
			cookieContainer = value;
		}
	}

	/// <summary>Gets or sets authentication information used by this handler.</summary>
	/// <returns>The authentication credentials associated with the handler. The default is <see langword="null" />.</returns>
	public ICredentials Credentials
	{
		get
		{
			return credentials;
		}
		set
		{
			EnsureModifiability();
			credentials = value;
		}
	}

	/// <summary>Gets or sets the maximum number of redirects that the handler follows.</summary>
	/// <returns>The maximum number of redirection responses that the handler follows. The default value is 50.</returns>
	public int MaxAutomaticRedirections
	{
		get
		{
			return maxAutomaticRedirections;
		}
		set
		{
			EnsureModifiability();
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			maxAutomaticRedirections = value;
		}
	}

	/// <summary>Gets or sets the maximum request content buffer size used by the handler.</summary>
	/// <returns>The maximum request content buffer size in bytes. The default value is 2 gigabytes.</returns>
	public long MaxRequestContentBufferSize
	{
		get
		{
			return maxRequestContentBufferSize;
		}
		set
		{
			EnsureModifiability();
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			maxRequestContentBufferSize = value;
		}
	}

	/// <summary>Gets or sets a value that indicates whether the handler sends an Authorization header with the request.</summary>
	/// <returns>
	///   <see langword="true" /> for the handler to send an HTTP Authorization header with requests after authentication has taken place; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
	public bool PreAuthenticate
	{
		get
		{
			return preAuthenticate;
		}
		set
		{
			EnsureModifiability();
			preAuthenticate = value;
		}
	}

	/// <summary>Gets or sets proxy information used by the handler.</summary>
	/// <returns>The proxy information used by the handler. The default value is <see langword="null" />.</returns>
	public IWebProxy Proxy
	{
		get
		{
			return proxy;
		}
		set
		{
			EnsureModifiability();
			if (!UseProxy)
			{
				throw new InvalidOperationException();
			}
			proxy = value;
		}
	}

	/// <summary>Gets a value that indicates whether the handler supports automatic response content decompression.</summary>
	/// <returns>
	///   <see langword="true" /> if the if the handler supports automatic response content decompression; otherwise <see langword="false" />. The default value is <see langword="true" />.</returns>
	public virtual bool SupportsAutomaticDecompression => true;

	/// <summary>Gets a value that indicates whether the handler supports proxy settings.</summary>
	/// <returns>
	///   <see langword="true" /> if the if the handler supports proxy settings; otherwise <see langword="false" />. The default value is <see langword="true" />.</returns>
	public virtual bool SupportsProxy => true;

	/// <summary>Gets a value that indicates whether the handler supports configuration settings for the <see cref="P:System.Net.Http.HttpClientHandler.AllowAutoRedirect" /> and <see cref="P:System.Net.Http.HttpClientHandler.MaxAutomaticRedirections" /> properties.</summary>
	/// <returns>
	///   <see langword="true" /> if the if the handler supports configuration settings for the <see cref="P:System.Net.Http.HttpClientHandler.AllowAutoRedirect" /> and <see cref="P:System.Net.Http.HttpClientHandler.MaxAutomaticRedirections" /> properties; otherwise <see langword="false" />. The default value is <see langword="true" />.</returns>
	public virtual bool SupportsRedirectConfiguration => true;

	/// <summary>Gets or sets a value that indicates whether the handler uses the  <see cref="P:System.Net.Http.HttpClientHandler.CookieContainer" /> property  to store server cookies and uses these cookies when sending requests.</summary>
	/// <returns>
	///   <see langword="true" /> if the if the handler supports uses the  <see cref="P:System.Net.Http.HttpClientHandler.CookieContainer" /> property  to store server cookies and uses these cookies when sending requests; otherwise <see langword="false" />. The default value is <see langword="true" />.</returns>
	public bool UseCookies
	{
		get
		{
			return useCookies;
		}
		set
		{
			EnsureModifiability();
			useCookies = value;
		}
	}

	/// <summary>Gets or sets a value that controls whether default credentials are sent with requests by the handler.</summary>
	/// <returns>
	///   <see langword="true" /> if the default credentials are used; otherwise <see langword="false" />. The default value is <see langword="false" />.</returns>
	public bool UseDefaultCredentials
	{
		get
		{
			return useDefaultCredentials;
		}
		set
		{
			EnsureModifiability();
			useDefaultCredentials = value;
		}
	}

	/// <summary>Gets or sets a value that indicates whether the handler uses a proxy for requests.</summary>
	/// <returns>
	///   <see langword="true" /> if the handler should use a proxy for requests; otherwise <see langword="false" />. The default value is <see langword="true" />.</returns>
	public bool UseProxy
	{
		get
		{
			return useProxy;
		}
		set
		{
			EnsureModifiability();
			useProxy = value;
		}
	}

	/// <summary>Gets or sets a value that indicates whether the certificate is checked against the certificate authority revocation list.</summary>
	/// <returns>
	///   <see langword="true" /> if the certificate revocation list is checked; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.PlatformNotSupportedException">.NET Framework 4.7.1 only: This property is not implemented.</exception>
	public bool CheckCertificateRevocationList
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets the collection of security certificates that are associated requests to the server.</summary>
	/// <returns>The X509CertificateCollection that is presented to the server when performing certificate based client authentication.</returns>
	public X509CertificateCollection ClientCertificates
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>When the default (system) proxy is being used, gets or sets the credentials to submit to the default proxy server for authentication. The default proxy is used only when <see cref="P:System.Net.Http.HttpClientHandler.UseProxy" /> is set to <see langword="true" /> and <see cref="P:System.Net.Http.HttpClientHandler.Proxy" /> is set to <see langword="null" />.</summary>
	/// <returns>The credentials needed to authenticate a request to the default proxy server.</returns>
	public ICredentials DefaultProxyCredentials
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets or sets the maximum number of concurrent connections (per server endpoint) allowed when making requests using an <see cref="T:System.Net.Http.HttpClient" /> object. Note that the limit is per server endpoint, so for example a value of 256 would permit 256 concurrent connections to http://www.adatum.com/ and another 256 to http://www.adventure-works.com/.</summary>
	/// <returns>The maximum number of concurrent connections (per server endpoint) allowed by an <see cref="T:System.Net.Http.HttpClient" /> object.</returns>
	public int MaxConnectionsPerServer
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets or sets the maximum length, in kilobytes (1024 bytes), of the response headers. For example, if the value is 64, then 65536 bytes are allowed for the maximum response headers' length.</summary>
	/// <returns>The maximum length, in kilobytes (1024 bytes), of the response headers.</returns>
	public int MaxResponseHeadersLength
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets a writable dictionary (that is, a map) of custom properties for the <see cref="T:System.Net.Http.HttpClient" /> requests. The dictionary is initialized empty; you can insert and query key-value pairs for your custom handlers and special processing.</summary>
	/// <returns>a writable dictionary of custom properties.</returns>
	public IDictionary<string, object> Properties
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets or sets a callback method to validate the server certificate.</summary>
	/// <returns>A callback method to validate the server certificate.</returns>
	public Func<HttpRequestMessage, X509Certificate2, X509Chain, SslPolicyErrors, bool> ServerCertificateCustomValidationCallback
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Gets or sets the TLS/SSL protocol used by the <see cref="T:System.Net.Http.HttpClient" /> objects managed by the HttpClientHandler object.</summary>
	/// <returns>One of the values defined in the <see cref="T:System.Security.Authentication.SslProtocols" /> enumeration.</returns>
	/// <exception cref="T:System.PlatformNotSupportedException">.NET Framework 4.7.1 only: This property is not implemented.</exception>
	public SslProtocols SslProtocols
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	/// <summary>Creates an instance of a <see cref="T:System.Net.Http.HttpClientHandler" /> class.</summary>
	public HttpClientHandler()
	{
		allowAutoRedirect = true;
		maxAutomaticRedirections = 50;
		maxRequestContentBufferSize = 2147483647L;
		useCookies = true;
		useProxy = true;
		connectionGroupName = "HttpClientHandler" + Interlocked.Increment(ref groupCounter);
	}

	internal void EnsureModifiability()
	{
		if (sentRequest)
		{
			throw new InvalidOperationException("This instance has already started one or more requests. Properties can only be modified before sending the first request.");
		}
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:System.Net.Http.HttpClientHandler" /> and optionally disposes of the managed resources.</summary>
	/// <param name="disposing">
	///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to releases only unmanaged resources.</param>
	protected override void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			Volatile.Write(ref disposed, value: true);
			ServicePointManager.CloseConnectionGroup(connectionGroupName);
		}
		base.Dispose(disposing);
	}

	internal virtual HttpWebRequest CreateWebRequest(HttpRequestMessage request)
	{
		HttpWebRequest httpWebRequest = new HttpWebRequest(request.RequestUri);
		httpWebRequest.ThrowOnError = false;
		httpWebRequest.AllowWriteStreamBuffering = false;
		httpWebRequest.ConnectionGroupName = connectionGroupName;
		httpWebRequest.Method = request.Method.Method;
		httpWebRequest.ProtocolVersion = request.Version;
		if (httpWebRequest.ProtocolVersion == HttpVersion.Version10)
		{
			httpWebRequest.KeepAlive = request.Headers.ConnectionKeepAlive;
		}
		else
		{
			httpWebRequest.KeepAlive = request.Headers.ConnectionClose != true;
		}
		if (allowAutoRedirect)
		{
			httpWebRequest.AllowAutoRedirect = true;
			httpWebRequest.MaximumAutomaticRedirections = maxAutomaticRedirections;
		}
		else
		{
			httpWebRequest.AllowAutoRedirect = false;
		}
		httpWebRequest.AutomaticDecompression = automaticDecompression;
		httpWebRequest.PreAuthenticate = preAuthenticate;
		if (useCookies)
		{
			httpWebRequest.CookieContainer = CookieContainer;
		}
		if (useDefaultCredentials)
		{
			httpWebRequest.UseDefaultCredentials = true;
		}
		else
		{
			httpWebRequest.Credentials = credentials;
		}
		if (useProxy)
		{
			httpWebRequest.Proxy = proxy;
		}
		else
		{
			httpWebRequest.Proxy = null;
		}
		httpWebRequest.ServicePoint.Expect100Continue = request.Headers.ExpectContinue == true;
		if (Timeout.HasValue)
		{
			httpWebRequest.Timeout = (int)Timeout.Value.TotalMilliseconds;
		}
		WebHeaderCollection headers = httpWebRequest.Headers;
		foreach (KeyValuePair<string, IEnumerable<string>> header in request.Headers)
		{
			IEnumerable<string> enumerable = header.Value;
			if (header.Key == "Host")
			{
				httpWebRequest.Host = request.Headers.Host;
				continue;
			}
			if (header.Key == "Transfer-Encoding")
			{
				enumerable = enumerable.Where((string l) => l != "chunked");
			}
			string singleHeaderString = HttpHeaders.GetSingleHeaderString(header.Key, enumerable);
			if (singleHeaderString != null)
			{
				headers.AddInternal(header.Key, singleHeaderString);
			}
		}
		return httpWebRequest;
	}

	private HttpResponseMessage CreateResponseMessage(HttpWebResponse wr, HttpRequestMessage requestMessage, CancellationToken cancellationToken)
	{
		HttpResponseMessage httpResponseMessage = new HttpResponseMessage(wr.StatusCode);
		httpResponseMessage.RequestMessage = requestMessage;
		httpResponseMessage.ReasonPhrase = wr.StatusDescription;
		httpResponseMessage.Content = new StreamContent(wr.GetResponseStream(), cancellationToken);
		WebHeaderCollection headers = wr.Headers;
		for (int i = 0; i < headers.Count; i++)
		{
			string key = headers.GetKey(i);
			string[] values = headers.GetValues(i);
			HttpHeaders httpHeaders = ((HttpHeaders.GetKnownHeaderKind(key) != HttpHeaderKind.Content) ? ((HttpHeaders)httpResponseMessage.Headers) : ((HttpHeaders)httpResponseMessage.Content.Headers));
			httpHeaders.TryAddWithoutValidation(key, values);
		}
		requestMessage.RequestUri = wr.ResponseUri;
		return httpResponseMessage;
	}

	private static bool MethodHasBody(HttpMethod method)
	{
		switch (method.Method)
		{
		case "HEAD":
		case "GET":
		case "MKCOL":
		case "CONNECT":
		case "TRACE":
			return false;
		default:
			return true;
		}
	}

	/// <summary>Creates an instance of  <see cref="T:System.Net.Http.HttpResponseMessage" /> based on the information provided in the <see cref="T:System.Net.Http.HttpRequestMessage" /> as an operation that will not block.</summary>
	/// <param name="request">The HTTP request message.</param>
	/// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
	/// <returns>The task object representing the asynchronous operation.</returns>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="request" /> was <see langword="null" />.</exception>
	protected internal override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (disposed)
		{
			throw new ObjectDisposedException(GetType().ToString());
		}
		FieldInfo field = typeof(CancellationToken).GetField("m_source", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
		CancellationTokenSource obj = (CancellationTokenSource)field.GetValue(cancellationToken);
		field = typeof(CancellationTokenSource).GetField("m_timer", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
		Timer timer = (Timer)field.GetValue(obj);
		if (timer != null)
		{
			field = typeof(Timer).GetField("due_time_ms", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
			Timeout = TimeSpan.FromMilliseconds((long)field.GetValue(timer));
		}
		Volatile.Write(ref sentRequest, value: true);
		HttpWebRequest wrequest = CreateWebRequest(request);
		HttpWebResponse wresponse = null;
		try
		{
			using (cancellationToken.Register(delegate(object l)
			{
				((HttpWebRequest)l).Abort();
			}, wrequest))
			{
				HttpContent content = request.Content;
				if (content != null)
				{
					WebHeaderCollection headers = wrequest.Headers;
					foreach (KeyValuePair<string, IEnumerable<string>> header in content.Headers)
					{
						foreach (string item in header.Value)
						{
							headers.AddInternal(header.Key, item);
						}
					}
					if (request.Headers.TransferEncodingChunked == true)
					{
						wrequest.SendChunked = true;
					}
					else
					{
						long? contentLength = content.Headers.ContentLength;
						if (contentLength.HasValue)
						{
							wrequest.ContentLength = contentLength.Value;
						}
						else
						{
							if (MaxRequestContentBufferSize == 0L)
							{
								throw new InvalidOperationException("The content length of the request content can't be determined. Either set TransferEncodingChunked to true, load content into buffer, or set MaxRequestContentBufferSize.");
							}
							await content.LoadIntoBufferAsync(MaxRequestContentBufferSize).ConfigureAwait(continueOnCapturedContext: false);
							wrequest.ContentLength = content.Headers.ContentLength.Value;
						}
					}
					wrequest.ResendContentFactory = content.CopyToAsync;
					using Stream stream = await wrequest.GetRequestStreamAsync().ConfigureAwait(continueOnCapturedContext: false);
					await request.Content.CopyToAsync(stream).ConfigureAwait(continueOnCapturedContext: false);
				}
				else if (MethodHasBody(request.Method))
				{
					wrequest.ContentLength = 0L;
				}
				wresponse = (HttpWebResponse)(await wrequest.GetResponseAsync().ConfigureAwait(continueOnCapturedContext: false));
			}
		}
		catch (WebException ex)
		{
			if (ex.Status != WebExceptionStatus.RequestCanceled)
			{
				throw new HttpRequestException("An error occurred while sending the request", ex);
			}
		}
		catch (IOException inner)
		{
			throw new HttpRequestException("An error occurred while sending the request", inner);
		}
		if (cancellationToken.IsCancellationRequested)
		{
			TaskCompletionSource<HttpResponseMessage> taskCompletionSource = new TaskCompletionSource<HttpResponseMessage>();
			taskCompletionSource.SetCanceled();
			return await taskCompletionSource.Task;
		}
		return CreateResponseMessage(wresponse, request, cancellationToken);
	}
}
