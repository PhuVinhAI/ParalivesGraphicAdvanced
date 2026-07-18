using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "Name", "")]
public class FloatingTextBackplates
{
	public ulong GUID;

	public string Name;

	[AssetInspector(AssetType.Texture)]
	public ulong SpriteGUID;

	public Color SpriteColor = Color.white;

	public float SpriteSize = 1f;
}
