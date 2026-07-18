using System;
using System.Collections.Generic;

[Serializable]
public class SocialClusterPositionScores
{
	public SocialClusterCandidatePosition CandidatePosition;

	public ScoreListAndTotal PositionScores;

	public List<(ulong CharacterGUID, ScoreListAndTotal CharacterScores)> CharacterScores;

	public bool Available = true;

	public SocialClusterPositionScores(SocialClusterCandidatePosition candidatePosition)
	{
		CandidatePosition = candidatePosition;
		CharacterScores = new List<(ulong, ScoreListAndTotal)>();
	}
}
