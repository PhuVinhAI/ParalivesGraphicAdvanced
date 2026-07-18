using System;
using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class AnimationConstraintGroup
{
	[AlwaysHidden]
	public ulong GUID;

	public string DisplayName;

	public bool IsPAM;

	[Slider(0f, 1f)]
	[Round(2)]
	public float Weight;

	public ConstraintObject[] ConstraintHierarchy;

	[Header("Duplication")]
	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	public ConstraintObject GetConstraintObjectByGUID(ulong guid)
	{
		return GetConstraintObjectInHierarchy(ConstraintHierarchy, guid);
	}

	private ConstraintObject GetConstraintObjectInHierarchy(ConstraintObject[] children, ulong guid)
	{
		foreach (ConstraintObject constraintObject in children)
		{
			if (constraintObject.GUID == guid)
			{
				return constraintObject;
			}
			if (constraintObject.Children != null && constraintObject.Children.Length != 0)
			{
				ConstraintObject constraintObjectInHierarchy = GetConstraintObjectInHierarchy(constraintObject.Children, guid);
				if (constraintObjectInHierarchy != null)
				{
					return constraintObjectInHierarchy;
				}
			}
		}
		return null;
	}
}
