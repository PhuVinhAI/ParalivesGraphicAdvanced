using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OfferTargettedCharacterWantMeetingRequirementsOnGenericEmotionProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		ulong emotionForGenericWant = WantsManager.Instance.GetEmotionForGenericWant(data.CharacterGUID);
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, emotionForGenericWant))
		{
			return _errorResult;
		}
		List<AssetCharacterRelationshipData> relationships = character.Data.Relationships;
		List<ulong> list = new List<ulong>();
		ContextData data2 = new ContextData
		{
			CharacterGUID = data.CharacterGUID,
			SocialGroupGUID = data.SocialGroupGUID
		};
		foreach (AssetCharacterRelationshipData item in relationships)
		{
			if (item.With == data.CharacterGUID)
			{
				continue;
			}
			AssetCharacter character2 = AssetManager.Instance.GetCharacter(item.With);
			if (character2 != null && !character2.IsDummy && !character2.Data.IsDeadOrTakenAway && !character2.DoNotLoadVisual)
			{
				data2.OtherCharacterGUID = character2.GUID;
				if (ContextEvaluationManager.Instance.Evaluate(outcome.TargettedCharacterRequirement, data2))
				{
					list.Add(character2.GUID);
				}
			}
		}
		if (list.Count == 0)
		{
			return _errorResult;
		}
		Random.InitState(character.Data.GetRandomSeed(outcome.RandomSeedType));
		int index = Random.Range(0, list.Count);
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionForGenericWant, outcome.NeedToAffect, 0uL, 0uL, 0uL, list[index]);
		Random.InitState(ParaTime.DateTimeNowTicks);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		if (outcome.Want == 0L)
		{
			return "Set Want [...] As Offered On Generic Emotion For Random Character Meeting Requirements";
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Set Want [Null] As Offered On Generic Emotion For Random Character Meeting Requirements";
		}
		return "Set Want [" + wantByGUID.DisplayName + "] As Offered On Generic Emotion For Random Character Meeting Requirements";
	}
}
