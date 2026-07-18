using System;
using UnityEngine;

namespace GameSettings;

[Serializable]
public class CharacterAnimation
{
	[Header("Eye target")]
	public bool EnableEyesFollowMouseConstraint;

	public float PAMMouseConstraintWeightLerpSpeed;

	public float PAMMouseTagetDistance;

	public float PAMCharacterAngleThreshold;

	public ConstraintData[] PAMFollowMouseConstraints;
}
