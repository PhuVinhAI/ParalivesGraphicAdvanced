using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Setting;
using UnityEngine;

public static class DebugLogUtils
{
	public static string CurrentionActionsNames(List<CurrentAction> currentActionList, Actions actions)
	{
		string text = "";
		for (int i = 0; i < currentActionList.Count; i++)
		{
			ulong actionSettingGUID = currentActionList[i].ActionSettingGUID;
			text += $"{i} : {actions.GetActionByGUID(actionSettingGUID).DisplayName} (guid)";
			if (i != currentActionList.Count - 1)
			{
				text += "\n";
			}
		}
		return text;
	}

	public static string CurrentInteractionNames(List<AssetCharacterDataInteraction> currentInteraction, Interactions interactions)
	{
		string text = "";
		for (int i = 0; i < currentInteraction.Count; i++)
		{
			ulong interactionSettingGUID = currentInteraction[i].InteractionSettingGUID;
			text += $"{i} : {interactions.GetInteractionByGUID(interactionSettingGUID).DisplayName} (guid)";
			if (i != currentInteraction.Count - 1)
			{
				text += "\n";
			}
		}
		return text;
	}

	public static string SocialGroupsMembers()
	{
		List<SocialGroup> socialGroups = SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups;
		string text = "";
		text += $"There is {socialGroups.Count} Social Groups\n";
		for (int i = 0; i < socialGroups.Count; i++)
		{
			SocialGroup socialGroup = socialGroups[i];
			List<string> values = (from x in socialGroup.CharactersInGroup
				select AssetManager.Instance.GetCharacter(x) into x
				select x.Data.FullName).ToList();
			string arg = string.Join(", ", values);
			text += $"SocialGroup Id: {socialGroup.GUID}\n\t- Members: {arg}\n";
		}
		return text;
	}

	public static void Log(string message, [CallerMemberName] string caller = "", [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string filePath = "")
	{
		Debug.Log($"[{Time.frameCount}] <a href=\"{filePath}\" line=\"{lineNumber}\">asset{caller} </a>: {message}");
	}
}
