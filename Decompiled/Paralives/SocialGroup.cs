using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

[Serializable]
public class SocialGroup
{
	[Serializable]
	public class SocialGroupCluster
	{
		public enum CharacterStatus
		{
			BeforeInCluster,
			GettingIntoPosition,
			WaitingForOthersToStart,
			DoingInteraction,
			WaitingForOthersToLeave,
			Leaving
		}

		[Serializable]
		public class CharacterGuidAndStatus
		{
			public ulong CharacterGUID;

			public CharacterStatus Status;

			public CharacterGuidAndStatus(ulong characterGUID, CharacterStatus status)
			{
				CharacterGUID = characterGUID;
				Status = status;
			}
		}

		public ulong GUID;

		public InteractionManager.NewInteractionValues NewInteractionValues;

		public List<CharacterGuidAndStatus> CharactersInCluster = new List<CharacterGuidAndStatus>();

		public SocialPlacement SocialPlacement;

		public bool CancelSocialClusterIfAnyoneLeave;

		public SocialClusterInPositionCondition FormedCondition;

		public ClusterStatus CurrentStatus;

		public SocialPlacement PreviousSocialGroupClusterPlacement;

		public int RequiredNumberOfCharactersToBeActive => FormedCondition switch
		{
			SocialClusterInPositionCondition.IdleUntilAllOthersInPosition => CharactersInCluster.Count, 
			SocialClusterInPositionCondition.IdleUntilAnyoneElseInPosition => 2, 
			_ => 0, 
		};

		public bool IsPending => CurrentStatus == ClusterStatus.BeforeForming;

		public SocialGroupCluster(ulong gUID)
		{
			GUID = gUID;
		}

		public bool HasCharacter(ulong characterGUID)
		{
			foreach (CharacterGuidAndStatus item in CharactersInCluster)
			{
				if (item.CharacterGUID == characterGUID)
				{
					return true;
				}
			}
			return false;
		}

		public void SetCharacterStatus(ulong characterGUID, CharacterStatus status)
		{
			for (int i = 0; i < CharactersInCluster.Count; i++)
			{
				if (CharactersInCluster[i].CharacterGUID == characterGUID)
				{
					CharactersInCluster[i].Status = status;
					return;
				}
			}
			CharactersInCluster.Add(new CharacterGuidAndStatus(characterGUID, status));
		}

		public bool TryGetCharacterStatus(ulong characterGUID, out CharacterStatus status)
		{
			foreach (CharacterGuidAndStatus item in CharactersInCluster)
			{
				if (item.CharacterGUID == characterGUID)
				{
					status = item.Status;
					return true;
				}
			}
			status = CharacterStatus.BeforeInCluster;
			return false;
		}

		public void RemoveCharacter(ulong characterGUID)
		{
			for (int i = 0; i < CharactersInCluster.Count; i++)
			{
				if (CharactersInCluster[i].CharacterGUID == characterGUID)
				{
					CharactersInCluster.RemoveAt(i);
					break;
				}
			}
		}
	}

	public enum ClusterStatus
	{
		BeforeForming,
		Forming,
		Active,
		Canceling,
		Done
	}

	public ulong GUID;

	public float TimestampCreated;

	public bool CreatedRelationships;

	public float TogetherEnergy;

	public float TogetherBarSpeed;

	public (bool hasInitiative, ulong npcGUID, TogetherCardChoice initiative) NPCInitiative = (hasInitiative: false, npcGUID: 0uL, initiative: default(TogetherCardChoice));

	public Dictionary<ulong, List<TogetherCardChoice>> CharacterChoices = new Dictionary<ulong, List<TogetherCardChoice>>();

	public List<TogetherCardChoice> StorytellerChoices = new List<TogetherCardChoice>();

	public int TogetherCardsUsed;

	public ulong TalkerCharacter;

	public ulong MainListenerCharacter;

	public float LastTimeConversationChanged;

	public float NextAutomaticConversationChange;

	public ulong CurrentConversationTag;

	public bool ConversationIsDirty;

	public List<ulong> CharactersInGroup = new List<ulong>();

	public List<SocialGroupCluster> Clusters = new List<SocialGroupCluster>();

	public List<SocialGroupInteraction> Interactions = new List<SocialGroupInteraction>();

	public SocialGroup(ulong gUID)
	{
		GUID = gUID;
	}

	public SocialGroup()
	{
	}

	public Vector3 GetPosition()
	{
		Vector3 vector = default(Vector3);
		foreach (ulong item in CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			if (character != null)
			{
				vector += character.Data.Position;
			}
		}
		return vector / CharactersInGroup.Count;
	}

	public SocialGroupInteraction GetInteractionByGUID(ulong currentInteractionGUID)
	{
		foreach (SocialGroupInteraction interaction in Interactions)
		{
			if (interaction.NewInteractionValues.CurrentInteractionGUID == currentInteractionGUID)
			{
				return interaction;
			}
		}
		return null;
	}

	public bool CharacterHasConversationRole(ulong characterGUID, CharacterConversationRole role)
	{
		if (CurrentConversationTag == 0L)
		{
			return role == CharacterConversationRole.None;
		}
		return role switch
		{
			CharacterConversationRole.Talker => characterGUID == TalkerCharacter, 
			CharacterConversationRole.MainListener => characterGUID == MainListenerCharacter, 
			_ => true, 
		};
	}

	public CharacterConversationRole GetCharacterConversationRole(ulong characterGUID)
	{
		if (CurrentConversationTag == 0L)
		{
			return CharacterConversationRole.None;
		}
		if (characterGUID == TalkerCharacter)
		{
			return CharacterConversationRole.Talker;
		}
		if (characterGUID == MainListenerCharacter)
		{
			return CharacterConversationRole.MainListener;
		}
		return CharacterConversationRole.OtherListener;
	}

	public override bool Equals(object obj)
	{
		if (obj is SocialGroup socialGroup)
		{
			return GUID == socialGroup.GUID;
		}
		return false;
	}

	public void SetCurrentConversationTag(ulong overrideConversationTag)
	{
		CurrentConversationTag = overrideConversationTag;
		LastTimeConversationChanged = ParaTime.TotalMinutes;
		ConversationIsDirty = true;
	}

	public bool CanIncreaseTogetherBar()
	{
		if (TogetherCardsUsed > 0)
		{
			return true;
		}
		foreach (ulong item in CharactersInGroup)
		{
			AssetCharacter character = AssetManager.Instance.GetCharacter(item);
			if (character == null)
			{
				continue;
			}
			foreach (AssetCharacterDataInteraction item2 in character.Data.CurrentInteractionsInQueue)
			{
				if (item2.IsLocomotionRunning)
				{
					return false;
				}
			}
		}
		return true;
	}
}
