using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Terrain3DMeshItem
{
	public ulong GUID;

	public byte UniqueByteIdentifier;

	[TranslatedText("TerrainPaint_", "")]
	public string DisplayName;

	public int TerrainTextureIndex;

	[Tooltip("If false, the mesh will not be rendered on terrain type without tall meshes.")]
	public bool IsTallMesh;

	public Terrain3DMeshVisual[] TerrainVisuals;

	[Header("Audio")]
	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioWhilePainting;

	[SettingItemReference(typeof(Audio), "AudioContainers", true)]
	public ulong AudioEndPainting;

	[SettingItemReference(typeof(Audio), "AudioMaterials", true)]
	public ulong AudioMaterial;

	public string TranslationKey => "TerrainPaint_" + DisplayName;
}
