using UnityEngine;

namespace Setting;

public class Patterns : SettingBase
{
	public PatternItem[] PatternItems;

	[Header("Pattern UI Data")]
	[SettingItemReference(typeof(Patterns), "PatternItems", true)]
	public ulong DefaultPattern;

	[AssetInspector(AssetType.Texture)]
	public ulong NoPatternIcon;

	[AssetInspector(AssetType.Texture)]
	public ulong OverridePatternIcon;

	public PatternItem GetPatternByGUID(ulong guid)
	{
		PatternItem[] patternItems = PatternItems;
		foreach (PatternItem patternItem in patternItems)
		{
			if (patternItem.GUID == guid)
			{
				return patternItem;
			}
		}
		return GetPatternByGUID(DefaultPattern);
	}
}
