using System;
using TriLibCore.Interfaces;

namespace TriLibCore.General;

public class ContextualizedError<T> : Exception, IContextualizedError, IAssetLoaderContext
{
	public readonly T ErrorContext;

	public AssetLoaderContext Context { get; set; }

	public ContextualizedError(Exception innerException, T errorContext)
		: base("A contextualized error has occurred.", innerException)
	{
		ErrorContext = errorContext;
	}

	public object GetContext()
	{
		return ErrorContext;
	}

	public Exception GetInnerException()
	{
		return base.InnerException;
	}
}
