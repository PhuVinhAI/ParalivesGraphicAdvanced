using Setting;

public class ScoreBasedIdleAutonomyRuleSetter : SetterAdHoc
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

	public ScoreBasedIdleAutonomyRuleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetScore(int score)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Score", typeof(int), -1, 0uL));
		Setter.SetFieldValue(score);
	}

	public ScoreModifierSetter ScoreModifiers_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreModifiers", typeof(ScoreModifier[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreModifiers", typeof(ScoreModifier), index, guid));
		return new ScoreModifierSetter
		{
			Setter = Setter
		};
	}

	public void ScoreModifiers_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreModifiers", typeof(ScoreModifier[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ScoreModifiers_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreModifiers", typeof(ScoreModifier[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetAlwaysChooseThisRuleIfRequirementsAreMet(bool alwaysChooseThisRuleIfRequirementsAreMet)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlwaysChooseThisRuleIfRequirementsAreMet", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(alwaysChooseThisRuleIfRequirementsAreMet);
	}

	public void SetAlwaysChooseThisRuleIfCharacterHasTags(bool alwaysChooseThisRuleIfCharacterHasTags)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AlwaysChooseThisRuleIfCharacterHasTags", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(alwaysChooseThisRuleIfCharacterHasTags);
	}

	public UlongAndGuidSetter AutonomyTagsForPriority_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTagsForPriority", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTagsForPriority", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void AutonomyTagsForPriority_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTagsForPriority", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void AutonomyTagsForPriority_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTagsForPriority", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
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
