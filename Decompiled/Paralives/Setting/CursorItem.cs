using Unity.Mathematics;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CursorItem
{
	public ulong GUID;

	public string DisplayName;

	[AssetInspector(AssetType.Texture)]
	public ulong Texture;

	public float2 Hotspot;

	public CursorMode CursorMode;
}
