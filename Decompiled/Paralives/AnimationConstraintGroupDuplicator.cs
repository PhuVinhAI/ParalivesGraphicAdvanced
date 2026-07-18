using Setting;

public class AnimationConstraintGroupDuplicator
{
	public static void Duplicate(AnimationConstraintGroup item)
	{
		int num = Settings.Get<AnimationProceduralConstraints>().AllConstraintGroups.Length;
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_SetArraySize(num + 1);
		ulong newGUID = AssetManager.GetNewGUID();
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).SetGUID(newGUID);
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).SetDisplayName(item.DisplayName + " (COPY)");
		if (item.IsPAM)
		{
			Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).SetIsPAM(item.IsPAM);
		}
		if (item.Weight != 0f)
		{
			Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).SetWeight(item.Weight);
		}
		if (item.ConstraintHierarchy == null)
		{
			return;
		}
		Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_SetArraySize(item.ConstraintHierarchy.Length);
		for (int i = 0; i < item.ConstraintHierarchy.Length; i++)
		{
			ConstraintObject constraintObject = item.ConstraintHierarchy[i];
			ulong gUID = constraintObject.GUID;
			if (constraintObject.GUID != 0L)
			{
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).SetGUID(constraintObject.GUID);
			}
			if (constraintObject.DisplayName != null)
			{
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).SetDisplayName(constraintObject.DisplayName);
			}
			if (constraintObject.Children != null)
			{
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).Children_SetArraySize(constraintObject.Children.Length);
				for (int j = 0; j < constraintObject.Children.Length; j++)
				{
					ConstraintObject constraintObject2 = constraintObject.Children[j];
					ulong gUID2 = constraintObject2.GUID;
					if (constraintObject2.GUID != 0L)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).Children_GetArrayElement(j, gUID2)
							.SetGUID(constraintObject2.GUID);
					}
					if (constraintObject2.DisplayName != null)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).Children_GetArrayElement(j, gUID2)
							.SetDisplayName(constraintObject2.DisplayName);
					}
					if (constraintObject2.Type != ConstraintType.None)
					{
						Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).Children_GetArrayElement(j, gUID2)
							.SetType(constraintObject2.Type);
					}
				}
			}
			if (constraintObject.Type != ConstraintType.None)
			{
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).SetType(constraintObject.Type);
			}
			if (constraintObject.TwoBoneIKConstraint != null)
			{
				if (constraintObject.TwoBoneIKConstraint.RootBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetRootBoneName(constraintObject.TwoBoneIKConstraint.RootBoneName);
				}
				if (constraintObject.TwoBoneIKConstraint.MidBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetMidBoneName(constraintObject.TwoBoneIKConstraint.MidBoneName);
				}
				if (constraintObject.TwoBoneIKConstraint.TipBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetTipBoneName(constraintObject.TwoBoneIKConstraint.TipBoneName);
				}
				if (constraintObject.TwoBoneIKConstraint.MaintainTargetPositionOffset)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetMaintainTargetPositionOffset(constraintObject.TwoBoneIKConstraint.MaintainTargetPositionOffset);
				}
				if (constraintObject.TwoBoneIKConstraint.MaintainTargetRotationOffset)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetMaintainTargetRotationOffset(constraintObject.TwoBoneIKConstraint.MaintainTargetRotationOffset);
				}
				if (constraintObject.TwoBoneIKConstraint.TargetPositionWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetTargetPositionWeight(constraintObject.TwoBoneIKConstraint.TargetPositionWeight);
				}
				if (constraintObject.TwoBoneIKConstraint.TargetRotationWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetTargetRotationWeight(constraintObject.TwoBoneIKConstraint.TargetRotationWeight);
				}
				if (constraintObject.TwoBoneIKConstraint.HintWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetHintWeight(constraintObject.TwoBoneIKConstraint.HintWeight);
				}
				if (constraintObject.TwoBoneIKConstraint.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetGUID(constraintObject.TwoBoneIKConstraint.GUID);
				}
				if (constraintObject.TwoBoneIKConstraint.DisplayName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetDisplayName(constraintObject.TwoBoneIKConstraint.DisplayName);
				}
				if (constraintObject.TwoBoneIKConstraint.Weight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).TwoBoneIKConstraint.SetWeight(constraintObject.TwoBoneIKConstraint.Weight);
				}
			}
			if (constraintObject.ExtractTransformConstraint != null)
			{
				if (constraintObject.ExtractTransformConstraint.BoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ExtractTransformConstraint.SetBoneName(constraintObject.ExtractTransformConstraint.BoneName);
				}
				if (constraintObject.ExtractTransformConstraint.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ExtractTransformConstraint.SetGUID(constraintObject.ExtractTransformConstraint.GUID);
				}
				if (constraintObject.ExtractTransformConstraint.DisplayName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ExtractTransformConstraint.SetDisplayName(constraintObject.ExtractTransformConstraint.DisplayName);
				}
				if (constraintObject.ExtractTransformConstraint.Weight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ExtractTransformConstraint.SetWeight(constraintObject.ExtractTransformConstraint.Weight);
				}
			}
			if (constraintObject.MultiPositionConstraint != null)
			{
				if (constraintObject.MultiPositionConstraint.ConstrainedBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetConstrainedBoneName(constraintObject.MultiPositionConstraint.ConstrainedBoneName);
				}
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetConstrainedAxes(constraintObject.MultiPositionConstraint.ConstrainedAxes);
				if (constraintObject.MultiPositionConstraint.MaintainPositionOffset)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetMaintainPositionOffset(constraintObject.MultiPositionConstraint.MaintainPositionOffset);
				}
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetOffset(constraintObject.MultiPositionConstraint.Offset);
				if (constraintObject.MultiPositionConstraint.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetGUID(constraintObject.MultiPositionConstraint.GUID);
				}
				if (constraintObject.MultiPositionConstraint.DisplayName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetDisplayName(constraintObject.MultiPositionConstraint.DisplayName);
				}
				if (constraintObject.MultiPositionConstraint.Weight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiPositionConstraint.SetWeight(constraintObject.MultiPositionConstraint.Weight);
				}
			}
			if (constraintObject.ChainIKConstraint != null)
			{
				if (constraintObject.ChainIKConstraint.TipBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetTipBoneName(constraintObject.ChainIKConstraint.TipBoneName);
				}
				if (constraintObject.ChainIKConstraint.RootBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetRootBoneName(constraintObject.ChainIKConstraint.RootBoneName);
				}
				if (constraintObject.ChainIKConstraint.MaintainTargetPositionOffset)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetMaintainTargetPositionOffset(constraintObject.ChainIKConstraint.MaintainTargetPositionOffset);
				}
				if (constraintObject.ChainIKConstraint.MaintainTargetRotationOffset)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetMaintainTargetRotationOffset(constraintObject.ChainIKConstraint.MaintainTargetRotationOffset);
				}
				if (constraintObject.ChainIKConstraint.ChainPositionWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetChainPositionWeight(constraintObject.ChainIKConstraint.ChainPositionWeight);
				}
				if (constraintObject.ChainIKConstraint.TipRotationWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetTipRotationWeight(constraintObject.ChainIKConstraint.TipRotationWeight);
				}
				if (constraintObject.ChainIKConstraint.MaxIterations != 0)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetMaxIterations(constraintObject.ChainIKConstraint.MaxIterations);
				}
				if (constraintObject.ChainIKConstraint.Tolerance != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetTolerance(constraintObject.ChainIKConstraint.Tolerance);
				}
				if (constraintObject.ChainIKConstraint.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetGUID(constraintObject.ChainIKConstraint.GUID);
				}
				if (constraintObject.ChainIKConstraint.DisplayName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetDisplayName(constraintObject.ChainIKConstraint.DisplayName);
				}
				if (constraintObject.ChainIKConstraint.Weight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).ChainIKConstraint.SetWeight(constraintObject.ChainIKConstraint.Weight);
				}
			}
			if (constraintObject.MultiAimConstraint != null)
			{
				if (constraintObject.MultiAimConstraint.ConstrainedBoneName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetConstrainedBoneName(constraintObject.MultiAimConstraint.ConstrainedBoneName);
				}
				if (constraintObject.MultiAimConstraint.AimAxis != ParaAxis.X)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetAimAxis(constraintObject.MultiAimConstraint.AimAxis);
				}
				if (constraintObject.MultiAimConstraint.UpAxis != ParaAxis.X)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetUpAxis(constraintObject.MultiAimConstraint.UpAxis);
				}
				if (constraintObject.MultiAimConstraint.WorldUpType != ParaWorldUpType.None)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetWorldUpType(constraintObject.MultiAimConstraint.WorldUpType);
				}
				if (constraintObject.MultiAimConstraint.WorldUpAxis != ParaAxis.X)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetWorldUpAxis(constraintObject.MultiAimConstraint.WorldUpAxis);
				}
				if (constraintObject.MultiAimConstraint.WorldUpObject != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetWorldUpObject(constraintObject.MultiAimConstraint.WorldUpObject);
				}
				if (constraintObject.MultiAimConstraint.SourceObjectWeight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetSourceObjectWeight(constraintObject.MultiAimConstraint.SourceObjectWeight);
				}
				if (constraintObject.MultiAimConstraint.MaintainRotationOffset)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetMaintainRotationOffset(constraintObject.MultiAimConstraint.MaintainRotationOffset);
				}
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetOffset(constraintObject.MultiAimConstraint.Offset);
				Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetConstrainedAxes(constraintObject.MultiAimConstraint.ConstrainedAxes);
				if (constraintObject.MultiAimConstraint.MinLimit != 0)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetMinLimit(constraintObject.MultiAimConstraint.MinLimit);
				}
				if (constraintObject.MultiAimConstraint.MaxLimit != 0)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetMaxLimit(constraintObject.MultiAimConstraint.MaxLimit);
				}
				if (constraintObject.MultiAimConstraint.GUID != 0L)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetGUID(constraintObject.MultiAimConstraint.GUID);
				}
				if (constraintObject.MultiAimConstraint.DisplayName != null)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetDisplayName(constraintObject.MultiAimConstraint.DisplayName);
				}
				if (constraintObject.MultiAimConstraint.Weight != 0f)
				{
					Settings.AnimationProceduralConstraintsSetterAPI.AllConstraintGroups_GetArrayElement(num, newGUID).ConstraintHierarchy_GetArrayElement(i, gUID).MultiAimConstraint.SetWeight(constraintObject.MultiAimConstraint.Weight);
				}
			}
		}
	}
}
