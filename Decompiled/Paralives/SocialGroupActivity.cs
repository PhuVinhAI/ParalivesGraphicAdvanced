using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

[Serializable]
public class SocialGroupActivity
{
	public enum CharacterState
	{
		None,
		PreJoin,
		WaitingBeforeActivity,
		MovingToActivity,
		DoingActivity,
		WaitingAfterActivity,
		Done
	}

	public SocialActivityType SocialActivityType;

	public List<(ulong CharacterGuid, CharacterState CharacterState)> CharactersState = new List<(ulong, CharacterState)>();

	public List<(ulong CharacterGuid, ulong actionUnitGUID)> CharactersAction = new List<(ulong, ulong)>();

	public List<ulong> Actions;

	public Vector3 HangoutLocation;

	public ulong LeaderCharacterGUID;

	public bool LeaderIsDoingActivity;

	public bool LeaderIsDoneWithActivity;

	public int TargetItemInstanceID;

	public bool HasToUseTheSameItem;

	public ContextRequirement SkipWaitingPreActivityForCharacterCondition;

	public List<ulong> RoundRobinLeaderOrder = new List<ulong>();

	public CharacterState GetCharacterState(ulong characterGUID)
	{
		foreach (var item in CharactersState)
		{
			if (item.CharacterGuid == characterGUID)
			{
				return item.CharacterState;
			}
		}
		return CharacterState.PreJoin;
	}

	public void SetCharacterState(ulong characterGUID, CharacterState state)
	{
		for (int i = 0; i < CharactersState.Count; i++)
		{
			if (CharactersState[i].CharacterGuid == characterGUID)
			{
				CharactersState[i] = (characterGUID, state);
				break;
			}
		}
	}

	public void SetCharacterAction(ulong characterGUID, ulong actionUnitGUID)
	{
		for (int i = 0; i < CharactersAction.Count; i++)
		{
			if (CharactersAction[i].CharacterGuid == characterGUID)
			{
				CharactersAction[i] = (characterGUID, actionUnitGUID);
				return;
			}
		}
		CharactersAction.Add((characterGUID, actionUnitGUID));
	}

	public ulong GetCharacterAction(ulong characterGUID)
	{
		foreach (var item in CharactersAction)
		{
			if (item.CharacterGuid == characterGUID)
			{
				return item.actionUnitGUID;
			}
		}
		return 0uL;
	}

	public void RemoveCharacterAction(ulong characterGUID)
	{
		for (int i = 0; i < CharactersAction.Count; i++)
		{
			if (CharactersAction[i].CharacterGuid == characterGUID)
			{
				CharactersAction.RemoveAt(i);
				break;
			}
		}
	}
}
