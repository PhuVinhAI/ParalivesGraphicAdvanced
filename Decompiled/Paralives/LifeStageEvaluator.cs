using Setting;

public class LifeStageEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		LifeStage lifeStageByGUID = LifeStageManager.Instance.Setting.GetLifeStageByGUID(requirement.LifeStage);
		if (lifeStageByGUID == null)
		{
			return false;
		}
		if (requirement.Rule == ComparaisonOperator.Equal)
		{
			LifeStage nextLifeStage = LifeStageManager.Instance.GetNextLifeStage(lifeStageByGUID);
			if (nextLifeStage != null && character.Data.Age >= (float)lifeStageByGUID.StartAge && character.Data.Age < (float)nextLifeStage.StartAge)
			{
				return true;
			}
		}
		return ComparaisonService.Compare(requirement.Rule, character.Data.Age, lifeStageByGUID.StartAge);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		if (requirement.LifeStage == 0L)
		{
			return $"Character age is {requirement.Rule} [No lifeStage set] [no age]";
		}
		LifeStage lifeStageByGUID = Settings.Get<LifeStages>().GetLifeStageByGUID(requirement.LifeStage);
		if (lifeStageByGUID == null)
		{
			return $"Character age is {requirement.Rule} [lifeStage null] [no age]";
		}
		if (requirement.Rule == ComparaisonOperator.Equal)
		{
			LifeStage nextLifeStage = LifeStageManager.Instance.GetNextLifeStage(lifeStageByGUID);
			if (nextLifeStage != null)
			{
				return $"Character age is [{lifeStageByGUID.DisplayName}] so between [{lifeStageByGUID.StartAge}] and [{nextLifeStage.StartAge}]";
			}
			return $"Character age is [{lifeStageByGUID.DisplayName}] so between [{lifeStageByGUID.StartAge}] and [no age after]";
		}
		return $"Character age is {requirement.Rule} [{lifeStageByGUID.DisplayName}] [age {lifeStageByGUID.StartAge}]";
	}
}
