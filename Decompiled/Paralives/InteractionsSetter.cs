using System.Collections.Generic;
using Setting;

public class InteractionsSetter : SetterBase
{
	public InteractionUsabilityRuleSetter NeedsCriticalUsabilityRule
	{
		get
		{
			ObjectHierarchy.Add(new ObjectHierarchyItem("NeedsCriticalUsabilityRule", typeof(InteractionUsabilityRule), -1, 0uL));
			return new InteractionUsabilityRuleSetter
			{
				Setter = this
			};
		}
	}

	public InteractionsSetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Interactions>();
		Type = typeof(Interactions);
	}

	public InteractionUnitSetter AllInteractions_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllInteractions", typeof(InteractionUnit[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllInteractions", typeof(InteractionUnit), index, guid));
		return new InteractionUnitSetter
		{
			Setter = this
		};
	}

	public void AllInteractions_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllInteractions", typeof(InteractionUnit[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AllInteractions_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AllInteractions", typeof(InteractionUnit[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public InteractionGroupSetter InteractionGroups_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroups", typeof(InteractionGroup[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroups", typeof(InteractionGroup), index, guid));
		return new InteractionGroupSetter
		{
			Setter = this
		};
	}

	public void InteractionGroups_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroups", typeof(InteractionGroup[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void InteractionGroups_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionGroups", typeof(InteractionGroup[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetFloorInteractions(ulong floorInteractions)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("FloorInteractions", typeof(ulong), -1, 0uL));
		SetFieldValue(floorInteractions);
	}

	public void SetSelfCharacterInteractions(ulong selfCharacterInteractions)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SelfCharacterInteractions", typeof(ulong), -1, 0uL));
		SetFieldValue(selfCharacterInteractions);
	}

	public void SetOtherCharacterInteractions(ulong otherCharacterInteractions)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("OtherCharacterInteractions", typeof(ulong), -1, 0uL));
		SetFieldValue(otherCharacterInteractions);
	}

	public void SetGroupOf2InsideCharacterInteractions(ulong groupOf2InsideCharacterInteractions)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GroupOf2InsideCharacterInteractions", typeof(ulong), -1, 0uL));
		SetFieldValue(groupOf2InsideCharacterInteractions);
	}

	public void SetGroupInsideCharacterInteractions(ulong groupInsideCharacterInteractions)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GroupInsideCharacterInteractions", typeof(ulong), -1, 0uL));
		SetFieldValue(groupInsideCharacterInteractions);
	}

	public void SetGroupOutsideCharacterInteractions(ulong groupOutsideCharacterInteractions)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GroupOutsideCharacterInteractions", typeof(ulong), -1, 0uL));
		SetFieldValue(groupOutsideCharacterInteractions);
	}

	public void SetDefaultHangoutInteraction(ulong defaultHangoutInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultHangoutInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultHangoutInteraction);
	}

	public void SetSitHereInteraction(ulong sitHereInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("SitHereInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(sitHereInteraction);
	}

	public void SetGoHomeInteraction(ulong goHomeInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GoHomeInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(goHomeInteraction);
	}

	public void SetDefaultInteractionQueueIcon(ulong defaultInteractionQueueIcon)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("DefaultInteractionQueueIcon", typeof(ulong), -1, 0uL));
		SetFieldValue(defaultInteractionQueueIcon);
	}

	public void SetEnableGlobalInteractionUsabilityRules(bool enableGlobalInteractionUsabilityRules)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableGlobalInteractionUsabilityRules", typeof(bool), -1, 0uL));
		SetFieldValue(enableGlobalInteractionUsabilityRules);
	}

	public void SetEnableNeedsCriticalUsabilityRule(bool enableNeedsCriticalUsabilityRule)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableNeedsCriticalUsabilityRule", typeof(bool), -1, 0uL));
		SetFieldValue(enableNeedsCriticalUsabilityRule);
	}

	public UlongAndGuidSetter GlobalInteractions_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalInteractions", typeof(UlongAndGuid[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalInteractions", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = this
		};
	}

	public void GlobalInteractions_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalInteractions", typeof(UlongAndGuid[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void GlobalInteractions_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("GlobalInteractions", typeof(UlongAndGuid[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetEnableFeatureCheckRequirementsOnStartInteraction(bool enableFeatureCheckRequirementsOnStartInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableFeatureCheckRequirementsOnStartInteraction", typeof(bool), -1, 0uL));
		SetFieldValue(enableFeatureCheckRequirementsOnStartInteraction);
	}

	public void SetEnableFeatureCheckRequirementsOnRunningInteraction(bool enableFeatureCheckRequirementsOnRunningInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableFeatureCheckRequirementsOnRunningInteraction", typeof(bool), -1, 0uL));
		SetFieldValue(enableFeatureCheckRequirementsOnRunningInteraction);
	}

	public InteractionsSetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
