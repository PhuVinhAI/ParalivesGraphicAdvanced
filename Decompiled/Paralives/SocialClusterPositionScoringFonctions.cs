using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public static class SocialClusterPositionScoringFonctions
{
	public static void ScorePositions(List<SocialClusterPositionScores> candidateScored, SocialClusterManager.SocialClusterCreationParameter parameters)
	{
		foreach (SocialClusterPositionScores item in candidateScored)
		{
			ScoreListAndTotal positionScores = ScoreCanditatePosition(parameters, item.CandidatePosition);
			item.PositionScores = positionScores;
		}
	}

	public static ScoreListAndTotal ScoreCanditatePosition(SocialClusterManager.SocialClusterCreationParameter parameters, SocialClusterCandidatePosition candidate)
	{
		ScoreListAndTotal result = new ScoreListAndTotal(7);
		result.Scores[0] = DistanceAndAngleFromSocialTargetLookingAngle(candidate, parameters.Environment, parameters.SocialClusterUnit.SocialTargetArcConstraints);
		result.Scores[6] = ((parameters.SocialClusterUnit.RandomPositionScoreVariation == 0f) ? 0f : Random.Range(0f, parameters.SocialClusterUnit.RandomPositionScoreVariation));
		result.Scores[4] = ScoreIsInRoomPolygon(candidate, parameters.Environment, parameters.InsideOfRoomPolygonScoreBonus);
		result.Scores[5] = DistanceOfRoomBlob(candidate, parameters.Environment, parameters.RoomBlobScore);
		if (!parameters.SocialClusterUnit.IfPositionIsOutsideAllArcConstraintsMakeItInvalid || result.Scores[0] > 0f)
		{
			result.Scores[1] = PostureScore(candidate, parameters.PostureScorings);
			result.Scores[2] = CanLookAtSocialTarget(candidate, parameters.Environment, parameters.CanLookAtSocialTargetScore);
			if (parameters.SocialClusterUnit.IfPositionCantLookAtTargetMakeItInvalid && result.Scores[2] == 0f)
			{
				result.Scores[1] = 0f;
				result.Scores[2] = 0f;
				result.Scores[0] = 0f;
			}
			result.TotalScore = result.Scores.Sum();
		}
		return result;
	}

	private static float DistanceOfRoomBlob(SocialClusterCandidatePosition candidate, SocialClusterCreationEnvironment environment, float roomBlobScore)
	{
		if (candidate.SocialRoomBlob == null)
		{
			return 0f;
		}
		if (!candidate.SocialRoomBlob.DistanceToSocialTarget.IsSome(out var value))
		{
			return 0f;
		}
		return roomBlobScore * (1f - value / environment.RoomBlobMaxDistance);
	}

	public static float ScoreIsInRoomPolygon(SocialClusterCandidatePosition candidate, SocialClusterCreationEnvironment environment, float insideOfRoomPolygonScoreBonus)
	{
		if (environment.RoomPolygon == null)
		{
			return 0f;
		}
		if (candidate.IsInSocialRoomPolygon)
		{
			return insideOfRoomPolygonScoreBonus;
		}
		return 0f - insideOfRoomPolygonScoreBonus;
	}

	public static float PostureScore(SocialClusterCandidatePosition candidate, PostureScorings postureScorings)
	{
		if (candidate.Type != SocialClusterCandidatePosition.Types.Posture)
		{
			return 0f;
		}
		for (int i = 0; i < postureScorings.Scorings.Length; i++)
		{
			if (postureScorings.Scorings[i].Posture == candidate.PostureGUID)
			{
				return postureScorings.Scorings[i].Score;
			}
		}
		return 0f;
	}

	public static float DistanceAndAngleFromSocialTargetLookingAngle(SocialClusterCandidatePosition candidate, SocialClusterCreationEnvironment environment, ArcConstraint[] arcConstraints)
	{
		if (arcConstraints == null)
		{
			return 0f;
		}
		float num = 0f;
		foreach (ArcConstraint arcConstraint in arcConstraints)
		{
			num += DistanceAndAngleFromSocialTargetLookingAngle(candidate, environment, arcConstraint);
		}
		return num;
	}

	public static float DistanceAndAngleFromSocialTargetLookingAngle(SocialClusterCandidatePosition candidate, SocialClusterCreationEnvironment environment, ArcConstraint arcConstraint)
	{
		float lookerLookingAngleFromForward = environment.SocialTargetLookingAngleDegree + arcConstraint.AngleOffset;
		float angleDifference = GetAngleDifference(environment.SocialTargetPosition, lookerLookingAngleFromForward, candidate.Position);
		float num = (float)environment.GroupSize * arcConstraint.ArcIncreasePerGroupMember + arcConstraint.ArcAngle;
		if (Mathf.Abs(angleDifference) > num / 2f)
		{
			return 0f;
		}
		float value = Vector3.Distance(candidate.Position, environment.SocialTargetPosition);
		float num2 = arcConstraint.DistanceScore.Score(value, environment.GroupSize);
		float num3 = arcConstraint.AngleScore.Score(angleDifference, environment.GroupSize);
		return num2 + num3;
	}

	public static float CanLookAtSocialTarget(SocialClusterCandidatePosition candidate, SocialClusterCreationEnvironment environment, float canLookAtSocialTargetScore)
	{
		if (IsInAngle(candidate.Position, candidate.LookingAngleDegree, environment.SocialTargetPosition, candidate.LookingAngleFreedomDegree))
		{
			return canLookAtSocialTargetScore;
		}
		return 0f;
	}

	public static bool IsInAngle(Vector3 lookerPosition, float lookerLookingAngleFromRight, Vector3 targetPosition, float arcAngle)
	{
		if (arcAngle >= 360f)
		{
			return true;
		}
		return Mathf.Abs(GetAngleDifference(lookerPosition, lookerLookingAngleFromRight, targetPosition)) < arcAngle / 2f;
	}

	public static float GetAngleDifference(Vector3 lookerPosition, float lookerLookingAngleFromForward, Vector3 targetPosition)
	{
		float num = Vector3.SignedAngle(targetPosition - lookerPosition, Vector3.forward, Vector3.down) - lookerLookingAngleFromForward;
		if (num < 0f)
		{
			num *= -1f;
		}
		num %= 360f;
		if (num > 180f)
		{
			num = 360f - num;
		}
		return num;
	}
}
