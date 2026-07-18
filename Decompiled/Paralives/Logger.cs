using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Setting;
using UnityEngine;

public class Logger<T>
{
	public static Logger<T> Instance = new Logger<T>();

	public static int BaseCallStack = 0;

	private static string GetFormatedMessage(string msg, string callerMethodName, string callerType, int lineNumber = 0, string filePath = "")
	{
		string timeFrameCountString = LoggerData.GetTimeFrameCountString();
		if (Settings.Get<Loggers>().RemoveColorStyleTags)
		{
			return Regex.Replace(callerType + "." + callerMethodName + ": " + msg, "<.*?>", string.Empty);
		}
		string text = "<b><color=" + GetColor() + ">" + callerType + "." + callerMethodName + "</color></b>";
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\">[{timeFrameCountString}]{text}</a>: {msg}";
	}

	private static string GetColor()
	{
		string name = typeof(T).Name;
		if (!LoggerData.TypesColor.ContainsKey(name))
		{
			return LoggerData.TypesColor["other"];
		}
		return LoggerData.TypesColor[name];
	}

	private static bool ShowLogForCharacter(AssetCharacter characterAsset)
	{
		if (LoggerData.Setting.LogForNPCCharacter && CharacterManager.Instance.GetAllNPCs().Contains(characterAsset))
		{
			return true;
		}
		if (characterAsset == null)
		{
			return false;
		}
		if (LoggerData.Setting.LogForHouseholdCharacter && characterAsset.IsInHousehold)
		{
			return true;
		}
		if (LoggerData.Setting.LogForSelectedCharacter && PlayerManager.Instance.HybridPlayer1.Player.SelectedCharactersGUID.Contains(characterAsset.GUID))
		{
			return true;
		}
		if (LoggerData.Setting.LogForVisitorCharacter && HouseholdManager.Instance.OwnsLot(characterAsset.Data.CurrentTownAutonomyTargetLot))
		{
			return true;
		}
		if (LoggerData.LogForCharacterGuid.Contains(characterAsset.GUID))
		{
			return true;
		}
		return LoggerData.CharacterFilter.Contains(characterAsset.Data.FullName);
	}

	public static Logger<T> GetLogger()
	{
		if (!LoggerData.TypeLoggingEnabled<T>())
		{
			return null;
		}
		return Instance;
	}

