using System.Collections.Generic;
using Setting;
using UnityEngine;

public class OfferWantWithRandomSkinFromSkinTypeProcessor : OutcomeProcessor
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
		Skins skins = Settings.Get<Skins>();
		List<ulong> list = new List<ulong>();
		Skin[] allSkins = skins.AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.SkinType == outcome.ItemSkinType)
			{
				list.Add(skin.GUID);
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
		WantsManager.Instance.AddOfferedWant(character, outcome.Want, outcome.StatusEffectGUID, data.BrainLogicGUID, emotionGUID, 0uL, 0uL, num, 0uL, 0uL);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = (outcome.IsGenericEmotion ? "on Generic Emotion" : "");
		SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(outcome.ItemSkinType);
		string text2 = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "[NULL]");
		if (outcome.Want == 0L)
		{
			return "Offer Want [...] With Random skin Of Type " + text2 + " " + text;
		}
		Want wantByGUID = Settings.Get<Wants>().GetWantByGUID(outcome.Want);
		if (wantByGUID == null)
		{
			return "Offer Want [NULL] With Random Skin Of Type " + text2 + " " + text;
		}
		return "Offer Want [" + wantByGUID.DisplayName + "] With Random Skin Of Type " + text2 + " " + text;
	}
}
