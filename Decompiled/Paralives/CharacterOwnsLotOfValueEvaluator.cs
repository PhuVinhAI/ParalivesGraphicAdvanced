using System.Collections.Generic;

public class CharacterOwnsLotOfValueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		return EvaluateSince(requirement, data).evaluatesTrue;
	}

	public override (bool evaluatesTrue, float progress) EvaluateSince(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(character);
		if (ownedLotsOfCharacterHousehold == null)
		{
			return (evaluatesTrue: false, progress: 0f);
		}
		float num = -1f;
		float item = 0f;
		foreach (ulong item2 in ownedLotsOfCharacterHousehold)
		{
			int lotValue = LotManager.Instance.GetLotValue(item2);
			if ((float)lotValue > num)
			{
				num = lotValue;
				item = (float)lotValue / requirement.Value;
			}
			if (ComparaisonService.Compare(requirement.Rule, lotValue, requirement.Value))
			{
				return (evaluatesTrue: true, progress: 1f);
			}
		}
		return (evaluatesTrue: false, progress: item);
	}
}
