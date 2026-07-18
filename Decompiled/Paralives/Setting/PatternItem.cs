using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class PatternItem
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong TextureGUID;

	public Vector2 PatternTiling = Vector2.one;

	public ulong SwatchGroup;

	public int NbColors;

	public bool OverrideColors;
}
