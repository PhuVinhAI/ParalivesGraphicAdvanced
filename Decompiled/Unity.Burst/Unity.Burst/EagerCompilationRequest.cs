namespace Unity.Burst;

internal readonly struct EagerCompilationRequest(string encodedMethod, string options)
{
	public readonly string EncodedMethod = encodedMethod;

	public readonly string Options = options;
}
