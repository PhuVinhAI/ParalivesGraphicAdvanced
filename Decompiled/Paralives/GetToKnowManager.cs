using System;
using Setting;
using UnityEngine;

public class GetToKnowManager
{
	private static readonly Lazy<GetToKnowManager> _lazy = new Lazy<GetToKnowManager>(() => new GetToKnowManager());

	public static GetToKnowManager Instance => _lazy.Value;

	public GetToKnowData GetData(AssetCharacter character, KnownInformationOnCharacter infoToGet)
	{
		GetToKnowData result = default(GetToKnowData);
		switch (infoToGet)
		{
		case KnownInformationOnCharacter.Nickname:
			result.TranslatedKey = ((character.Data.HasNickName || character.Data.NickName == "") ? "UIProfile_NoNickname" : "UIProfile_Nickname");
			result.Parameters = ((character.Data.HasNickName || character.Data.NickName == "") ? new string[0] : new string[1] { character.Data.NickName });
			break;
		case KnownInformationOnCharacter.Age:
		{
			LifeStage currentLifeStageOfCharacter = LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(character);
			result.TranslatedKey = TranslationManager.Get("LifeStage_" + currentLifeStageOfCharacter.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(character));
			int num2 = Mathf.RoundToInt(character.Data.Age);
			result.Parameters = new string[1] { num2.ToString() };
			result.SpriteGUID = currentLifeStageOfCharacter.Icon;
			break;
		}
		case KnownInformationOnCharacter.Occupation:
		{
			if (character.Data.Occupations == null || character.Data.Occupations.Count == 0)
			{
				result.TranslatedKey = "GetToKnowResult_NoOccupation";
				break;
			}
			Occupations occupations = Settings.Get<Occupations>();
			result.MultipleData = new GetToKnowData[character.Data.Occupations.Count];
			for (int j = 0; j < character.Data.Occupations.Count; j++)
			{
				Occupation occupationByGUID = occupations.GetOccupationByGUID(character.Data.Occupations[j].Occupation);
				string translatedKey = TranslationManager.Get("OccupationName_" + occupationByGUID.DisplayName, PersonalityManager.Instance.GetGenderFromPronouns(character));
				result.MultipleData[j].TranslatedKey = translatedKey;
			}
			break;
		}
		case KnownInformationOnCharacter.FamilySituation:
		{
			(ulong, ulong)[] relationshipsWithFilteredBy = RelationshipManager.Instance.GetRelationshipsWithFilteredBy(character, RelationshipType.Family);
			if (relationshipsWithFilteredBy == null || relationshipsWithFilteredBy.Length == 0)
			{
				result.TranslatedKey = "UIProfile_NoFamilySituation";
				break;
			}
			if (relationshipsWithFilteredBy.Length == 1)
			{
				result.TranslatedKey = "UIProfile_FamilySituationSingle";
				result.Parameters = new string[0];
			}
			else
			{
				result.TranslatedKey = "UIProfile_FamilySituationMultiple";
				result.Parameters = new string[1] { relationshipsWithFilteredBy.Length.ToString() };
			}
			result.Characters = relationshipsWithFilteredBy;
			break;
		}
		case KnownInformationOnCharacter.RomanticSituation:
		{
			(ulong, ulong)[] relationshipsWithFilteredBy2 = RelationshipManager.Instance.GetRelationshipsWithFilteredBy(character, RelationshipType.Romantic);
			if (relationshipsWithFilteredBy2 == null || relationshipsWithFilteredBy2.Length == 0)
			{
				result.TranslatedKey = "GetToKnowResult_Single";
				break;
			}
			if (relationshipsWithFilteredBy2.Length == 1)
			{
				result.TranslatedKey = "UIProfile_RomanticSituationSingle";
			}
			else
			{
				result.TranslatedKey = "UIProfile_RomanticSituationMultiple";
				result.Parameters = new string[1] { relationshipsWithFilteredBy2.Length.ToString() };
			}
			result.Characters = relationshipsWithFilteredBy2;
			break;
		}
		case KnownInformationOnCharacter.Vibe:
		{
			Personalities personalities3 = Settings.Get<Personalities>();
			result.TranslatedKey = "GetToKnowResult_NoVibe";
			foreach (PersonalityTraitSaveData personalityTrait in character.Data.Personality.PersonalityTraits)
			{
				PersonalityTrait personalityTraitByGUID3 = personalities3.GetPersonalityTraitByGUID(personalityTrait.PersonalityTrait);
				if (personalityTraitByGUID3 != null && personalityTraitByGUID3.PersonalityTraitCategory == personalities3.VibeGetToKnow)
				{
					result.TranslatedKey = "GetToKnowResult_Vibe";
					result.Parameters = new string[1] { TranslationManager.Get("Trait_" + personalityTraitByGUID3.DisplayName) };
				}
			}
			break;
		}
		case KnownInformationOnCharacter.Talent:
		{
			Personalities personalities2 = Settings.Get<Personalities>();
			result.TranslatedKey = "GetToKnowResult_NoTalent";
			foreach (PersonalityTraitSaveData personalityTrait2 in character.Data.Personality.PersonalityTraits)
			{
				PersonalityTrait personalityTraitByGUID2 = personalities2.GetPersonalityTraitByGUID(personalityTrait2.PersonalityTrait);
				if (personalityTraitByGUID2 != null && personalityTraitByGUID2.PersonalityTraitCategory == personalities2.TalentGetToKnow)
				{
					result.TranslatedKey = "GetToKnowResult_Talent";
					result.Parameters = new string[1] { TranslationManager.Get("Trait_" + personalityTraitByGUID2.DisplayName) };
				}
			}
			break;
		}
		case KnownInformationOnCharacter.SocialSkill:
		{
			Personalities personalities = Settings.Get<Personalities>();
			result.TranslatedKey = "GetToKnowResult_NoSocialSkill";
			foreach (PersonalityTraitSaveData personalityTrait3 in character.Data.Personality.PersonalityTraits)
			{
				PersonalityTrait personalityTraitByGUID = personalities.GetPersonalityTraitByGUID(personalityTrait3.PersonalityTrait);
				if (personalityTraitByGUID != null && personalityTraitByGUID.PersonalityTraitCategory == personalities.SocialSkillGetToKnow)
				{
					result.TranslatedKey = "GetToKnowResult_SocialSkill";
					result.Parameters = new string[1] { TranslationManager.Get("Trait_" + personalityTraitByGUID.DisplayName) };
				}
			}
			break;
		}
		case KnownInformationOnCharacter.Salary:
		{
			if (character.Data.Occupations == null || character.Data.Occupations.Count == 0)
			{
				result.TranslatedKey = "GetToKnowResult_NoOccupation";
				break;
			}
			result.TranslatedKey = "GetToKnowResult_Salary";
			int num = 0;
			for (int i = 0; i < character.Data.Occupations.Count; i++)
			{
				if (character.Data.Occupations[i].IsActive)
				{
					num += OccupationsManager.Instance.GetTotalSalaryForOccupation(character, i);
				}
			}
			result.Parameters = new string[1] { num.ToString() };
			break;
		}
		}
		return result;
	}
}