	public void LogMsg(string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log(GetFormatedMessage(msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogCharacters(List<ulong> characterGUIDs, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		List<AssetCharacter> list = new List<AssetCharacter>();
		bool flag = false;
		foreach (ulong characterGUID in characterGUIDs)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
			list.Add(characterByGUID);
			flag |= ShowLogForCharacter(characterByGUID);
		}
		if (flag)
		{
			Debug.Log(GetFormatedMessage(string.Join(", ", list.ConvertAll((AssetCharacter c) => "<color=#ffcc00>" + c.Data.FullName + "</color>")) + " - " + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
		}
	}

	public void LogCharacter(ulong characterGUID, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
		LogCharacter(characterByGUID, msg, callerMethodName, lineNumber, filePath);
	}

	public void LogLot(ulong lotGUID, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(lotGUID);
		string logDebugName = LotManager.Instance.GetLogDebugName(lotByGUID);
		Debug.Log(GetFormatedMessage("<color=#33ccff>" + logDebugName + "</color> - " + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogCharacter(AssetCharacter characterAsset, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		if (ShowLogForCharacter(characterAsset))
		{
			Debug.Log(GetFormatedMessage("<color=#ffcc00>" + characterAsset.Data.FullName + "</color> - " + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
		}
	}

	public void LogCharacterAction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, CurrentAction currentAction, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		if (ShowLogForCharacter(characterAsset))
		{
			int num = characterAsset.Data.CurrentInteractionsInQueue.IndexOf(interaction);
			int num2 = interaction.CurrentActionList.IndexOf(currentAction);
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interaction.InteractionSettingGUID);
			ActionUnit actionByGUID = Settings.Get<Actions>().GetActionByGUID(currentAction.ActionSettingGUID);
			string text = ((num == -1) ? ("Interaction " + interactionByGUID.DisplayName + " - ") : $"Interactions[{num}:{interactionByGUID.DisplayName}]");
			string text2 = ((num2 == -1) ? ("Action " + actionByGUID.DisplayName + " - ") : $"Actions[{num2}:{actionByGUID.DisplayName}]");
			Debug.Log(GetFormatedMessage("<color=#ffcc00>" + characterAsset.Data.FullName + "</color> - <color=#558888>" + text + " -> " + text2 + " - </color>" + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
		}
	}

	public void LogCharacterInteraction(AssetCharacter characterAsset, AssetCharacterDataInteraction interaction, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		if (ShowLogForCharacter(characterAsset))
		{
			int num = characterAsset.Data.CurrentInteractionsInQueue.IndexOf(interaction);
			InteractionUnit interactionByGUID = Settings.Get<Interactions>().GetInteractionByGUID(interaction.InteractionSettingGUID);
			string text = ((num == -1) ? ("Interaction " + interactionByGUID.DisplayName + " - ") : $"Interactions[{num}:{interactionByGUID.DisplayName}]");
			Debug.Log(GetFormatedMessage("<color=#ffcc00>" + characterAsset.Data.FullName + "</color> - <color=#558888>" + text + " - </color>" + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
		}
	}

	public void LogCharacterSocialGroup(AssetCharacter characterAsset, SocialGroup socialGroup, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		if (ShowLogForCharacter(characterAsset))
		{
			Debug.Log(GetFormatedMessage($"<color=#ffcc00>{characterAsset.Data.FullName}</color> - SocialGroup {socialGroup.GUID} - {msg}", callerMethodName, typeof(T).Name, lineNumber, filePath));
		}
	}

	public void LogCharacterItemSlotType(AssetCharacter characterAsset, ulong slotTypeGuid, int itemInstanceID, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		if (ShowLogForCharacter(characterAsset))
		{
			string text = Settings.Get<ItemSlots>().GetSlotDisplayName(slotTypeGuid) ?? "null";
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
			string text2 = ((itemByInstanceID != null) ? $"Item {itemByInstanceID.name}({itemInstanceID}) " : $"Item {itemInstanceID} ");
			Debug.Log(GetFormatedMessage("<color=#ffcc00>" + characterAsset.Data.FullName + "</color> <color=#558888>- SlotType " + text + " - " + text2 + " - </color>" + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
		}
	}

	public void LogSocialGroup(SocialGroup socialGroup, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log(GetFormatedMessage($"SocialGroup {socialGroup.GUID} - {msg}", callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogItemSlot(int itemInstanceID, ulong slotGUID, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		string arg = ((itemByInstanceID != null) ? itemByInstanceID.name : "null");
		string text = $"Item {arg}({itemInstanceID}-{slotGUID}) ";
		Debug.Log(GetFormatedMessage("<color=#ffcc00>" + text + "</color> - " + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogItem(int itemInstanceID, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(itemInstanceID);
		string arg = ((itemByInstanceID != null) ? itemByInstanceID.name : "null");
		string text = $"Item {arg}({itemInstanceID})";
		Debug.Log(GetFormatedMessage("<color=#ffcc00>" + text + "</color> - " + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogItemFinderRule(ItemObjectRoot rootItem, ItemFinderRule rule, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		string text = ((rootItem != null) ? $"Item {rootItem.name}({rootItem.InstanceID}) " : "Item null ");
		string text2 = $"Rule {rule.DisplayName}({rule.GUID}) ";
		Debug.Log(GetFormatedMessage("<color=#ffcc00>" + text2 + " on item " + text + "</color> - " + msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogOutcome(Outcome outcome, OutcomeData data, string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		string text = "";
		if (data.CharacterGUID != 0 || data.OtherCharacterGUID != 0)
		{
			text = "<color=#ffcc00>";
			bool flag = false;
			if (data.CharacterGUID != 0)
			{
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(data.CharacterGUID);
				flag |= ShowLogForCharacter(characterByGUID);
				text += characterByGUID.Data.FullName;
			}
			if (data.OtherCharacterGUID != 0)
			{
				AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(data.OtherCharacterGUID);
				flag |= ShowLogForCharacter(characterByGUID2);
				text = text + " and " + characterByGUID2.Data.FullName;
			}
			if (!flag)
			{
				return;
			}
			text += "</color>";
		}
		string controlPanelDisplayName = OutcomeManager.Instance.GetControlPanelDisplayName(outcome);
		Debug.Log(GetFormatedMessage($"{text} - Outcome {outcome.Type} : {controlPanelDisplayName} - {msg}", callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public void LogLocomotion(string msg, [CallerMemberName] string callerMethodName = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log(GetFormatedMessage(msg, callerMethodName, typeof(T).Name, lineNumber, filePath));
	}

	public static string GetUrledMsg(string msg, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color=#c3c3c3c3>{msg}</color></a>";
	}

	public static string GetUrledMsgResult(string msg, bool success, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		string text = (success ? "#449944" : "#aa0000");
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color={text}>{msg}</color></a>";
	}

	public static string GetUrledMsgError(string msg, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color=#aa0000>{msg}</color></a>";
	}

	public static string GetUrledMsgGood(string msg, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		return $"<a href=\"{filePath}\" line=\"{lineNumber}\"><color=#449944>{msg}</color></a>";
	}
}
