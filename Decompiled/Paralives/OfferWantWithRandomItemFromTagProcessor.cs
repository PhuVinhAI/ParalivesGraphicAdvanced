using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OfferWantWithRandomItemFromTagProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		ulong emotionGUID = ((!outcome.IsGenericEmotion) ? outcome.Emotion : WantsManager.Instance.GetEmotionForGenericWant(data.CharacterGUID));
		if (!WantsManager.Instance.CheckIfWantCanBeOffered(character, outcome.Want, data.BrainLogicGUID, emotionGUID))
		{
			return _errorResult;
		}
		List<ulong> list = new List<ulong>();
		CatalogueItem[] allItems = Settings.Get<Items>().AllItems;
		foreach (CatalogueItem catalogueItem in allItems)
		{
			if (catalogueItem.Tag != null && catalogueItem.Tag.Contains(outcome.CatalogueItemTag))
			{
				list.Add(catalogueItem.GUID);
			}
		}
		ulong num = 0uL;
		if (list.Count > 0)
		{
			num = list[Random.Range(0, list.Count)];
		}
		if (num == 0L)
		{
			return _errorResult;
		}
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionGUID, 0uL, 0uL, 0uL, num, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = (outcome.IsGenericEmotion ? "on Generic Emotion" : "");
		BuildModeCatalogTag tagByGUID = Settings.Get<BuildModeCatalogTags>().GetTagByGUID(outcome.CatalogueItemTag);
		string text2 = ((tagByGUID != null) ? tagByGUID.DisplayName : "[NULL]");
		if (outcome.Want == 0L)
		{
			return "Offer Want [...] With Random Item of tag " + text2 + " " + text;
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Want [NULL] With Random Item ff tag " + text2 + " " + text;
		}
		return "Offer Want [" + wantByGUID.DisplayName + "] With Random Item of tag " + text2 + " " + text;
	}
}
