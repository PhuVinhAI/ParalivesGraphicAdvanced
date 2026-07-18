using UnityEngine;

namespace Setting;

public class Storytellers : SettingBase
{
	public Storyteller[] AllStorytellers;

	[Header("Settings")]
	public bool AskToPickStorytellerWhenStartingANewGame;

	[SettingItemReference(typeof(Storytellers), "AllStorytellers", true)]
	public ulong DefaultStoryteller;

	public StorytellerPortrait[] StorytellerPortraits;

	public Storyteller GetStorytellerByGUID(ulong GUID)
	{
		Storyteller[] allStorytellers = AllStorytellers;
		foreach (Storyteller storyteller in allStorytellers)
		{
			if (storyteller.GUID == GUID)
			{
				return storyteller;
			}
		}
		return null;
	}
}
