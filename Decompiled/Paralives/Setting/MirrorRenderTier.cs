using System;

namespace Setting;

[Serializable]
[ClassGUID("GUID", "DisplayName", "")]
public class MirrorRenderTier
{
	[AlwaysHidden]
	public ulong GUID;

	public float MaxEligibleDistance;

	public float MaxMirrorCountOnThisTier;

	public int RenderFrameInterval;

	public bool RenderShadows;
}
