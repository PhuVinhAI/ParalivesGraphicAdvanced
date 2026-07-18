using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AssetHouseholdData
{
	public int Money;

	public List<ulong> OwnedLots = new List<ulong>();

	public List<ulong> Characters = new List<ulong>();

	public List<ulong> Collectibles = new List<ulong>();

	public string Biography;

	public ulong IntroStoryBoard;

	public bool CharacterCreatorShouldUnselectThisHouseholdAfterCancellingChanges;

	public Vector3[] PositionsToSetHouseholdCharactersAfterCreatingThemInIntro;

	public bool WasSavedOnce;

	public bool WasPlayedOnce;

	public bool BoughtLotOnce;

	public string HouseholdName;

	public float TimestampCreated;

	public List<AssetLotDataItem> Inventory = new List<AssetLotDataItem>();

	public List<AssetSavedGameStoryCardHandData> StoryCards = new List<AssetSavedGameStoryCardHandData>();

	public bool StoryCardsReady;

	public bool IsInventoryDirty { get; set; } = true;

	public string GetHouseholdName()
	{
		if (!string.IsNullOrEmpty(HouseholdName))
		{
			return HouseholdName;
		}
		if (Characters.Count == 0)
		{
			return TranslationManager.Get("Household_New");
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(Characters[0]);
		if (character == null || character.Data == null)
		{
			return TranslationManager.Get("Household_Null", Characters[0].ToString());
		}
		return TranslationManager.Get("Household_Name", (character.Data.LastName != "") ? character.Data.LastName : character.Data.ShortName);
	}
}
