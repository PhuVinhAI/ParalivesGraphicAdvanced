using Setting;

public class ForcedAutonomyRuleSetter : SetterAdHoc
{
	public InteractionToInjectSetter InteractionToInject
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("InteractionToInject", typeof(InteractionToInject), -1, 0uL));
			return new InteractionToInjectSetter
			{
				Setter = Setter
			};
		}
	}

	public ForcedAutonomyRuleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetIsDisablableInSettings(bool isDisablableInSettings)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsDisablableInSettings", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isDisablableInSettings);
	}

	public void SetCooldownTime(float cooldownTime)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CooldownTime", typeof(float), -1, 0uL));
		Setter.SetFieldValue(cooldownTime);
	}

	public void SetOnlyInjectInteractionIfIdleAutonomyIsOn(bool onlyInjectInteractionIfIdleAutonomyIsOn)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OnlyInjectInteractionIfIdleAutonomyIsOn", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(onlyInjectInteractionIfIdleAutonomyIsOn);
	}

	public void SetHasToExecuteEveryFrame(HasToExecuteEveryFrame hasToExecuteEveryFrame)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("HasToExecuteEveryFrame", typeof(HasToExecuteEveryFrame), -1, 0uL));
		Setter.SetFieldValue(hasToExecuteEveryFrame);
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

	public ContextRequirementSetter ContextRequirements_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement), index, guid));
		return new ContextRequirementSetter
		{
			Setter = Setter
		};
	}

	public void ContextRequirements_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ContextRequirements_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ContextRequirements", typeof(ContextRequirement[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetNotification(ulong notification)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Notification", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(notification);
	}

	public void SetNotificationForNPCAppears(ShowNotificationForAutonomy notificationForNPCAppears)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationForNPCAppears", typeof(ShowNotificationForAutonomy), -1, 0uL));
		Setter.SetFieldValue(notificationForNPCAppears);
	}

	public void SetNotificationForHouseholdCharacterAppears(ShowNotificationForAutonomy notificationForHouseholdCharacterAppears)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("NotificationForHouseholdCharacterAppears", typeof(ShowNotificationForAutonomy), -1, 0uL));
		Setter.SetFieldValue(notificationForHouseholdCharacterAppears);
	}
}
