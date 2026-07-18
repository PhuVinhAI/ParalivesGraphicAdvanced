using Setting;
using UnityEngine;

public class UpdateCharacterWants : ParaSystemBase
{
	private bool GetWantProgress(ContextRequirement[] requirements, ConditionEvaluation evaluationCondition, AssetCharacterWantData wantData, bool wantFulfilled, AssetCharacter characterAsset, bool wantProgressIsSharedByHousehold = false, bool addProgressValues = false)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		foreach (ContextRequirement contextRequirement in requirements)
		{
			if ((contextRequirement.Skill == 0L || contextRequirement.Skill != wantData.SkillGUID) && wantData.SkillGUID != 0L)
			{
				contextRequirement.Skill = wantData.SkillGUID;
			}
			if ((contextRequirement.ItemSkin == 0L || contextRequirement.ItemSkin != wantData.SkinGUID) && wantData.SkinGUID != 0L)
			{
				contextRequirement.ItemSkin = wantData.SkinGUID;
			}
			if ((contextRequirement.CatalogueItem == 0L || contextRequirement.CatalogueItem != wantData.CatalogueGUID) && wantData.CatalogueGUID != 0L)
			{
				contextRequirement.CatalogueItem = wantData.CatalogueGUID;
			}
			foreach (ulong character in characterAsset.Household.Data.Characters)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(character);
				if (characterByGUID.IsDummy || characterByGUID.Data.IsDead || (!wantProgressIsSharedByHousehold && characterByGUID.GUID != characterAsset.GUID))
				{
					continue;
				}
				(bool, float) tuple = ContextEvaluationManager.Instance.EvaluateSince(contextRequirement, new ContextData
				{
					TimeSince = wantData.Timestamp,
					CharacterGUID = characterByGUID.GUID,
					OtherCharacterGUID = wantData.CharacterTargetGUID
				});
				if (addProgressValues)
				{
					num3 = 1;
					num += tuple.Item2;
					num2 = ((contextRequirement.Value > 0f) ? contextRequirement.Value : contextRequirement.MinutesValue);
					continue;
				}
				if (evaluationCondition == ConditionEvaluation.All)
				{
					num3++;
					wantFulfilled &= tuple.Item1;
					num += tuple.Item2;
					num2 = ((!(contextRequirement.Value > 0f)) ? ((!(contextRequirement.MinutesValue > 0f)) ? (num2 + 1f) : (num2 + contextRequirement.MinutesValue)) : (num2 + contextRequirement.Value));
					continue;
				}
				wantFulfilled |= tuple.Item1;
				if (tuple.Item2 >= num)
				{
					num3 = 1;
					num = (wantProgressIsSharedByHousehold ? (num + tuple.Item2) : tuple.Item2);
					num2 = ((contextRequirement.Value > 0f) ? contextRequirement.Value : contextRequirement.MinutesValue);
				}
			}
		}
		wantData.Progress = num / (float)num3;
		wantData.Goal = num2;
		if (addProgressValues)
		{
			wantFulfilled = wantData.Progress >= 1f;
		}
		return wantFulfilled;
	}

	private bool GetWantProgress(Want want, AssetCharacterWantData wantData, bool wantFulfilled, AssetCharacter characterAsset)
	{
		return GetWantProgress(want.FulfillmentRequirements, want.RequirementsCondition, wantData, wantFulfilled, characterAsset);
	}

	public override void Update()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		for (int i = 0; i < HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count; i++)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(HouseholdManager.Instance.CurrentHousehold.Data.Characters[i]);
			if (character == null || character.Data.IsDeadOrTakenAway)
			{
				continue;
			}
			if (!LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character).HasWants)
			{
				character.Data.Wants.Clear();
			}
			for (int num = character.Data.Wants.Count - 1; num >= 0; num--)
			{
				AssetCharacterWantData assetCharacterWantData = character.Data.Wants[num];
				if (assetCharacterWantData.Status != AssetCharacterWantStatus.Active && assetCharacterWantData.ClearTimestamp < Time.unscaledTime)
				{
					character.Data.Wants.RemoveAt(num);
				}
			}
		}
		if (ParaTime.IsPaused)
		{
			return;
		}
		Wants wants = Settings.Get<Wants>();
		Goals goals = Settings.Get<Goals>();
		for (int j = 0; j < HouseholdManager.Instance.CurrentHousehold.Data.Characters.Count; j++)
		{
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(HouseholdManager.Instance.CurrentHousehold.Data.Characters[j]);
			if (character2 == null || character2.Data.IsDeadOrTakenAway)
			{
				continue;
			}
			for (int num2 = character2.Data.Wants.Count - 1; num2 >= 0; num2--)
			{
				AssetCharacterWantData assetCharacterWantData2 = character2.Data.Wants[num2];
				if (assetCharacterWantData2.Status == AssetCharacterWantStatus.Active)
				{
					Want wantByGUID = wants.GetWantByGUID(assetCharacterWantData2.WantGUID);
					if (wantByGUID == null)
					{
						character2.Data.Wants.RemoveAt(num2);
					}
					else
					{
						bool wantFulfilled = wantByGUID.RequirementsCondition == ConditionEvaluation.All;
						MemoryManager.Instance.WriteMemory(character2, MemoryLogType.Want, new MemoryData
						{
							WantGUID = assetCharacterWantData2.WantGUID
						});
						if (wantByGUID.WantType == WantTypes.Reaction)
						{
							WantsManager.Instance.CompleteWant(character2, num2);
						}
						else if (wantByGUID.FulfillmentRequirements != null && wantByGUID.FulfillmentRequirements.Length != 0)
						{
							if (wantByGUID.CanBeFailed && ContextEvaluationManager.Instance.EvaluateSince(wantByGUID.FailRequirement, new ContextData
							{
								TimeSince = assetCharacterWantData2.Timestamp,
								CharacterGUID = character2.GUID,
								OtherCharacterGUID = assetCharacterWantData2.CharacterTargetGUID
							}).evaluatesTrue)
							{
								WantsManager.Instance.FailWant(character2, num2);
							}
							else if (GetWantProgress(wantByGUID, assetCharacterWantData2, wantFulfilled, character2))
							{
								WantsManager.Instance.CompleteWant(character2, num2);
							}
						}
					}
				}
			}
			for (int k = 0; k < character2.Data.GoalsSaveData.Count; k++)
			{
				AssetCharacterGoalData assetCharacterGoalData = character2.Data.GoalsSaveData[k];
				Goal goalByGUID = Settings.Get<Goals>().GetGoalByGUID(assetCharacterGoalData.GoalGUID);
				if (goalByGUID == null)
				{
					continue;
				}
				bool isHouseholdGoal = goalByGUID.IsHouseholdGoal;
				for (int l = 0; l < assetCharacterGoalData.Objectives.Count; l++)
				{
					AssetCharacterGoalObjectiveData assetCharacterGoalObjectiveData = assetCharacterGoalData.Objectives[l];
					if (assetCharacterGoalObjectiveData.WantData == null)
					{
						continue;
					}
					AssetCharacterWantData wantData = assetCharacterGoalObjectiveData.WantData;
					if (wantData.Status != AssetCharacterWantStatus.Completed)
					{
						GoalObjective goalObjectiveByGUID = goals.GetGoalObjectiveByGUID(assetCharacterGoalData.GoalGUID, assetCharacterGoalObjectiveData.GUID);
						if (goalObjectiveByGUID.FulfillmentRequirements != null && goalObjectiveByGUID.FulfillmentRequirements.Length != 0 && GetWantProgress(goalObjectiveByGUID.FulfillmentRequirements, ConditionEvaluation.Any, wantData, wantFulfilled: false, character2, isHouseholdGoal, addProgressValues: true))
						{
							GoalsManager.Instance.CompleteWantInGoal(character2, assetCharacterGoalData.GoalGUID, assetCharacterGoalObjectiveData.GUID);
						}
					}
				}
			}
		}
	}
}
