using System;
using Setting;

public class StorytellerManager
{
	private static readonly Lazy<StorytellerManager> lazy = new Lazy<StorytellerManager>(() => new StorytellerManager());

	public static StorytellerManager Instance => lazy.Value;

	public Storyteller CurrentStoryteller
	{
		get
		{
			Storytellers storytellers = Settings.Get<Storytellers>();
			if (!SavedGameManager.Instance.HasLoadedSavedGame)
			{
				return GetStorytellerByGUID(storytellers.DefaultStoryteller);
			}
			if (!IsUsingCustomStoryteller)
			{
				ulong storyteller = SavedGameManager.Instance.CurrentSavedGame.Data.Storyteller;
				Storyteller storytellerByGUID = GetStorytellerByGUID(storyteller);
				if (storytellerByGUID == null)
				{
					return GetStorytellerByGUID(storytellers.DefaultStoryteller);
				}
				return storytellerByGUID;
			}
			return SavedGameManager.Instance.CurrentSavedGame.Data.CustomStoryteller;
		}
	}

	public bool IsUsingCustomStoryteller
	{
		get
		{
			if (!SavedGameManager.Instance.HasLoadedSavedGame)
			{
				return false;
			}
			return SavedGameManager.Instance.CurrentSavedGame.Data.UsesCustomStoryteller;
		}
	}

	public bool HasCustomStoryteller
	{
		get
		{
			if (!SavedGameManager.Instance.HasLoadedSavedGame)
			{
				return false;
			}
			Storyteller customStoryteller = SavedGameManager.Instance.CurrentSavedGame.Data.CustomStoryteller;
			if (customStoryteller != null)
			{
				return customStoryteller.GUID != 0;
			}
			return false;
		}
	}

	public Storyteller GetStorytellerByGUID(ulong guid)
	{
		Storyteller[] allStorytellers = Settings.Get<Storytellers>().AllStorytellers;
		foreach (Storyteller storyteller in allStorytellers)
		{
			if (storyteller.GUID == guid)
			{
				return storyteller;
			}
		}
		return null;
	}

	public StorytellerPortrait GetStorytellerPortraitByGUID(ulong guid)
	{
		StorytellerPortrait[] storytellerPortraits = Settings.Get<Storytellers>().StorytellerPortraits;
		foreach (StorytellerPortrait storytellerPortrait in storytellerPortraits)
		{
			if (storytellerPortrait.GUID == guid)
			{
				return storytellerPortrait;
			}
		}
		return null;
	}

	public bool IsPackBannedByTheCurrentStoryteller(ulong packGUID)
	{
		Storyteller currentStoryteller = CurrentStoryteller;
		if (currentStoryteller.BannedPacks == null)
		{
			return false;
		}
		UlongAndGuid[] bannedPacks = currentStoryteller.BannedPacks;
		for (int i = 0; i < bannedPacks.Length; i++)
		{
			if (bannedPacks[i] == packGUID)
			{
				return true;
			}
		}
		return false;
	}
}
