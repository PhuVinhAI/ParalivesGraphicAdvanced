public class AudioLoadRequest : RequestBase
{
	public AssetAudio AssetData;

	public bool Async;

	public bool StreamAudio;

	public bool IsDone { get; private set; }
}
