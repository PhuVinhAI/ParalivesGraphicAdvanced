using Setting;
using UnityEngine;

public class GetRandomValueEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.RandomSeedType != PickSeedType.PureRandom)
		{
			if (data.CharacterGUID != 0L)
			{
				Random.InitState(_assetManager.GetCharacter(data.CharacterGUID).Data.GetRandomSeed(requirement.RandomSeedType));
			}
			else if (data.ItemInstanceID != 0 && requirement.RandomSeedType == PickSeedType.ItemInstanceIDPlusDay)
			{
				Random.InitState(data.ItemInstanceID + ParaTime.Day);
			}
			else if (requirement.RandomSeedType == PickSeedType.DayIndexSeed)
			{
				Random.InitState(ParaTime.Day);
			}
		}
		float value = Random.Range(0f, 1f);
		Random.InitState(ParaTime.DateTimeNowTicks);
		return ComparaisonService.Compare(requirement.Rule, value, requirement.Value);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return "Random value between 0 and 1 is " + requirement.Rule.ToString() + " " + requirement.Value;
	}
}
