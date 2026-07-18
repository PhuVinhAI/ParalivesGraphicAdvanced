using System.Collections.Generic;
using Setting;
using UnityEngine;

public class ActionMemoryLogLogic : MemoryLogLogic
{
	public override bool IsSameMemory(MemoryData oldMemory, MemoryData newMemory)
	{
		if (oldMemory.ActionGUID == newMemory.ActionGUID && oldMemory.OtherCharacterGUID == newMemory.OtherCharacterGUID)
		{
			return oldMemory.ItemInstanceID == newMemory.ItemInstanceID;
		}
		return false;
	}

	public override bool IsActionTriggerMet(BrainTrigger trigger, MemoryLogTriggerWithCancelAndComplete actionTrigger, MemoryData data)
	{
		if (trigger.ActionGUID != 0L && data.ActionGUID != trigger.ActionGUID)
		{
			return false;
		}
		if (actionTrigger != trigger.MemoryLogActionTrigger)
		{
			return false;
		}
		if (trigger.ItemStateGUID != 0L)
		{
			bool flag = false;
			float value = 0f;
			if (data.ItemStates != null)
			{
				MemoryDataItemStates[] itemStates = data.ItemStates;
				foreach (MemoryDataItemStates memoryDataItemStates in itemStates)
				{
					if (memoryDataItemStates.StateGUID == trigger.ItemStateGUID)
					{
						flag = true;
						value = memoryDataItemStates.Value;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			if (!ComparaisonService.Compare(trigger.ItemStateComparaisonOperator, value, trigger.ItemStateComparaisonValue))
			{
				return false;
			}
		}
		Skins skinSetting;
		if (trigger.ItemSkin != 0L && data.ItemSkinGUID != trigger.ItemSkin)
		{
			skinSetting = Settings.Get<Skins>();
			if (!CheckParentSkins(data.ItemSkinGUID))
			{
				return false;
			}
		}
		if (trigger.ItemSkinPropertyTag != 0L)
		{
			bool flag2 = false;
			if (data.ItemSkinGUID != 0L)
			{
				Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(data.ItemSkinGUID);
				if (skinByGUID == null)
				{
					return !trigger.ItemSkinPropertyTagMustBePresent;
				}
				SkinProperty[] properties = skinByGUID.GetProperties();
				foreach (SkinProperty skinProperty in properties)
				{
					if (trigger.ItemSkinPropertyTag == skinProperty.Tag)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (flag2 != trigger.ItemSkinPropertyTagMustBePresent)
			{
				return false;
			}
		}
		return true;
		bool CheckParentSkins(ulong skinGUID)
		{
			Skin skinByGUID2 = skinSetting.GetSkinByGUID(skinGUID);
			if (skinByGUID2 == null || skinByGUID2.ParentSkins == null)
			{
				return false;
			}
			UlongAndGuid[] parentSkins = skinByGUID2.ParentSkins;
			foreach (UlongAndGuid ulongAndGuid in parentSkins)
			{
				if (ulongAndGuid == trigger.ItemSkin)
				{
					return true;
				}
				if (CheckParentSkins(ulongAndGuid))
				{
					return true;
				}
			}
			return false;
		}
	}

	public override string GetControlPanelString(BrainTrigger trigger)
	{
		string text = "...";
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(trigger.ActionGUID);
		if (actionByGUID != null)
		{
			text = actionByGUID.DisplayName;
		}
		string text2 = trigger.MemoryLogActionTrigger.ToString() + " Action " + text;
		if (trigger.ItemStateGUID != 0L)
		{
			ItemState stateByGUID = Settings.Get<ItemStates>().GetStateByGUID(trigger.ItemStateGUID);
			if (stateByGUID != null)
			{
				text2 += $" with state {stateByGUID.DisplayName} {trigger.ItemStateComparaisonOperator} {trigger.ItemStateComparaisonValue}";
			}
		}
		if (trigger.ItemSkinPropertyTag != 0L)
		{
			SkinPropertyTag skinPropertyTagByGUID = Settings.Get<Skins>().GetSkinPropertyTagByGUID(trigger.ItemSkinPropertyTag);
			if (skinPropertyTagByGUID != null)
			{
				text2 = text2 + " with skin property " + skinPropertyTagByGUID.DisplayName + " " + (trigger.ItemSkinPropertyTagMustBePresent ? "present" : "not present");
			}
		}
		return text2;
	}

	public override (string, List<string>, Sprite) GetUIMemoriesItem(AssetCharacterMemoryLogSaveData memory, bool usesStartTime)
	{
		List<string> list = new List<string>();
		Sprite item = null;
		ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(memory.Data.ActionGUID);
		list.Add((actionByGUID == null) ? GetUnknownSubject() : TranslationManager.Get("Action_" + actionByGUID.DisplayName));
		return ("UIMemories_Action", list, item);
	}
}
