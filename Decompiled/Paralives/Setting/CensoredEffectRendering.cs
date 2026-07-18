using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class CensoredEffectRendering
{
	public ulong GUID;

	public string DisplayName;

	public bool Enabled = true;

	[Header("Rendering")]
	[AssetInspector(AssetType.Mesh)]
	public ulong Mesh;

	[AssetInspector(AssetType.Texture)]
	public ulong Texture;

	[VisibilityBasedOnUndefinedUlongField("Texture", false)]
	public bool PreserveTextureAspect = true;

	[VisibilityBasedOnUndefinedUlongField("Texture", true)]
	public bool PreserveMeshAspect;

	public Color Color;

	public ShaderType Shader;

	[VisibilityBasedOnEnumField("Shader", 202, false, false)]
	public float PixelSize = 35f;

	[VisibilityBasedOnEnumField("Shader", 300, false, false)]
	public float DoodleWobbleSpeed = 6f;

	[VisibilityBasedOnEnumField("Shader", 300, false, false)]
	public Vector2 DoodleWobbleIntensity = new Vector2(0f, 0.01f);

	[VisibilityBasedOnEnumField("Shader", 300, false, false)]
	public Vector2 DoodleTiling = new Vector2(0.5f, 4f);

	public Vector2 RectangleScale = Vector2.one;

	[Tooltip("If activated, rectangle with scale with the bone defined by NameOfTheBoneToScaleWith in the bone group")]
	public bool ScaleWithBone;
}
