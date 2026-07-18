using System;
using System.Collections.Generic;

[Serializable]
public class AssetCharacterGoalData
{
	public ulong GoalGUID;

	public ulong OfferedBy;

	public ulong TargetCharacter;

	public bool HasBeenRead;

	public bool HasBeenCompleted;

	public bool IsCompletedAndAllRewardsClaimed;

	public List<AssetCharacterGoalObjectiveData> Objectives = new List<AssetCharacterGoalObjectiveData>();

	public List<ulong> ClaimedRewards = new List<ulong>();
}
