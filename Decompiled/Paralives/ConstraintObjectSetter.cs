using Setting;

public class ConstraintObjectSetter : SetterAdHoc
{
	public ParaTwoBoneIKConstraintSetter TwoBoneIKConstraint
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TwoBoneIKConstraint", typeof(ParaTwoBoneIKConstraint), -1, 0uL));
			return new ParaTwoBoneIKConstraintSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaExtractTransformConstraintSetter ExtractTransformConstraint
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ExtractTransformConstraint", typeof(ParaExtractTransformConstraint), -1, 0uL));
			return new ParaExtractTransformConstraintSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaMultiPositionConstraintSetter MultiPositionConstraint
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultiPositionConstraint", typeof(ParaMultiPositionConstraint), -1, 0uL));
			return new ParaMultiPositionConstraintSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaChainIKConstraintSetter ChainIKConstraint
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ChainIKConstraint", typeof(ParaChainIKConstraint), -1, 0uL));
			return new ParaChainIKConstraintSetter
			{
				Setter = Setter
			};
		}
	}

	public ParaMultiAimConstraintSetter MultiAimConstraint
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MultiAimConstraint", typeof(ParaMultiAimConstraint), -1, 0uL));
			return new ParaMultiAimConstraintSetter
			{
				Setter = Setter
			};
		}
	}

	public ConstraintObjectSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetDisplayName(string displayName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DisplayName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(displayName);
	}

	public ConstraintObjectSetter Children_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Children", typeof(ConstraintObject[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Children", typeof(ConstraintObject), index, guid));
		return new ConstraintObjectSetter
		{
			Setter = Setter
		};
	}

	public void Children_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Children", typeof(ConstraintObject[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Children_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Children", typeof(ConstraintObject[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetType(ConstraintType type)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Type", typeof(ConstraintType), -1, 0uL));
		Setter.SetFieldValue(type);
	}
}
