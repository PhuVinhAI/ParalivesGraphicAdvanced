using System.Collections.Generic;
using Setting;
using UnityEngine;

public class LearnRandomUnknownSkinFromTypeProcessor : OutcomeProcessor
{
	public override OutcomeResult Process(Outcome outcome, OutcomeData data)
	{
		if (outcome.ItemSkinType == 0L)
		{
			return _errorResult;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return _errorResult;
		}
		List<ulong> list = new List<ulong>();
		Skin[] allSkins = Settings.Get<Skins>().AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (!skin.IsVisibleInSkinSelectionMenu || skin.SkinType != outcome.ItemSkinType)
			{
				continue;
			}
			bool flag = false;
			if (skin.ParentSkins != null)
			{
				UlongAndGuid[] parentSkins = skin.ParentSkins;
				foreach (UlongAndGuid ulongAndGuid in parentSkins)
				{
					if (character.Data.KnownSkins.Contains(ulongAndGuid))
					{
						flag = true;
					}
				}
			}
			if (!flag && !character.Data.KnownSkins.Contains(skin.GUID))
			{
				list.Add(skin.GUID);
			}
		}
		if (list.Count == 0)
		{
			return _normalResult;
		}
		Random.InitState((int)data.CharacterGUID);
		ulong num = list[Random.Range(0, list.Count)];
		Random.InitState(ParaTime.DateTimeNowTicks);
		AssetManager.Instance.GetCharacter(data.CharacterGUID).Data.KnownSkins.Add(num);
		NotificationData notificationData = new NotificationData
		{
			NotificationGUID = outcome.Notification
		};
		ulong[] characterGUIDs = new ulong[1] { data.CharacterGUID };
		notificationData.CharacterGUIDs = characterGUIDs;
		notificationData.SkinTypeGUID = outcome.ItemSkinType;
		notificationData.SkinGUID = num;
		NotificationManager.Instance.ShowNotification(notificationData);
		return _normalResult;
	}

	public override string GetControlPanelDisplayName(Outcome outcome)
	{
		string text = "...";
		if (outcome.ItemSkinType != 0L)
		{
			SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(outcome.ItemSkinType);
			text = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "NULL");
		}
		return "Learn a random skin of type [" + text + "]";
	}
}
