using System;
using Setting;
using UnityEngine;

public sealed class AnimationManager
{
	private static readonly Lazy<AnimationManager> _lazy = new Lazy<AnimationManager>(() => new AnimationManager());

	public static AnimationManager Instance => _lazy.Value;

	private AnimationManager()
	{
	}

	public AnimationUnit NavigateLocomotionAnimationLeaf(AnimationUnit animationUnit, ulong characterGUID, float angleChange, int walkState, int stepSize)
	{
		if (animationUnit == null)
		{
			return null;
		}
		if (animationUnit.Type == AnimationUnitType.PlaySingle)
		{
			return animationUnit;
		}
		if (animationUnit.Type == AnimationUnitType.PlayMultipleInSequence)
		{
			return animationUnit;
		}
		if (animationUnit.Type == AnimationUnitType.PlayOneAtRandom)
		{
			return animationUnit;
		}
		if (animationUnit.Type == AnimationUnitType.PlayBasedOnCondition)
		{
			int num = 0;
			if (animationUnit.Condition == AnimationConditionTypes.ContextRequirement && animationUnit.ContextRequirements != null)
			{
				for (int i = 0; i < animationUnit.Container.Length; i++)
				{
					if (i >= animationUnit.ContextRequirements.Length)
					{
						num = i;
						break;
					}
					if (ContextEvaluationManager.Instance.Evaluate(animationUnit.ContextRequirements[i], new ContextData
					{
						CharacterGUID = characterGUID,
						OtherCharacterGUID = characterGUID
					}))
					{
						num = i;
						break;
					}
				}
			}
			else
			{
				float num2 = 0f;
				if (animationUnit.Condition == AnimationConditionTypes.LocomotionAngle)
				{
					num2 = angleChange;
				}
				else if (animationUnit.Condition == AnimationConditionTypes.LocomotionType)
				{
					num2 = walkState;
				}
				else
				{
					if (animationUnit.Condition != AnimationConditionTypes.LocomotionStepSize)
					{
						Debug.LogError("AnimationConditionTypes not handled");
						return animationUnit;
					}
					num2 = stepSize;
				}
				if (animationUnit.ConditionValues.Length == 0)
				{
					num = (int)num2;
				}
				else
				{
					for (int j = 0; j < animationUnit.ConditionValues.Length; j++)
					{
						if (j == animationUnit.ConditionValues.Length - 1)
						{
							if (num2 >= (float)animationUnit.ConditionValues[j])
							{
								num = j;
							}
						}
						else if (num2 >= (float)animationUnit.ConditionValues[j] && num2 < (float)animationUnit.ConditionValues[j + 1])
						{
							num = j;
							break;
						}
					}
				}
			}
			AnimationUnit animationUnit2;
			if (num < animationUnit.Container.Length)
			{
				animationUnit2 = animationUnit.Container[num];
			}
			else
			{
				Debug.LogError("Index out of range");
				animationUnit2 = animationUnit;
			}
			return NavigateLocomotionAnimationLeaf(animationUnit2, characterGUID, angleChange, walkState, stepSize);
		}
		Debug.LogError("AnimationUnitType not handled");
		return animationUnit;
	}
}
