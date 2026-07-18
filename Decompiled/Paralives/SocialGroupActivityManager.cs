using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public sealed class SocialGroupActivityManager
{
	private static readonly Lazy<SocialGroupActivityManager> lazy = new Lazy<SocialGroupActivityManager>(() => new SocialGroupActivityManager());

	public static SocialGroupActivityManager Instance => lazy.Value;

	private SocialGroupData Data => SavedGameManager.Instance.CurrentSavedGame.Data.SocialGroupData;

	public SocialGroupActivity CreateSocialGroupActivityInGroup(SocialGroup group, SocialGroupInteraction socialInteraction, List<ulong> actions, SocialActivityType socialActivityType, Vector3 targetPosition, int targetItemInstanceID, UlongAndGuid[] socialActivityItemFinderRule, bool hasToUseTheSameItem, ContextRequirement SkipWaitingPreActivityForCharacterCondition)
	{
		SocialGroupActivity socialGroupActivity = new SocialGroupActivity
		{
			LeaderCharacterGUID = group.CharactersInGroup[0],
			SocialActivityType = socialActivityType,
			TargetItemInstanceID = targetItemInstanceID,
			HasToUseTheSameItem = hasToUseTheSameItem,
			SkipWaitingPreActivityForCharacterCondition = SkipWaitingPreActivityForCharacterCondition
		};
		foreach (ulong item in group.CharactersInGroup)
		{
			socialGroupActivity.CharactersState.Add((item, SocialGroupActivity.CharacterState.PreJoin));
		}
		socialGroupActivity.Actions = actions.ToList();
		FindHangoutLocation(group, socialGroupActivity, targetPosition);
		FindTargetItemLocator(group, socialGroupActivity, socialActivityItemFinderRule);
		socialInteraction.CurrentActivity = socialGroupActivity;
		return socialGroupActivity;
	}

	private void FindTargetItemLocator(SocialGroup group, SocialGroupActivity activity, UlongAndGuid[] socialActivityItemFinderRules)
	{
	}

	private void FindHangoutLocation(SocialGroup group, SocialGroupActivity activity, Vector3 targetPosition)
	{
		Vector3 vector = group.GetPosition() - targetPosition;
		vector.y = 0f;
		vector.Normalize();
		PathfindingManager.GroundCastResult groundCastResult = PathfindingManager.GroundCastAtWorldPositionByRaycast(targetPosition + vector * 4f, 10f);
		if (groundCastResult.Hit)
		{
			activity.HangoutLocation = groundCastResult.HitPosition;
		}
		else
		{
			activity.HangoutLocation = targetPosition + vector * 4f;
		}
	}

	public void MarkCharacterAsDoingActivity(ulong socialGroupGUID, ulong interactionGUID, ulong characterGUID)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroupByGUID != null)
		{
			SocialGroupInteraction interactionByGUID = socialGroupByGUID.GetInteractionByGUID(interactionGUID);
			if (interactionByGUID != null && interactionByGUID.CurrentActivity != null && interactionByGUID.CurrentActivity.LeaderCharacterGUID == characterGUID)
			{
				Logger<SocialGroupActivityManager>.GetLogger()?.LogSocialGroup(socialGroupByGUID, $"Marking {characterGUID} as leader doing activity", "MarkCharacterAsDoingActivity", 88, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Characters\\Managers\\SocialGroupActivityManager.cs");
				interactionByGUID.CurrentActivity.LeaderIsDoingActivity = true;
			}
		}
	}

	public void SetCharacterActivityStatus(ulong socialGroupGUID, ulong interactionGUID, ulong characterGUID, SocialGroupActivity.CharacterState newState)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroupByGUID != null)
		{
			SocialGroupInteraction interactionByGUID = socialGroupByGUID.GetInteractionByGUID(interactionGUID);
			if (interactionByGUID != null && interactionByGUID.CurrentActivity != null)
			{
				interactionByGUID.CurrentActivity.SetCharacterState(characterGUID, newState);
			}
		}
	}

	public (SocialGroup group, SocialGroupInteraction interaction) GetSocialGroupAndInteractionByGUID(ulong socialGroupGUID, ulong interactionGUID)
	{
		SocialGroup socialGroupByGUID = SocialGroupManager.Instance.GetSocialGroupByGUID(socialGroupGUID);
		if (socialGroupByGUID == null)
		{
			return (group: null, interaction: null);
		}
		SocialGroupInteraction interactionByGUID = socialGroupByGUID.GetInteractionByGUID(interactionGUID);
		if (interactionByGUID == null)
		{
			return (group: null, interaction: null);
		}
		if (interactionByGUID.CurrentActivity == null)
		{
			return (group: null, interaction: null);
		}
		return (group: socialGroupByGUID, interaction: interactionByGUID);
	}
}
