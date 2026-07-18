using UnityEngine;

namespace Setting;

public class CharacterSelector : SettingBase
{
	public bool EnableSelector = true;

	[VisibilityBasedOnBoolField("EnableSelector", true)]
	public Vector3 SelectorPosition;

	[VisibilityBasedOnBoolField("EnableSelector", true)]
	public Vector3 SelectorRotation;

	[VisibilityBasedOnBoolField("EnableSelector", true)]
	public Vector3 SelectorScale;

	[VisibilityBasedOnBoolField("EnableSelector", true)]
	[AssetInspector(AssetType.Texture)]
	public ulong Texture;

	[VisibilityBasedOnBoolField("EnableSelector", true)]
	[AssetInspector(AssetType.Mesh)]
	public ulong Mesh;

	[Header("Shader")]
	public ShaderType ShaderType;

	public ShaderLightingMethod ShaderLightingMethod;

	public bool RenderOnTop;

	public bool Transparent;
}
