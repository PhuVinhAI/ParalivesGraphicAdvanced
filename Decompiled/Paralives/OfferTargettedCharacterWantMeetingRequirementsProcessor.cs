using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OfferTargettedCharacterWantMeetingRequirementsProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, outcome.Emotion))
		{
			return _errorResult;
		}
		if (data.SocialGroupGUID == 0L)
		{
			data.SocialGroupGUID = SocialGroupManager.Instance.GetCurrentSocialGroup(character);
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
		ulong emotionGUID = outcome.Emotion;
		if (outcome.IsGenericEmotion)
		{
			emotionGUID = WantsManager.Instance.GetEmotionForGenericWant(data.CharacterGUID);
		}
		Random.InitState(character.Data.GetRandomSeed(outcome.RandomSeedType));
		int index = Random.Range(0, list.Count);
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionGUID, outcome.NeedToAffect, 0uL, 0uL, 0uL, list[index]);
		Random.InitState(ParaTime.DateTimeNowTicks);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "...";
		string text2 = "...";
		if (outcome.Want != 0L)
		{
			text = "NULL";
			Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
			if (wantByGUID != null)
			{
				text = wantByGUID.DisplayName;
			}
		}
		if (outcome.Emotion != 0L)
		{
			text2 = "NULL";
			Emotion emotionByGUID = Settings.Get<Emotions>().GetEmotionByGUID(outcome.Emotion);
			if (emotionByGUID != null)
			{
				text2 = emotionByGUID.DisplayName;
			}
		}
		if (outcome.IsGenericEmotion)
		{
			text2 = "GENERIC";
		}
		return "Set Want [" + text + "] As Offered On Emotion [" + text2 + "] For Random Character Meeting Requirements";
	}
}
