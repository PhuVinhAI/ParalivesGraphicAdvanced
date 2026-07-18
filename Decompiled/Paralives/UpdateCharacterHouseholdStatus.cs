using System.Collections.Generic;

public class UpdateCharacterHouseholdStatus : ParaSystemBase
{
	public override void Update()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame)
		{
			return;
		}
		HouseholdManager.Instance.RefreshPlayerLots();
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		for (int num = charactersInCurrentHousehold.Count - 1; num >= 0; num--)
		{
			if (CharacterManager.Instance.GetCharacterByGUID(charactersInCurrentHousehold[num]) == null)
			{
				charactersInCurrentHousehold.RemoveAt(num);
				HouseholdManager.Instance.CurrentHousehold.IsSaveDirty = true;
			}
		}
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			if (!character.IsDummy && !character.Data.IsDeadOrTakenAway && !character.DoNotLoadVisual)
			{
				character.IsInHousehold = charactersInCurrentHousehold.Contains(character.GUID);
				character.Household = HouseholdManager.Instance.RefreshHousehold(character.GUID);
				character.SocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(character.GUID);
				character.RefreshedCharacterRequirements = false;
			}
		}
	}
}
