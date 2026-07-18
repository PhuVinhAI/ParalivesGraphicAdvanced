using System;
using TriLibCore.Interfaces;

namespace TriLibCore;

public interface IContextualizedError : IAssetLoaderContext
{
	object GetContext();

	Exception GetInnerException();
}
