namespace Setting;

public class ParaColorLookup
{
	[AssetInspector(AssetType.Texture)]
	public ulong LookupTexture;

	[Slider(0f, 1f)]
	[Round(3)]
	public float Contribution = 1f;
}
