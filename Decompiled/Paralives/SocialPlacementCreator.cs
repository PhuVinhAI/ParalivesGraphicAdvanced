using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public static class SocialPlacementCreator
{
	public static SocialPlacement Create(List<SocialClusterPositionScores> candidateScored, List<SocialClusterCharacter> characters, SocialClusterCreationEnvironment environment, ulong standingPostureGUID, GaussianParameters placementProximityMalus, LogStringBuilder logStringBuilder = null)
	{
		if (logStringBuilder != null)
		{
			logStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"Target: {environment.SocialTargetPosition}", 16, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
			logStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"Characters: {characters.Count}", 17, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
			logStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"Candidate positions: {candidateScored.Count}", 18, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
		}
		List<ulong> list = (from x in characters
			where x.CarriedByCharacterGUID == 0
			select x.CharacterGUID).ToList();
		List<SocialPlacementUnit> list2 = new List<SocialPlacementUnit>();
		if (environment.TargetCharacterGUID != 0L)
		{
			list.Remove(environment.TargetCharacterGUID);
			RemoveAllNearbyPositionsAndDoProximityMalusOnOthers(candidateScored, environment.SocialTargetPosition, environment.MinimumDistanceBetweenCharacters, placementProximityMalus, characters.Count);
			if (environment.TargetCharacterMovesAndTurn)
			{
				SocialClusterCandidatePosition candidatePosition = SocialClusterCandidatePosition.CreateFloorPosition(environment.SocialTargetPosition, environment.SocialTargetLookingAngleDegree, standingPostureGUID);
				SocialPlacementUnit item = CandicatePositionToPlacementUnit(environment, environment.TargetCharacterGUID, candidatePosition);
				list2.Add(item);
				logStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Setting a Floor position for target character {environment.TargetCharacterGUID} at {environment.SocialTargetPosition} looking at {environment.SocialTargetLookingAngleDegree}°.", 36, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
			}
			else
			{
				SocialPlacementUnit item2 = SocialPlacementUnit.CreateDontMove(environment.TargetCharacterGUID);
				list2.Add(item2);
				logStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Setting a DontMove position for target character {environment.TargetCharacterGUID}.", 42, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
			}
		}
		while (true)
		{
			if (logStringBuilder != null)
			{
				int num = candidateScored.Count((SocialClusterPositionScores x) => x.Available);
				logStringBuilder.AppendLine(StaticLoggerUtils.GetUrledMsg($"{list.Count} Characters left to place, {num} candidate positions available.", 51, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
			}
			SocialPlacementUnit socialPlacementUnit = FindNextBestCharacterPlacement(candidateScored, environment, list, logStringBuilder);
			if (socialPlacementUnit == null)
			{
				break;
			}
			list.Remove(socialPlacementUnit.CharacterGUID);
			if (list.Count != 0)
			{
				RemoveAllNearbyPositionsAndDoProximityMalusOnOthers(candidateScored, socialPlacementUnit.Position, environment.MinimumDistanceBetweenCharacters, placementProximityMalus, characters.Count);
			}
			list2.Add(socialPlacementUnit);
		}
		foreach (SocialClusterCharacter item4 in characters.Where((SocialClusterCharacter x) => x.CarriedByCharacterGUID != 0).ToList())
		{
			logStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Character {item4.CharacterGUID} is being held by {item4.CarriedByCharacterGUID}, setting a DontMove position for them.", 68, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
			SocialPlacementUnit item3 = SocialPlacementUnit.CreateDontMove(item4.CharacterGUID);
			list2.Add(item3);
		}
		logStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Finished placing characters. {list.Count} characters were not placed.", 73, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
		if (list.Count != 0)
		{
			logStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsgError("Not enough positions to place all the characters.", 78, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
		}
		Vector3 value;
		if (environment.TargetCharacterGUID != 0L)
		{
			SocialPlacementUnit socialPlacementUnit2 = list2[0];
			if (list2.Count != 1)
			{
				Vector3 position = list2[1].Position;
				socialPlacementUnit2.TargetRotationY = Quaternion.LookRotation(position - socialPlacementUnit2.Position, Vector3.up).eulerAngles.y;
			}
		}
		else if (environment.OverrideLookAtPosition.IsSome(out value))
		{
			foreach (SocialPlacementUnit item5 in list2)
			{
				item5.TargetRotationY = Quaternion.LookRotation(value - item5.Position, Vector3.up).eulerAngles.y;
			}
		}
		return new SocialPlacement
		{
			CharacterPlacement = list2
		};
	}

	private static SocialPlacementUnit FindNextBestCharacterPlacement(List<SocialClusterPositionScores> candidatesScored, SocialClusterCreationEnvironment environment, List<ulong> charactersRemaingToPlace, LogStringBuilder logStringBuilder = null)
	{
		float num = 0f;
		SocialClusterCandidatePosition candidatePosition = default(SocialClusterCandidatePosition);
		ulong num2 = 0uL;
		foreach (SocialClusterPositionScores item in candidatesScored)
		{
			if (!item.Available)
			{
				continue;
			}
			foreach (var (num3, scoreListAndTotal) in item.CharacterScores)
			{
				if (charactersRemaingToPlace.Contains(num3))
				{
					float num4 = scoreListAndTotal.TotalScore + item.PositionScores.TotalScore;
					if (num4 > num)
					{
						num = num4;
						candidatePosition = item.CandidatePosition;
						num2 = num3;
					}
				}
			}
		}
		if (num2 == 0L)
		{
			return null;
		}
		logStringBuilder?.AppendLine(StaticLoggerUtils.GetUrledMsg($"Best candidate position found for character {num2} at position {candidatePosition.Position} with score {num}.", 144, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\SocialCluster\\SocialPlacementCreator.cs"));
		return CandicatePositionToPlacementUnit(environment, num2, candidatePosition);
	}

	private static void RemoveAllNearbyPositionsAndDoProximityMalusOnOthers(List<SocialClusterPositionScores> candidatesScored, Vector3 positionTaken, float radius, GaussianParameters placementProximityMalus, int groupSize)
	{
		for (int i = 0; i < candidatesScored.Count; i++)
		{
			SocialClusterPositionScores socialClusterPositionScores = candidatesScored[i];
			float num = Vector3.Distance(socialClusterPositionScores.CandidatePosition.Position, positionTaken);
			if (num < radius)
			{
				socialClusterPositionScores.Available = false;
				socialClusterPositionScores.PositionScores.Scores[3] = -1f;
				socialClusterPositionScores.PositionScores.TotalScore -= 1f;
			}
			else if (placementProximityMalus != null)
			{
				float num2 = placementProximityMalus.Score(num, groupSize);
				socialClusterPositionScores.PositionScores.Scores[3] -= num2;
				socialClusterPositionScores.PositionScores.TotalScore -= num2;
			}
		}
	}

	public static SocialPlacementUnit CandicatePositionToPlacementUnit(SocialClusterCreationEnvironment environment, ulong characterGUID, SocialClusterCandidatePosition candidatePosition)
	{
		Vector3 vector = environment.SocialTargetPosition - candidatePosition.Position;
		Quaternion quaternion = Quaternion.identity;
		if (vector != Vector3.zero)
		{
			quaternion = Quaternion.LookRotation(vector, Vector3.up);
		}
		return candidatePosition.Type switch
		{
			SocialClusterCandidatePosition.Types.Floor => SocialPlacementUnit.CreateFloorPosition(characterGUID, candidatePosition.Position, quaternion.eulerAngles.y), 
			SocialClusterCandidatePosition.Types.Posture => SocialPlacementUnit.CreatePosturedPosition(characterGUID, candidatePosition.Position, candidatePosition.ItemSlotGUID, candidatePosition.ItemInstanceID, candidatePosition.PostureGUID, candidatePosition.InteractionGUIDToPerformOnItemSlot), 
			SocialClusterCandidatePosition.Types.ItemSlot => SocialPlacementUnit.CreateTargetItemSlot(characterGUID, candidatePosition.ItemInstanceID, candidatePosition.ItemSlotGUID, candidatePosition.Position, candidatePosition.LookingAngleDegree), 
			_ => throw new NotImplementedException(), 
		};
	}
}
