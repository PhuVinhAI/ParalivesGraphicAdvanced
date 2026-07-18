namespace Setting;

public class CensoredEffectRectangle
{
	[SettingItemReference(typeof(CensoredEffect), "BoneGroups", true)]
	public UlongAndGuid[] BoneGroups;

	public bool UseDefaultCensoredRendering = true;

	[VisibilityBasedOnBoolField("UseDefaultCensoredRendering", false)]
	[SettingItemReference(typeof(CensoredEffect), "Rendering", true)]
	public ulong RenderingEffect;
}
