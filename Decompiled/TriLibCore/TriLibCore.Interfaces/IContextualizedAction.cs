namespace TriLibCore.Interfaces;

public interface IContextualizedAction
{
	bool Completed { get; }

	void Invoke();

	AssetLoaderContext GetContext();
}
