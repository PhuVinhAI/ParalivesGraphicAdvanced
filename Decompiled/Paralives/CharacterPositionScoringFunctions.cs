using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public static class CharacterPositionScoringFunctions
{
	public static void Score(List<SocialClusterPositionScores> candidatesScored, SocialClusterManager.SocialClusterCreationParameter parameters)
	{
		foreach (SocialClusterCharacter character in parameters.Characters)
		{
			if (character.CarriedByCharacterGUID != 0)
			{
				continue;
			}
			foreach (SocialClusterPositionScores item2 in candidatesScored)
			{
				ScoreListAndTotal item = ScoreCanditatePosition(parameters, item2.CandidatePosition, character);
				item2.CharacterScores.Add((character.CharacterGUID, item));
			}
		}
	}

	private static ScoreListAndTotal ScoreCanditatePosition(SocialClusterManager.SocialClusterCreationParameter parameters, SocialClusterCandidatePosition candidatePosition, SocialClusterCharacter character)
	{
		ScoreListAndTotal result = new ScoreListAndTotal
		{
			Scores = new float[3]
		};
		float num = ScoreCharactersDistanceToMoveToPosition(candidatePosition, character, parameters.SocialClusterUnit.DistanceToMoveToPosition);
		result.Scores[0] = num;
		result.TotalScore = num;
		float num2 = ScoreCharacterKeepSameItemSlot(candidatePosition, character);
		result.Scores[1] = num2;
		result.TotalScore += num2;
		float num3 = ScoreCharacterKeepPreviousClusterPlacement(candidatePosition, character, parameters.SocialClusterUnit.KeepPreviousPositionScoreBonus, parameters.PreviousSocialPlacement);
		result.Scores[2] = num3;
		result.TotalScore += num3;
		return result;
	}

	private static float ScoreCharacterKeepPreviousClusterPlacement(SocialClusterCandidatePosition candidatePosition, SocialClusterCharacter character, float keepPreviousPositionScoreBonus, SocialPlacement previousSocialPlacement)
	{
		if (previousSocialPlacement == null)
		{
			return 0f;
		}
		if (previousSocialPlacement.CharacterPlacement == null)
		{
			return 0f;
		}
		SocialPlacementUnit socialPlacementUnit = previousSocialPlacement.CharacterPlacement.FirstOrDefault((SocialPlacementUnit x) => x.CharacterGUID == character.CharacterGUID);
		if (socialPlacementUnit == null)
		{
			return 0f;
		}
		if (Vector3.Distance(socialPlacementUnit.Position, candidatePosition.Position) > 0.1f)
		{
			return 0f;
		}
		return keepPreviousPositionScoreBonus;
	}

	public static float ScoreCharactersDistanceToMoveToPosition(SocialClusterCandidatePosition candidatePosition, SocialClusterCharacter character, GaussianParameters distanceGaussian)
	{
		if (distanceGaussian == null)
		{
			return 0f;
		}
		return GaussianScore(Vector3.Distance(character.Position, candidatePosition.Position), distanceGaussian.Amplitude, distanceGaussian.Mean, distanceGaussian.Width);
	}

	public static float ScoreCharacterKeepSameItemSlot(SocialClusterCandidatePosition candidatePosition, SocialClusterCharacter character)
	{
		if (character.CurrentUsedItemSlots == null)
		{
			return 0f;
		}
		for (int i = 0; i < character.CurrentUsedItemSlots.Count; i++)
		{
			ItemIDAndSlot itemIDAndSlot = character.CurrentUsedItemSlots[i];
			if (itemIDAndSlot.ItemInstanceID == candidatePosition.ItemInstanceID && itemIDAndSlot.ItemSlotGUID.Contains(candidatePosition.ItemSlotGUID))
			{
				return 1f;
			}
		}
		return 0f;
	}

	public static float GaussianScore(float value, float gaussianAmplitude, float gaussianMean, float gaussianWidth)
	{
		return gaussianAmplitude * Mathf.Exp((0f - Mathf.Pow(value - gaussianMean, 2f)) / (2f * Mathf.Pow(gaussianWidth, 2f)));
	}
}
