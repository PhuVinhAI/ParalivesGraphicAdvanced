using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class UpdateSocialGroups : ParaSystemBase
{
	public override void Update()
	{
		Interactions interactions = Settings.Get<Interactions>();
		List<SocialGroup> list = new List<SocialGroup>();
		foreach (SocialGroup socialGroup in SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups)
		{
			foreach (SocialGroupInteraction interaction in socialGroup.Interactions)
			{
				InteractionUnit interactionByGUID = interactions.GetInteractionByGUID(interaction.NewInteractionValues.InteractionSettingGUID);
				if (interactionByGUID != null)
				{
					UpdateSocialGroupActivityForming(socialGroup, interaction);
					if (ShouldDisbandGroup(socialGroup, interactionByGUID))
					{
						SocialGroupManager.Instance.DisbandGroup(socialGroup.GUID);
					}
				}
			}
			if (socialGroup.CharactersInGroup.Count == 0)
			{
				list.Add(socialGroup);
				Logger<UpdateSocialGroups>.GetLogger()?.LogSocialGroup(socialGroup, $"Disbanding group {socialGroup.GUID} because no characters in group", "Update", 38, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateSocialGroups.cs");
				break;
			}
			UpdateTimeSinceLastInteracted(socialGroup);
			UpdateConversation(socialGroup);
		}
		foreach (SocialGroup item in list)
		{
			SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData.SocialGroups.Remove(item);
		}
		SocialGroupManager.Instance.Update();
	}

	private void UpdateSocialGroupActivityForming(SocialGroup group, SocialGroupInteraction socialInteraction)
	{
		if (socialInteraction.CurrentActivity == null)
		{
			return;
		}
		foreach (SocialGroup.SocialGroupCluster cluster in group.Clusters)
		{
			if (cluster.FormedCondition != SocialClusterInPositionCondition.IdleUntilSocialActivityLeaderInPosition || cluster.CurrentStatus != SocialGroup.ClusterStatus.Forming || !socialInteraction.CurrentActivity.LeaderIsDoingActivity)
			{
				continue;
			}
			foreach (SocialGroup.SocialGroupCluster.CharacterGuidAndStatus item in cluster.CharactersInCluster)
			{
				if (item.Status == SocialGroup.SocialGroupCluster.CharacterStatus.WaitingForOthersToStart)
				{
					cluster.SetCharacterStatus(item.CharacterGUID, SocialGroup.SocialGroupCluster.CharacterStatus.DoingInteraction);
				}
			}
			cluster.CurrentStatus = SocialGroup.ClusterStatus.Active;
			Logger<UpdateSocialGroups>.GetLogger()?.LogSocialGroup(group, $"Forming social cluster {cluster.GUID}", "UpdateSocialGroupActivityForming", 74, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateSocialGroups.cs");
		}
	}

	private bool ShouldDisbandGroup(SocialGroup group, InteractionUnit interactionUnit)
	{
		if (group.CharactersInGroup.Count == 0)
		{
			return true;
		}
		SocialGroupRuleUnit socialGroupRule = Settings.Get<SocialGroups>().GetSocialGroupRuleByGUID(interactionUnit.SocialGroupRule);
		if (socialGroupRule == null)
		{
			return false;
		}
		if (group.CharactersInGroup.Count == 1 && Disband(group.CharactersInGroup[0]))
		{
			return true;
		}
		int num = group.CharactersInGroup.Count;
		ulong characterToKeep = 0uL;
		if (group.CharactersInGroup.Count > 1)
		{
			num = 0;
			foreach (ulong item in group.CharactersInGroup)
			{
				if (CharacterManager.Instance.GetCharacterByGUID(item).IsVisualLoaded)
				{
					num++;
					characterToKeep = item;
				}
			}
		}
		if (num == 1 && Disband(characterToKeep))
		{
			return true;
		}
		return false;
		bool Disband(ulong characterGUID)
		{
			bool result = false;
			SocialGroupTrigger[] triggers = socialGroupRule.Triggers;
			foreach (SocialGroupTrigger socialGroupTrigger in triggers)
			{
				if (socialGroupTrigger.Trigger == SocialGroupTrigger.Triggers.IfAlone)
				{
					Logger<UpdateSocialGroups>.GetLogger()?.LogSocialGroup(group, "Disbanding because only one loaded/character in group. With current interaction: " + interactionUnit.DisplayName + ".", "ShouldDisbandGroup", 98, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateSocialGroups.cs");
					OutcomeData data = new OutcomeData
					{
						CharacterGUID = characterGUID,
						SocialGroupGUID = group.GUID
					};
					Outcome[] outcomes = socialGroupTrigger.Outcomes;
					foreach (Outcome outcome in outcomes)
					{
						OutcomeManager.Instance.ProcessOutcome(outcome, data);
					}
					result = true;
				}
			}
			return result;
		}
	}

	private void UpdateTimeSinceLastInteracted(SocialGroup group)
	{
		foreach (ulong item in group.CharactersInGroup)
		{
			foreach (ulong item2 in group.CharactersInGroup)
			{
				if (item != item2)
				{
					AssetCharacterRelationshipData relationshipBetweenCharacters = RelationshipManager.Instance.GetRelationshipBetweenCharacters(item, item2);
					if (relationshipBetweenCharacters != null)
					{
						relationshipBetweenCharacters.TimestampOfLastInteracted = ParaTime.TotalMinutes;
					}
				}
			}
		}
	}

	private void UpdateConversation(SocialGroup group)
	{
		Together together = Settings.Get<Together>();
		List<(AssetCharacter, CurrentAction)> groupCharactersInConversation = SocialGroupManager.GetGroupCharactersInConversation(group);
		if (groupCharactersInConversation.Count <= 1)
		{
			group.CurrentConversationTag = 0uL;
			return;
		}
		if (group.TalkerCharacter == 0L)
		{
			if (groupCharactersInConversation.Count <= 1)
			{
				return;
			}
			FindGroupTalkerAndListenerOnStart(group);
			group.ConversationIsDirty = true;
		}
		if (group.CurrentConversationTag == 0L)
		{
			group.ConversationIsDirty = true;
		}
		if (group.ConversationIsDirty)
		{
			ResetCharactersAnimation(group, groupCharactersInConversation);
			group.ConversationIsDirty = false;
		}
		if (group.CurrentConversationTag != together.DefaultConversationTag && ParaTime.TotalMinutes > group.LastTimeConversationChanged + 1f)
		{
			FindGroupTalkerAndListener(group);
			group.CurrentConversationTag = together.DefaultConversationTag;
			group.LastTimeConversationChanged = ParaTime.TotalMinutes;
			group.NextAutomaticConversationChange = ParaTime.TotalMinutes + (float)Random.Range(together.ConversationTalkerAndListenerChangeDelayMin, together.ConversationTalkerAndListenerChangeDelayMax);
		}
		if (ParaTime.TotalMinutes > group.NextAutomaticConversationChange)
		{
			FindGroupTalkerAndListener(group);
			group.LastTimeConversationChanged = ParaTime.TotalMinutes;
			group.NextAutomaticConversationChange = ParaTime.TotalMinutes + (float)Random.Range(together.ConversationTalkerAndListenerChangeDelayMin, together.ConversationTalkerAndListenerChangeDelayMax);
			group.ConversationIsDirty = true;
		}
	}

	private static void FindGroupTalkerAndListenerOnStart(SocialGroup group)
	{
		if (group.CharactersInGroup.Count != 0)
		{
			group.MainListenerCharacter = 0uL;
			List<ulong> list = HouseholdManager.Instance.CurrentHousehold.Data.Characters.Where((ulong x) => group.CharactersInGroup.Contains(x)).ToList();
			List<ulong> list2 = group.CharactersInGroup.Except(list).ToList();
			if (list.Count > 0)
			{
				group.TalkerCharacter = list[Random.Range(0, list.Count)];
				list.Remove(group.TalkerCharacter);
			}
			else if (list2.Count > 0)
			{
				group.TalkerCharacter = list2[Random.Range(0, list2.Count)];
				list2.Remove(group.TalkerCharacter);
			}
			if (list2.Count > 0)
			{
				group.MainListenerCharacter = list2[Random.Range(0, list2.Count)];
			}
			else if (list.Count > 0)
			{
				group.MainListenerCharacter = list[Random.Range(0, list.Count)];
			}
		}
	}

	private static void FindGroupTalkerAndListener(SocialGroup group)
	{
		if (group.CharactersInGroup.Count == 0)
		{
			return;
		}
		group.TalkerCharacter = group.CharactersInGroup[Random.Range(0, group.CharactersInGroup.Count)];
		group.MainListenerCharacter = 0uL;
		if (group.CharactersInGroup.Count > 1)
		{
			ulong num;
			for (num = group.CharactersInGroup[Random.Range(0, group.CharactersInGroup.Count)]; num == group.TalkerCharacter; num = group.CharactersInGroup[Random.Range(0, group.CharactersInGroup.Count)])
			{
			}
			group.MainListenerCharacter = num;
		}
	}

	private static void ResetCharactersAnimation(SocialGroup group, List<(AssetCharacter character, CurrentAction conversationAction)> charactersInConversation)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(group.TalkerCharacter);
		foreach (var item in charactersInConversation)
		{
			var (assetCharacter, _) = item;
			item.conversationAction.Data.AnimationWasInited = false;
			List<AssetCharacterDataInteraction> currentInteractionsInQueue = assetCharacter.Data.CurrentInteractionsInQueue;
			for (int i = 0; i < currentInteractionsInQueue.Count; i++)
			{
				AssetCharacterDataInteraction assetCharacterDataInteraction = currentInteractionsInQueue[i];
				if (assetCharacterDataInteraction.State != AssetCharacterDataInteractionState.Running || assetCharacterDataInteraction.AnimationContainerPlayingData == null)
				{
					continue;
				}
				assetCharacterDataInteraction.AnimationContainerPlayingData.HierarchyCursor.RemoveAt(assetCharacterDataInteraction.AnimationContainerPlayingData.HierarchyCursor.Count - 1);
				AssetManager.Instance.GetAssetOfType<AssetAnimation>(assetCharacterDataInteraction.AnimationContainerPlayingData.CurrentlyPlayingAnimation.AnimationAsset);
				foreach (ulong item2 in assetCharacterDataInteraction.AnimationContainerPlayingData.AudiosToStop)
				{
					item2.Stop(assetCharacter.GUID);
				}
				assetCharacterDataInteraction.AnimationContainerPlayingData.AudiosToStop.Clear();
			}
			if (assetCharacter.GUID == characterByGUID.GUID)
			{
				AssetCharacter characterByGUID2 = CharacterManager.Instance.GetCharacterByGUID(group.MainListenerCharacter);
				if (characterByGUID2 != null)
				{
					Vector3 forward = characterByGUID2.Data.Position - characterByGUID.Data.Position;
					forward.y = 0f;
					characterByGUID.Data.Rotation = Quaternion.LookRotation(forward);
				}
			}
			else
			{
				Vector3 forward2 = characterByGUID.Data.Position - assetCharacter.Data.Position;
				forward2.y = 0f;
				assetCharacter.Data.Rotation = Quaternion.LookRotation(forward2);
			}
		}
	}
}
