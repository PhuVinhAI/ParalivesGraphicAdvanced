using UnityEngine;

namespace Setting;

public class CensoredEffect : SettingBase
{
	public CensoredEffectBoneGroup[] BoneGroups;

	public CensoredEffectRendering[] Rendering;

	[Header("Default censored rendering effect")]
	[SettingItemReference(typeof(CensoredEffect), "Rendering", true)]
	public ulong DefaultRenderingForAnimationCensoring;

	[Header("Censored effect when naked")]
	public CensoredEffectRectangle CensoredEffectRectangleWhenNaked;

	public bool TestNakedRectangle;

	[Header("Test a censored rectangle")]
	public bool TestASpecificRectangle;

	[VisibilityBasedOnBoolField("TestASpecificRectangle", true)]
	public CensoredEffectRectangle CurrentCensoredEffectRectangleToTest;
}
