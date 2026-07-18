using System;
using UnityEngine;

public class CharacterBodyLocatorSetter : SetterAdHoc
{
	public ActionSetter SpawnItemAtLocator
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpawnItemAtLocator", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public ActionSetter ActionDuplicate
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ActionDuplicate", typeof(Action), -1, 0uL));
			return new ActionSetter
			{
				Setter = Setter
			};
		}
	}

	public CharacterBodyLocatorSetter Reset()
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

	public void SetCharacterModel(ulong characterModel)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterModel", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterModel);
	}

	public void SetBoneName(string boneName)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BoneName", typeof(string), -1, 0uL));
		Setter.SetFieldValue(boneName);
	}

	public void SetPositionOffset(Vector3 positionOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("PositionOffset", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(positionOffset);
	}

	public void SetRotationOffset(Vector3 rotationOffset)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RotationOffset", typeof(Vector3), -1, 0uL));
		Setter.SetFieldValue(rotationOffset);
	}

	public void SetIsSelfLocator(bool isSelfLocator)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsSelfLocator", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isSelfLocator);
	}

	public void SetUsesDeformations(bool usesDeformations)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UsesDeformations", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(usesDeformations);
	}

	public void SetUVCoordinates(Vector2 uVCoordinates)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("UVCoordinates", typeof(Vector2), -1, 0uL));
		Setter.SetFieldValue(uVCoordinates);
	}

	public void SetAppliesDeformation(bool appliesDeformation)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AppliesDeformation", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(appliesDeformation);
	}

	public void SetViewThisLocator(bool viewThisLocator)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ViewThisLocator", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(viewThisLocator);
	}

	public void SetOverrideWidgetColor(bool overrideWidgetColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OverrideWidgetColor", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(overrideWidgetColor);
	}

	public void SetWidgetColor(Color widgetColor)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("WidgetColor", typeof(Color), -1, 0uL));
		Setter.SetFieldValue(widgetColor);
	}
}
