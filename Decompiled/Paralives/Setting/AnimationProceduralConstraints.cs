using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class AnimationProceduralConstraints : SettingBase
{
	[GenerateDuplicationAPI("")]
	public AnimationConstraintGroup[] AllConstraintGroups;

	[GenerateDuplicationAPI("")]
	public AnimationConstraintGroupsWithWeights[] AllConstraintGroupsWithWeights;

	public override void Start()
	{
		SetupDuplicate();
	}

	public override void UpdateWhenDirty()
	{
		SetupDuplicate();
	}

	private void SetupDuplicate()
	{
		if (AllConstraintGroups == null)
		{
			return;
		}
		AnimationConstraintGroup[] allConstraintGroups = AllConstraintGroups;
		foreach (AnimationConstraintGroup constraintGroup in allConstraintGroups)
		{
			constraintGroup.ActionDuplicate = delegate
			{
				AnimationConstraintGroupDuplicator.Duplicate(constraintGroup);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
			};
		}
	}

	public AnimationConstraintGroup GetConstraintGroupByGUID(ulong guid)
	{
		AnimationConstraintGroup[] allConstraintGroups = AllConstraintGroups;
		foreach (AnimationConstraintGroup animationConstraintGroup in allConstraintGroups)
		{
			if (animationConstraintGroup.GUID == guid)
			{
				return animationConstraintGroup;
			}
		}
		return null;
	}

	public AnimationConstraintGroupsWithWeights GetConstraintGroupWithWeightsByGUID(ulong guid)
	{
		AnimationConstraintGroupsWithWeights[] allConstraintGroupsWithWeights = AllConstraintGroupsWithWeights;
		foreach (AnimationConstraintGroupsWithWeights animationConstraintGroupsWithWeights in allConstraintGroupsWithWeights)
		{
			if (animationConstraintGroupsWithWeights.GUID == guid)
			{
				return animationConstraintGroupsWithWeights;
			}
		}
		return null;
	}
}
