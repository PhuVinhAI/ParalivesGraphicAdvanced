using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class StoryCardHand
{
	public ulong GUID;

	[TranslatedText("StoryCardHand_", "")]
	public string DisplayName;

	[Header("Content of hand")]
	public StoryCardHandPackOffering[] Packs;

	public int NumberOfCardsOrPackOffered = 3;

	public int HowManyCardsOrPackCanBePicked = 1;

	[Header("Requirements to offer this hand")]
	public ContextRequirement[] Requirements;

	[Header("Extra settings")]
	public bool CanSkip = true;
}
