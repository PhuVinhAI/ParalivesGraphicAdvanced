using Setting;

public class TownAutonomyRuleSetter : SetterAdHoc
{
	public ContextRequirementSetter RequirementForDuration
	{
		get
		{
			Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequirementForDuration", typeof(ContextRequirement), -1, 0uL));
			return new ContextRequirementSetter
			{
				Setter = Setter
			};
		}
	}

	public TownAutonomyRuleSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetEnabled(bool enabled)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Enabled", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(enabled);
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

	public void SetIsReference(bool isReference)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsReference", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isReference);
	}

	public UlongAndGuidSetter TargetLotTypes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetLotTypes", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetLotTypes", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void TargetLotTypes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetLotTypes", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void TargetLotTypes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetLotTypes", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetCharacterRequirement(ulong characterRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("CharacterRequirement", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(characterRequirement);
	}

	public void SetBaseScore(int baseScore)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("BaseScore", typeof(int), -1, 0uL));
		Setter.SetFieldValue(baseScore);
	}

	public TownAutonomyScoredRuleSetter ScoredRules_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoredRules", typeof(TownAutonomyScoredRule[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoredRules", typeof(TownAutonomyScoredRule), index, guid));
		return new TownAutonomyScoredRuleSetter
		{
			Setter = Setter
		};
	}

	public void ScoredRules_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoredRules", typeof(TownAutonomyScoredRule[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ScoredRules_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoredRules", typeof(TownAutonomyScoredRule[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public UlongAndGuidSetter ScoreRuleReferences_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreRuleReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreRuleReferences", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void ScoreRuleReferences_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreRuleReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void ScoreRuleReferences_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreRuleReferences", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetRequiredCalendarEvent(ulong requiredCalendarEvent)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("RequiredCalendarEvent", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(requiredCalendarEvent);
	}

	public UlongAndGuidSetter IdleAutonomyTags_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IdleAutonomyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IdleAutonomyTags", typeof(UlongAndGuid), index, guid));
		return new UlongAndGuidSetter
		{
			Setter = Setter
		};
	}

	public void IdleAutonomyTags_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IdleAutonomyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void IdleAutonomyTags_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IdleAutonomyTags", typeof(UlongAndGuid[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetMakesNPCGoFast(bool makesNPCGoFast)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MakesNPCGoFast", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(makesNPCGoFast);
	}

	public void SetSlowAtLastWaypoint(bool slowAtLastWaypoint)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SlowAtLastWaypoint", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(slowAtLastWaypoint);
	}

	public void SetStayDurationMin(float stayDurationMin)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StayDurationMin", typeof(float), -1, 0uL));
		Setter.SetFieldValue(stayDurationMin);
	}

	public void SetStayDurationMax(float stayDurationMax)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("StayDurationMax", typeof(float), -1, 0uL));
		Setter.SetFieldValue(stayDurationMax);
	}

	public void SetDurationIsBasedOnWorkSchedule(bool durationIsBasedOnWorkSchedule)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DurationIsBasedOnWorkSchedule", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(durationIsBasedOnWorkSchedule);
	}

	public void SetDurationIsWhileLotLoadedAndOpen(bool durationIsWhileLotLoadedAndOpen)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DurationIsWhileLotLoadedAndOpen", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(durationIsWhileLotLoadedAndOpen);
	}

	public void SetDurationIsBasedOnRequirement(bool durationIsBasedOnRequirement)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("DurationIsBasedOnRequirement", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(durationIsBasedOnRequirement);
	}

	public void SetCooldown(float cooldown)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Cooldown", typeof(float), -1, 0uL));
		Setter.SetFieldValue(cooldown);
	}

	public void SetMustRunIfNotAlreadyRunning(bool mustRunIfNotAlreadyRunning)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MustRunIfNotAlreadyRunning", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(mustRunIfNotAlreadyRunning);
	}

	public void SetTargetLotFrontSegment(bool targetLotFrontSegment)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("TargetLotFrontSegment", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(targetLotFrontSegment);
	}

	public TownAutonomyOutcomeSetter Outcomes_GetArrayElement(int index, ulong guid)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(TownAutonomyOutcome[]), -1, 0uL));
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(TownAutonomyOutcome), index, guid));
		return new TownAutonomyOutcomeSetter
		{
			Setter = Setter
		};
	}

	public void Outcomes_SetArraySize(int size)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(TownAutonomyOutcome[]), -1, 0uL));
		Setter.SetFieldArraySize(size);
	}

	public void Outcomes_RemoveAtIndex(int index)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Outcomes", typeof(TownAutonomyOutcome[]), -1, 0uL));
		Setter.RemoveFieldArrayAtIndex(index);
	}

	public void SetOutfitType(ulong outfitType)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("OutfitType", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(outfitType);
	}

	public void SetSpecificOutfit(ulong specificOutfit)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("SpecificOutfit", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(specificOutfit);
	}

	public void SetIsGoingToFakeHome(bool isGoingToFakeHome)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("IsGoingToFakeHome", typeof(bool), -1, 0uL));
		Setter.SetFieldValue(isGoingToFakeHome);
	}
}
