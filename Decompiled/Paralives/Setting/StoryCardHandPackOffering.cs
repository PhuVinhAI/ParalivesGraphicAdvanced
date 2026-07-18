using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StoryCardHandPackOffering
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(StoryCards), "AllStoryCardPacks", true)]
	public ulong Pack;

	[Header("Chances to offer this pack")]
	public int WeightToOfferPack;

	public int MaxPackInstanceCountInOneHand = 1;

	public int WeightToOfferDirectlyACardInsideThePack;

	public int MaxCardCountFromThatPackInOneHand = 1;

	public ContextRequirement[] SpecificRequirements;
}
