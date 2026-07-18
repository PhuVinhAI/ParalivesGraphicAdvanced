using Setting;
using UnityEngine;

public class SuccessChanceEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (data.TogetherCardSuccess == OutcomeResultTypes.Error)
		{
			return true;
		}
		if (requirement.RandomSeedType != PickSeedType.PureRandom)
		{
			Random.InitState(AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.GetRandomSeed(requirement.RandomSeedType));
		}
		bool result = SuccessRateManager.Instance.IsSuccess(requirement.SuccessRateBaseLevel, requirement.SuccessRateModifiers.ToUlongArray(), new SuccessRateData
		{
			CharacterGUID = data.CharacterGUID,
			OtherCharacterGUID = data.OtherCharacterGUID,
			SocialGroupGUID = data.SocialGroupGUID,
			SkinGUID = data.SkinGUID
		});
		Random.InitState(ParaTime.DateTimeNowTicks);
		return result;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		return $"Success Chance With Base {requirement.SuccessRateBaseLevel}%";
	}
}
