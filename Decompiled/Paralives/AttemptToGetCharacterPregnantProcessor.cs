using System.Collections.Generic;
using Setting;

public class AttemptToGetCharacterPregnantProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		SocialGroup characterCurrentSocialGroup = SocialGroupManager.Instance.GetCharacterCurrentSocialGroup(data.CharacterGUID);
		ulong num = 0uL;
		using (List<ulong>.Enumerator enumerator = characterCurrentSocialGroup.CharactersInGroup.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				ulong current = enumerator.Current;
				if (current == data.CharacterGUID)
				{
					return _errorResult;
				}
				num = current;
			}
		}
		if (data.CharacterGUID == 0L || num == 0L)
		{
			return _errorResult;
		}
		Pregnancy pregnancy = Settings.Get<Pregnancy>();
		PersonalityManager instance = PersonalityManager.Instance;
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(num);
		ulong characterGettingPregnantGUID = 0uL;
		ulong impregnatingCharacterGUID = 0uL;
		if (instance.CharacterHasTrait(character, pregnancy.CanGetPregnant))
		{
			characterGettingPregnantGUID = data.CharacterGUID;
		}
		else if (instance.CharacterHasTrait(character, pregnancy.CanGetOthersPregnant))
		{
			impregnatingCharacterGUID = data.CharacterGUID;
		}
		if (instance.CharacterHasTrait(character2, pregnancy.CanGetPregnant))
		{
			characterGettingPregnantGUID = num;
		}
		else if (instance.CharacterHasTrait(character2, pregnancy.CanGetOthersPregnant))
		{
			impregnatingCharacterGUID = num;
		}
		PregnancyManager.Instance.AttemptToGetCharacterPregnant(characterGettingPregnantGUID, impregnatingCharacterGUID);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		return "Attempt To Get Other Character In Group Pregnant";
	}
}
