using Unity.Mathematics;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StoryCard
{
	public ulong GUID;

	[TranslatedText("StoryCard_", "")]
	public string DisplayName;

	[TranslatedText("StoryCardDescription_", "DisplayName")]
	public ulong CardDescription;

	public float4 CardDescriptionParameters;

	[SettingItemReference(typeof(StoryCards), "AllStoryCardPacks", true)]
	public ulong Pack;

	public StoryCardTargetType CardType;

	[SettingItemReference(typeof(StoryCards), "AllStoryCardRarities", true)]
	public ulong Rarity;

	public ContextRequirement[] Requirements;

	[VisibilityBasedOnEnumField("CardType", 4, false, false)]
	public ContextRequirement[] RelationRequirements;

	public Outcome[] Outcomes;

	public bool IgnoreGlobalRequirements;
}
