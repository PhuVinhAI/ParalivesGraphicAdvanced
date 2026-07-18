using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public sealed class SocialGroupManager
{
	private static readonly Lazy<SocialGroupManager> lazy = new Lazy<SocialGroupManager>(() => new SocialGroupManager());

	public static Dictionary<ulong, SocialClusterManager.SocialClusterOutput> SocialClusterOutputs = new Dictionary<ulong, SocialClusterManager.SocialClusterOutput>();

	public static SocialGroupManager Instance => lazy.Value;

	private SocialGroupData Data => SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData;

	private SocialGroupManager()
	{
	}

	public void Update()
	{
		SocialGroupData data = Data;
		for (int i = 0; i < data.DirtySocialGroupCluster.Count; i++)
		{
			SocialGroup.SocialGroupCluster item = data.DirtySocialGroupCluster[i].Item2;
			SocialGroup item2 = data.DirtySocialGroupCluster[i].Item1;
			if (item.CharactersInCluster.Count == 0)
			{
				item2.Clusters.Remove(item);
			}
			else if (item.CurrentStatus == SocialGroup.ClusterStatus.Canceling)
			{
				InteractionManager.Instance.CancelInteractionFromQueue(item.CharactersInCluster.Select((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.CharacterGUID).ToList(), item.NewInteractionValues.CurrentInteractionGUID, item.NewInteractionValues.InteractionSettingGUID, stayInCurrentInteraction: false);
			}
			data.DirtySocialGroup.AddUnique(item2);
		}
		data.DirtySocialGroupCluster.Clear();
		for (int num = 0; num < data.DirtySocialGroup.Count; num++)
		{
			SocialGroup socialGroup = data.DirtySocialGroup[num];
			if (socialGroup.CharactersInGroup.Count == 0)
			{
				data.SocialGroups.Remove(socialGroup);
			}
		}
		data.DirtySocialGroup.Clear();
	}

	public void SetCharacterClusterStatus(ulong characterGUID, ulong interactionGUID, ulong socialGroupGUID, ulong socialGroupClusterGUID, SocialGroup.SocialGroupCluster.CharacterStatus status)
	{
		var (socialGroup, socialGroupCluster) = GetSocialGroupCluster(socialGroupGUID, socialGroupClusterGUID);
		if (socialGroup == null || socialGroupCluster == null || !socialGroupCluster.HasCharacter(characterGUID))
		{
			return;
		}
		SocialGroupInteraction interactionByGUID = socialGroup.GetInteractionByGUID(interactionGUID);
		if (interactionByGUID == null)
		{
			return;
		}
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
		Logger<SocialGroupManager>.GetLogger()?.LogCharacterSocialGroup(characterByGUID, socialGroup, $"Setting status {status} for social group {socialGroupGUID} cluster {socialGroupClusterGUID}", "SetCharacterClusterStatus", 72, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		switch (status)
		{
		case SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart:
			SetCharacterWaitingForOthersToStart(characterGUID, socialGroup, interactionByGUID, socialGroupCluster);
			break;
		case SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToLeave:
			SetCharacterWaitingForOthersToLeave(characterGUID, socialGroupCluster);
			break;
		case SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction:
		{
			if (socialGroupCluster.TryGetCharacterStatus(characterGUID, out var status2) && status2 <= SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart)
			{
				socialGroupCluster.SetCharacterStatus(characterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction);
				socialGroupCluster.CurrentStatus = SocialGroup.ClusterStatus.Active;
			}
			break;
		}
		case SocialGroup.SocialGroupCluster.CharacterStatus.GettingIntoPosition:
			socialGroupCluster.SetCharacterStatus(characterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.GettingIntoPosition);
			break;
		}
	}

	private void SetCharacterWaitingForOthersToStart(ulong characterGUID, SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction, SocialGroup.SocialGroupCluster socialGroupCluster)
	{
		if (!socialGroupCluster.TryGetCharacterStatus(characterGUID, out var status) || status >= SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction)
		{
			return;
		}
		if (status < SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart)
		{
			socialGroupCluster.SetCharacterStatus(characterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart);
		}
		if (socialGroupCluster.CurrentStatus == SocialGroup.ClusterStatus.Forming && IsSocialClusterDoneForming(socialGroup, currentSocialInteraction, socialGroupCluster))
		{
			Logger<SocialGroupManager>.GetLogger()?.LogSocialGroup(socialGroup, "Is done forming, setting characters to doing interaction.", "SetCharacterWaitingForOthersToStart", 110, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
			ulong[] array = socialGroupCluster.CharactersInCluster.Select((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.CharacterGUID).ToArray();
			foreach (ulong characterGUID2 in array)
			{
				socialGroupCluster.SetCharacterStatus(characterGUID2, SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction);
			}
			socialGroupCluster.CurrentStatus = SocialGroup.ClusterStatus.Active;
		}
	}

	public bool IsSocialClusterDoneForming(SocialGroup socialGroup, SocialGroupInteraction currentSocialInteraction, SocialGroup.SocialGroupCluster socialGroupCluster)
	{
		switch (socialGroupCluster.FormedCondition)
		{
		case SocialClusterInPositionCondition.IdleUntilAllOthersInPosition:
			return socialGroupCluster.CharactersInCluster.All((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.Status == SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart);
		case SocialClusterInPositionCondition.IdleUntilAnyoneElseInPosition:
			return socialGroupCluster.CharactersInCluster.Any((SocialGroup.SocialGroupCluster.CharacterGuidAndStatus x) => x.Status == SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart);
		case SocialClusterInPositionCondition.IdleUntilSocialActivityLeaderInPosition:
			_ = currentSocialInteraction.CurrentActivity.LeaderCharacterGUID;
			return currentSocialInteraction.CurrentActivity.LeaderIsDoingActivity;
		default:
			return true;
		}
	}

	private void SetCharacterWaitingForOthersToLeave(ulong characterGUID, SocialGroup.SocialGroupCluster socialGroupCluster)
	{
		if (!socialGroupCluster.TryGetCharacterStatus(characterGUID, out var status) || status > SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction)
		{
			return;
		}
		socialGroupCluster.SetCharacterStatus(characterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToLeave);
		int num = 0;
		int num2 = 0;
		foreach (SocialGroup.SocialGroupCluster.CharacterGuidAndStatus item in socialGroupCluster.CharactersInCluster)
		{
			if (item.Status == SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToLeave)
			{
				num++;
			}
			if (item.Status != SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
			{
				num2++;
			}
		}
		Logger<SocialGroupManager>.GetLogger()?.LogMsg($"Character {characterGUID} is waiting for others to leave. Ready to leave: {num}, Active characters: {num2}", "SetCharacterWaitingForOthersToLeave", 155, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		if (num < num2)
		{
			return;
		}
		foreach (SocialGroup.SocialGroupCluster.CharacterGuidAndStatus item2 in socialGroupCluster.CharactersInCluster)
		{
			if (item2.Status == SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster)
			{
				foreach (AssetCharacterDataInteraction item3 in CharacterManager.Instance.GetCharacterByGUID(item2.CharacterGUID).Data.CurrentInteractionsInQueue)
				{
					if (item3.GUID == socialGroupCluster.NewInteractionValues.CurrentInteractionGUID)
					{
						item3.State = AssetCharacterDataInteractionState.ToBeDeleted;
					}
				}
			}
			socialGroupCluster.SetCharacterStatus(item2.CharacterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.Leaving);
		}
		socialGroupCluster.CurrentStatus = SocialGroup.ClusterStatus.Done;
	}

	public void JoinCharactersToSocialGroup(ulong characterGUID, SocialGroup socialGroup)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		if (socialGroup.CharactersInGroup.Contains(characterGUID))
		{
			Debug.LogError($"Character {characterGUID} is already in social group {socialGroup.GUID}");
			return;
		}
		Logger<SocialGroupManager>.GetLogger()?.LogCharacterSocialGroup(character, socialGroup, "Joining social group", "JoinCharactersToSocialGroup", 187, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		socialGroup.CharactersInGroup.Add(characterGUID);
		foreach (SocialGroupInteraction interaction in socialGroup.Interactions)
		{
			InteractionManager.Instance.AddToInteractionQueueOfCharacter(character, interaction.NewInteractionValues, socialGroup.GUID, interaction.SocialClusterGUID);
			if (interaction.CurrentActivity != null)
			{
				interaction.CurrentActivity.CharactersState.Add((characterGUID, SocialGroupActivity.CharacterState.PreJoin));
			}
		}
		foreach (SocialGroup.SocialGroupCluster cluster in socialGroup.Clusters)
		{
			cluster.CharactersInCluster.Add(new SocialGroup.SocialGroupCluster.CharacterGuidAndStatus(character.GUID, SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster));
		}
	}

	public void DeleteCharacter(ulong characterGUID)
	{
		SocialGroupData data = Data;
		for (int i = 0; i < data.SocialGroups.Count; i++)
		{
			SocialGroup socialGroup = data.SocialGroups[i];
			if (socialGroup.CharactersInGroup.Contains(characterGUID))
			{
				socialGroup.CharactersInGroup.Remove(characterGUID);
				for (int j = 0; j < socialGroup.Clusters.Count; j++)
				{
					socialGroup.Clusters[j]?.RemoveCharacter(characterGUID);
				}
			}
		}
	}

	public void RemoveCharacterFromCurrentSocialCluster(ulong characterGUID, ulong socialGroupGUID, ulong socialGroupClusterGUID)
	{
		var (socialGroup, socialGroupCluster) = GetSocialGroupCluster(socialGroupGUID, socialGroupClusterGUID);
		if (socialGroupCluster != null && socialGroup != null)
		{
			RemoveCharacterFromSocialCluster(socialGroup, socialGroupCluster, characterGUID, stayInCurrentInteraction: false);
		}
	}

	public void RemoveCharacterFromSocialCluster(ulong socialGroupGUID, ulong socialGroupClusterGUID, ulong characterGUID, bool fromPlayerInput = true)
	{
		SocialGroup socialGroupByGUID = GetSocialGroupByGUID(socialGroupGUID);
		SocialGroup.SocialGroupCluster socialGroupClusterByGUID = GetSocialGroupClusterByGUID(socialGroupByGUID, socialGroupClusterGUID);
		if (socialGroupClusterByGUID != null && socialGroupByGUID != null)
		{
			RemoveCharacterFromSocialCluster(socialGroupByGUID, socialGroupClusterByGUID, characterGUID, stayInCurrentInteraction: false, fromPlayerInput);
		}
	}

	public void RemoveCharacterFromSocialCluster(SocialGroup socialGroup, SocialGroup.SocialGroupCluster socialGroupCluster, ulong characterGUID, bool stayInCurrentInteraction, bool fromPlayerInput = true)
	{
		Logger<SocialGroupManager>.GetLogger()?.LogCharacter(characterGUID, $"Removing from social group {socialGroup.GUID} cluster {socialGroupCluster.GUID}, stayInCurrentInteraction: {stayInCurrentInteraction}", "RemoveCharacterFromSocialCluster", 246, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		socialGroupCluster.RemoveCharacter(characterGUID);
		bool flag = false;
		foreach (SocialGroup.SocialGroupCluster cluster in socialGroup.Clusters)
		{
			if (cluster.HasCharacter(characterGUID))
			{
				flag = true;
				break;
			}
		}
		InteractionManager.Instance.CancelInteractionFromQueue(characterGUID, socialGroupCluster.NewInteractionValues.CurrentInteractionGUID, socialGroupCluster.NewInteractionValues.InteractionSettingGUID, stayInCurrentInteraction, fromPlayerInput);
		if (!flag)
		{
			socialGroup.CharactersInGroup.Remove(characterGUID);
			AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
			Logger<SocialGroupManager>.GetLogger()?.LogCharacterSocialGroup(character, socialGroup, "Removed from social group because character is not in any cluster anymore.", "RemoveCharacterFromSocialCluster", 265, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		}
		if (socialGroupCluster.CancelSocialClusterIfAnyoneLeave)
		{
			socialGroupCluster.CurrentStatus = SocialGroup.ClusterStatus.Canceling;
		}
		Data.DirtySocialGroupCluster.AddUnique((socialGroup, socialGroupCluster));
	}

	public void RemoveCharactersFromOtherSocialGroupsOtherThen(List<ulong> charactersInInteraction, ulong socialGroupGUIDStaying)
	{
		SocialGroupData data = Data;
		for (int i = 0; i < data.SocialGroups.Count; i++)
		{
			SocialGroup socialGroup = data.SocialGroups[i];
			if (socialGroup.GUID == socialGroupGUIDStaying)
			{
				continue;
			}
			for (int num = socialGroup.CharactersInGroup.Count - 1; num >= 0; num--)
			{
				ulong num2 = socialGroup.CharactersInGroup[num];
				if (charactersInInteraction.Contains(num2))
				{
					RemoveCharacterFromSocialGroup(socialGroup, num2);
				}
			}
		}
	}

	public void DisbandGroup(ulong socialGroupGUID)
	{
		SocialGroup socialGroupByGUID = GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroupByGUID != null)
		{
			ulong[] array = socialGroupByGUID.CharactersInGroup.ToArray();
			foreach (ulong characterGUID in array)
			{
				RemoveCharacterFromSocialGroup(socialGroupByGUID, characterGUID);
			}
		}
	}

	public void RemoveCharacterFromSocialGroup(ulong socialGroupGUID, ulong character, bool stayInCurrentInteraction = false)
	{
		SocialGroup socialGroupByGUID = GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroupByGUID != null)
		{
			RemoveCharacterFromSocialGroup(socialGroupByGUID, character, stayInCurrentInteraction);
		}
	}

	public void RemoveCharacterFromSocialGroup(SocialGroup socialGroup, ulong characterGUID, bool stayInCurrentInteraction = false)
	{
		if (socialGroup == null)
		{
			return;
		}
		socialGroup.CharactersInGroup.Remove(characterGUID);
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		Logger<SocialGroupManager>.GetLogger()?.LogCharacterSocialGroup(character, socialGroup, $"Removing from social group stayInCurrentInteraction : {stayInCurrentInteraction}", "RemoveCharacterFromSocialGroup", 321, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		Data.DirtySocialGroup.AddUnique(socialGroup);
		foreach (SocialGroupInteraction interaction in socialGroup.Interactions)
		{
			if (interaction.CurrentActivity != null)
			{
				int num = interaction.CurrentActivity.CharactersState.FindIndex(((ulong CharacterGuid, SocialGroupActivity.CharacterState CharacterState) x) => x.CharacterGuid == characterGUID);
				if (num != -1)
				{
					interaction.CurrentActivity.CharactersState.RemoveAt(num);
				}
			}
		}
		foreach (SocialGroup.SocialGroupCluster cluster in socialGroup.Clusters)
		{
			RemoveCharacterFromSocialCluster(socialGroup, cluster, characterGUID, stayInCurrentInteraction);
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.SocialGroupGUID == socialGroup.GUID)
			{
				item.SocialGroupGUID = 0uL;
			}
		}
	}

	public (SocialGroup, SocialGroup.SocialGroupCluster) GetSocialGroupCluster(ulong socialGroupGUID, ulong socialGroupClusterGUID)
	{
		SocialGroupData data = Data;
		for (int i = 0; i < data.SocialGroups.Count; i++)
		{
			SocialGroup socialGroup = data.SocialGroups[i];
			if (socialGroup.GUID != socialGroupGUID)
			{
				continue;
			}
			for (int j = 0; j < socialGroup.Clusters.Count; j++)
			{
				SocialGroup.SocialGroupCluster socialGroupCluster = socialGroup.Clusters[j];
				if (socialGroupCluster.GUID == socialGroupClusterGUID)
				{
					return (socialGroup, socialGroupCluster);
				}
			}
			return (socialGroup, null);
		}
		return (null, null);
	}

	public SocialGroup FindUniqueSocialGroup(List<ulong> charactersInInteraction)
	{
		SocialGroupData data = Data;
		SocialGroup socialGroup = null;
		for (int i = 0; i < data.SocialGroups.Count; i++)
		{
			SocialGroup socialGroup2 = data.SocialGroups[i];
			for (int j = 0; j < socialGroup2.CharactersInGroup.Count; j++)
			{
				if (charactersInInteraction.Contains(socialGroup2.CharactersInGroup[j]))
				{
					if (socialGroup != null)
					{
						return null;
					}
					socialGroup = socialGroup2;
					break;
				}
			}
		}
		return socialGroup;
	}

	public SocialGroup GetSocialGroupByGUID(ulong guid)
	{
		SocialGroupData data = Data;
		for (int i = 0; i < data.SocialGroups.Count; i++)
		{
			if (data.SocialGroups[i].GUID == guid)
			{
				return data.SocialGroups[i];
			}
		}
		return null;
	}

	public SocialGroup GetCharacterCurrentSocialGroup(ulong characterGUID)
	{
		SocialGroupData data = Data;
		for (int i = 0; i < data.SocialGroups.Count; i++)
		{
			SocialGroup socialGroup = data.SocialGroups[i];
			if (socialGroup.CharactersInGroup.Contains(characterGUID))
			{
				return socialGroup;
			}
		}
		return null;
	}

	public List<SocialGroup> GetAllSocialGroups()
	{
		return Data.SocialGroups;
	}

	private SocialGroup.SocialGroupCluster GetSocialGroupClusterByGUID(SocialGroup socialGroup, ulong socialGroupClusterGUID)
	{
		if (socialGroup == null)
		{
			return null;
		}
		for (int i = 0; i < socialGroup.Clusters.Count; i++)
		{
			if (socialGroup.Clusters[i].GUID == socialGroupClusterGUID)
			{
				return socialGroup.Clusters[i];
			}
		}
		return null;
	}

	public SocialPlacementUnit GetCharacterPosition(ulong characterGUID, AssetCharacterDataInteraction interaction, ActionUnit action)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		_ = character.Data.FullName;
		SocialPlacement orCreateSocialCluster = GetOrCreateSocialCluster(interaction, action);
		if (orCreateSocialCluster == null)
		{
			Logger<SocialGroupManager>.GetLogger()?.LogCharacterInteraction(character, interaction, "No cluster position found in interaction with action " + action.DisplayName, "GetCharacterPosition", 448, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
			return new SocialPlacementUnit();
		}
		SocialPlacementUnit socialPlacementUnit = orCreateSocialCluster.CharacterPlacement.FirstOrDefault((SocialPlacementUnit x) => x.CharacterGUID == characterGUID);
		if (socialPlacementUnit != null)
		{
			Logger<SocialGroupManager>.GetLogger()?.LogCharacterInteraction(character, interaction, "Found cluster position in interaction with action " + action.DisplayName, "GetCharacterPosition", 455, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
			return socialPlacementUnit;
		}
		orCreateSocialCluster = RecreateSocialGroupCluster(interaction, action);
		socialPlacementUnit = orCreateSocialCluster.CharacterPlacement.FirstOrDefault((SocialPlacementUnit x) => x.CharacterGUID == characterGUID);
		Logger<SocialGroupManager>.GetLogger()?.LogCharacterInteraction(character, interaction, $"After recreating social group cluster, found cluster position in interaction with action {action.DisplayName} is {socialPlacementUnit != null}", "GetCharacterPosition", 464, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		if (socialPlacementUnit != null)
		{
			return socialPlacementUnit;
		}
		return new SocialPlacementUnit();
	}

	public ulong GetCurrentSocialGroup(AssetCharacter character)
	{
		if (character == null)
		{
			return 0uL;
		}
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State == AssetCharacterDataInteractionState.Running || item.State == AssetCharacterDataInteractionState.Cancelling)
			{
				return item.SocialGroupGUID;
			}
		}
		return 0uL;
	}

	public bool IsInSocialGroupWithAtLeastOneCurrentHouseholdCharacter(AssetCharacter character)
	{
		SocialGroup socialGroup = character.SocialGroup;
		if (socialGroup == null)
		{
			return false;
		}
		foreach (ulong item in socialGroup.CharactersInGroup)
		{
			foreach (ulong character2 in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
			{
				if (character2 == item)
				{
					return true;
				}
			}
		}
		return false;
	}

	public (SocialGroup, SocialGroup.SocialGroupCluster) CreateNewGroupInteraction(InteractionManager.NewInteractionValues newInteractionValues)
	{
		SocialGroup orCreateSocialGroupFor = GetOrCreateSocialGroupFor(newInteractionValues.Characters);
		SocialGroup.SocialGroupCluster socialGroupCluster = CreateSocialGroupClusterIn(orCreateSocialGroupFor);
		socialGroupCluster.NewInteractionValues = newInteractionValues;
		SocialGroupInteraction socialGroupInteraction = new SocialGroupInteraction(newInteractionValues);
		orCreateSocialGroupFor.Interactions.Add(socialGroupInteraction);
		socialGroupInteraction.SocialClusterGUID = socialGroupCluster.GUID;
		return (orCreateSocialGroupFor, socialGroupCluster);
	}

	public SocialGroup GetOrCreateSocialGroupFor(List<ulong> charactersInInteraction)
	{
		List<(ulong, ulong[])> list = new List<(ulong, ulong[])>();
		foreach (ulong item in charactersInInteraction)
		{
			List<ulong> list2 = new List<ulong>();
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			if (character == null)
			{
				continue;
			}
			foreach (AssetCharacterDataInteraction item2 in character.Data.CurrentInteractionsInQueue)
			{
				list2.Add(item2.SocialGroupGUID);
			}
			list.Add((item, list2.ToArray()));
		}
		ulong num = SelectSocialGroupFor(list);
		SocialGroup socialGroupByGUID;
		if (num != 0L)
		{
			socialGroupByGUID = GetSocialGroupByGUID(num);
			if (socialGroupByGUID != null)
			{
				foreach (ulong item3 in charactersInInteraction)
				{
					if (!socialGroupByGUID.CharactersInGroup.Contains(item3))
					{
						socialGroupByGUID.CharactersInGroup.Add(item3);
						AssetCharacter character2 = AssetManager.Instance.GetCharacter(item3);
						Logger<SocialGroupManager>.GetLogger()?.LogCharacterSocialGroup(character2, socialGroupByGUID, "Adding character to social group", "GetOrCreateSocialGroupFor", 549, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
					}
				}
				return socialGroupByGUID;
			}
		}
		socialGroupByGUID = new SocialGroup
		{
			GUID = AssetManager.GetNewGUID(),
			CharactersInGroup = new List<ulong>(charactersInInteraction)
		};
		if (Settings.Get<Loggers>().LogSocialGroupManager)
		{
			IEnumerable<string> values = charactersInInteraction.Select((ulong x) => AssetManager.Instance.GetCharacter(x)?.Data.FullName ?? x.ToString());
			Logger<SocialGroupManager>.GetLogger()?.LogMsg(string.Format("Creating new social group {0} for characters {1}", socialGroupByGUID.GUID, string.Join(", ", values)), "GetOrCreateSocialGroupFor", 565, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		}
		Logger<SocialGroupManager>.GetLogger()?.LogSocialGroup(socialGroupByGUID, "Creating new social group", "GetOrCreateSocialGroupFor", 568, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		Data.SocialGroups.Add(socialGroupByGUID);
		Together together = Settings.Get<Together>();
		bool flag = ContextEvaluationManager.Instance.Evaluate(together.StrangerRequirement, new ContextData
		{
			SocialGroupGUID = socialGroupByGUID.GUID
		});
		socialGroupByGUID.TogetherBarSpeed = (flag ? together.TimeToFillTheTogetherBarWithStranger : together.TimeToFillTheTogetherBar);
		return socialGroupByGUID;
	}

	public static ulong SelectSocialGroupFor(List<(ulong, ulong[])> charactersSocialGroups)
	{
		List<ulong> list = (from x in charactersSocialGroups
			select (x.Item1, (x.Item2.Length == 0) ? 0 : x.Item2.Last()) into x
			select x.Item2).Distinct().ToList();
		if (list.Count == 1)
		{
			return list[0];
		}
		return 0uL;
	}

	private SocialPlacement GetOrCreateSocialCluster(AssetCharacterDataInteraction interaction, ActionUnit action)
	{
		var (socialGroup, socialGroupCluster) = GetSocialGroupCluster(interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID);
		if (socialGroup == null || socialGroupCluster == null)
		{
			return null;
		}
		if (socialGroupCluster.SocialPlacement != null)
		{
			return socialGroupCluster.SocialPlacement;
		}
		return CreateSocialCluster(interaction, action, socialGroup, socialGroupCluster);
	}

	private SocialPlacement CreateSocialCluster(AssetCharacterDataInteraction interaction, ActionUnit action, SocialGroup socialGroup, SocialGroup.SocialGroupCluster socialGroupCluster)
	{
		var (vector, num, requiredDistance) = FindSocialTarget(interaction, action);
		Logger<SocialGroupManager>.GetLogger()?.LogSocialGroup(socialGroup, $"Creating social cluster for group {socialGroup.GUID} with {socialGroup.CharactersInGroup.Count} characters, with socialGroupCluster {socialGroupCluster.GUID} and target position {vector} and target angle {num}", "CreateSocialCluster", 604, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		SocialClusterManager.SocialClusterOutput value = SocialClusterManager.CreateClusterPositions(new SocialClusterManager.CreationParameters(socialGroup.CharactersInGroup.ToArray(), action.SocialClusterRules, new SocialClusterCreationEnvironment
		{
			SocialTargetPosition = vector,
			OverrideLookAtPosition = interaction.SocialClusterOverrideLookAtPosition,
			TargetedItemId = (action.IgnoreTargetItemAsSocialTarget ? (-1) : interaction.ItemInstanceID),
			TargetLotGUID = interaction.LotGUID,
			ActionItemLocatorToLocomotionTo = action.ItemLocatorToLocomotionTo,
			ActionSlotTypeGuid = action.RequiredSlotType,
			SocialTargetLookingAngleDegree = num,
			TargetCharacterGUID = (action.IgnoreTargetCharacterAsSocialTarget ? 0 : interaction.Target.CharacterGUID),
			TargetCharacterMovesAndTurn = action.SocialTargetCharacterMovesAndTurn,
			GroupSize = socialGroup.CharactersInGroup.Count,
			MinimumDistanceBetweenCharacters = action.MinimumDistanceBetweenCharacters
		}, requiredDistance, socialGroupCluster.PreviousSocialGroupClusterPlacement));
		if (SocialClusterOutputs.ContainsKey(socialGroupCluster.GUID))
		{
			SocialClusterOutputs[socialGroupCluster.GUID] = value;
		}
		else
		{
			SocialClusterOutputs.Add(socialGroupCluster.GUID, value);
		}
		socialGroupCluster.SocialPlacement = value.SocialPlacement;
		return value.SocialPlacement;
	}

	private SocialGroup.SocialGroupCluster CreateSocialGroupClusterIn(SocialGroup socialGroup)
	{
		SocialGroup.SocialGroupCluster socialGroupCluster = new SocialGroup.SocialGroupCluster(AssetManager.GetNewGUID());
		foreach (ulong item in socialGroup.CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			Logger<SocialGroupManager>.GetLogger()?.LogCharacterSocialGroup(character, socialGroup, "Adding to social Group", "CreateSocialGroupClusterIn", 643, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
			socialGroupCluster.CharactersInCluster.Add(new SocialGroup.SocialGroupCluster.CharacterGuidAndStatus(item, SocialGroup.SocialGroupCluster.CharacterStatus.BeforeInCluster));
		}
		socialGroupCluster.CurrentStatus = SocialGroup.ClusterStatus.BeforeForming;
		if (socialGroup.Clusters.Count != 0)
		{
			socialGroupCluster.PreviousSocialGroupClusterPlacement = socialGroup.Clusters.Last().SocialPlacement;
		}
		socialGroup.Clusters.Add(socialGroupCluster);
		return socialGroupCluster;
	}

	private SocialPlacement RecreateSocialGroupCluster(AssetCharacterDataInteraction interaction, ActionUnit action)
	{
		(SocialGroup, SocialGroup.SocialGroupCluster) socialGroupCluster = GetSocialGroupCluster(interaction.SocialGroupGUID, interaction.SocialGroupClusterGUID);
		SocialGroup item = socialGroupCluster.Item1;
		SocialGroup.SocialGroupCluster item2 = socialGroupCluster.Item2;
		item2.PreviousSocialGroupClusterPlacement = item2.SocialPlacement;
		return CreateSocialCluster(interaction, action, item, item2);
	}

	public static SocialGroup.SocialGroupCluster FormSocialGroupCluster(ActionUnit action, SocialGroup.SocialGroupCluster socialGroupCluster)
	{
		if (socialGroupCluster.CurrentStatus != SocialGroup.ClusterStatus.BeforeForming)
		{
			return null;
		}
		socialGroupCluster.CancelSocialClusterIfAnyoneLeave = action.CancelSocialClusterIfAnyoneLeave;
		socialGroupCluster.CurrentStatus = SocialGroup.ClusterStatus.Forming;
		socialGroupCluster.FormedCondition = action.SocialClusterInPositionCondition;
		return socialGroupCluster;
	}

	public static void SetConversationTalkerListener(SocialGroup socialGroup, ulong talkerCharacterGUID, ulong listenerCharacterGUID)
	{
		if (listenerCharacterGUID == talkerCharacterGUID)
		{
			listenerCharacterGUID = 0uL;
		}
		socialGroup.TalkerCharacter = talkerCharacterGUID;
		socialGroup.MainListenerCharacter = listenerCharacterGUID;
		socialGroup.ConversationIsDirty = true;
		if (socialGroup.CharactersInGroup.Count == 2 && listenerCharacterGUID == 0L)
		{
			socialGroup.MainListenerCharacter = socialGroup.CharactersInGroup.FirstOrDefault((ulong x) => x != talkerCharacterGUID);
		}
	}

	public static List<(AssetCharacter character, CurrentAction conversationAction)> GetGroupCharactersInConversation(SocialGroup group)
	{
		List<(AssetCharacter, CurrentAction)> list = new List<(AssetCharacter, CurrentAction)>();
		foreach (ulong item in group.CharactersInGroup)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(item);
			if (characterByGUID != null)
			{
				CurrentAction characterCurrentConversationAction = GetCharacterCurrentConversationAction(characterByGUID, group.GUID);
				if (characterCurrentConversationAction != null)
				{
					list.Add((characterByGUID, characterCurrentConversationAction));
				}
			}
		}
		return list;
	}

	public static CurrentAction GetCharacterCurrentConversationAction(AssetCharacter character, ulong socialGroupGUID)
	{
		Actions actions = Settings.Get<Actions>();
		foreach (AssetCharacterDataInteraction item in character.Data.CurrentInteractionsInQueue)
		{
			if (item.State != AssetCharacterDataInteractionState.Running || item.SocialGroupGUID != socialGroupGUID)
			{
				continue;
			}
			foreach (CurrentAction currentAction in item.CurrentActionList)
			{
				if (currentAction.State == AssetCharacterDataCurrentActionState.Running && actions.GetActionByGUID(currentAction.ActionSettingGUID).HasConversation)
				{
					return currentAction;
				}
			}
		}
		return null;
	}

	private static (Vector3 TargetPosition, float TargetFowardAngle, float RequiredDistance) FindSocialTarget(AssetCharacterDataInteraction interaction, ActionUnit action)
	{
		Vector3 vector = interaction.ClickedWorldPosition;
		float num = 0f;
		float item = -1f;
		if (interaction.Target.CharacterGUID != 0 && !action.IgnoreTargetCharacterAsSocialTarget)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(interaction.Target.CharacterGUID);
			if (character != null)
			{
				vector = character.Data.Position;
				num = character.Data.Rotation.eulerAngles.y;
				Logger<SocialGroupManager>.GetLogger()?.LogMsg($"TargetCharacterGUID: {interaction.Target.CharacterGUID} angle : {num} at position {vector}", "FindSocialTarget", 763, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
			}
		}
		if (interaction.Item != null && !action.IgnoreTargetItemAsSocialTarget)
		{
			num = interaction.Item.transform.rotation.eulerAngles.y;
			vector = interaction.Item.transform.position;
			Logger<SocialGroupManager>.GetLogger()?.LogMsg($"ItemInstanceID: {interaction.ItemInstanceID} at position {vector} with angle : {num}", "FindSocialTarget", 771, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
		}
		else if (interaction.ItemInstanceID > 0 && !action.IgnoreTargetItemAsSocialTarget)
		{
			ItemObjectRoot itemByInstanceID = ItemManager.Instance.GetItemByInstanceID(interaction.ItemInstanceID);
			if (itemByInstanceID != null)
			{
				num = itemByInstanceID.transform.rotation.eulerAngles.y;
				vector = itemByInstanceID.transform.position;
				vector.y = ItemManager.GetBestYPosition(itemByInstanceID).yPosition;
				Logger<SocialGroupManager>.GetLogger()?.LogMsg($"ItemInstanceID: {interaction.ItemInstanceID} at position {vector} with angle : {num}", "FindSocialTarget", 782, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupManager.cs");
			}
		}
		if (action.Animation != 0)
		{
			AnimationUnit animationByGUID = Settings.Get<Animations>().GetAnimationByGUID(action.Animation);
			if (animationByGUID != null)
			{
				item = animationByGUID.DistanceFromTarget;
			}
		}
		return (TargetPosition: vector, TargetFowardAngle: num, RequiredDistance: item);
	}
}
