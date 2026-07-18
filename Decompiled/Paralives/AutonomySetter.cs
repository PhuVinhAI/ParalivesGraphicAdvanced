using System.Collections.Generic;
using Setting;

public class AutonomySetter : SetterBase
{
	public AutonomySetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Autonomy>();
		Type = typeof(Autonomy);
	}

	public void SetEnableAutonomy(bool enableAutonomy)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableAutonomy", typeof(bool), -1, 0uL));
		SetFieldValue(enableAutonomy);
	}

	public void SetEnableForcedAutonomy(bool enableForcedAutonomy)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableForcedAutonomy", typeof(bool), -1, 0uL));
		SetFieldValue(enableForcedAutonomy);
	}

	public void SetEnableIdleAutonomy(bool enableIdleAutonomy)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableIdleAutonomy", typeof(bool), -1, 0uL));
		SetFieldValue(enableIdleAutonomy);
	}

	public void SetEnableTownAutonomy(bool enableTownAutonomy)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableTownAutonomy", typeof(bool), -1, 0uL));
		SetFieldValue(enableTownAutonomy);
	}

	public ForcedAutonomyRuleSetter AutonomyRules_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyRules", typeof(ForcedAutonomyRule[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyRules", typeof(ForcedAutonomyRule), index, guid));
		return new ForcedAutonomyRuleSetter
		{
			Setter = this
		};
	}

	public void AutonomyRules_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyRules", typeof(ForcedAutonomyRule[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AutonomyRules_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyRules", typeof(ForcedAutonomyRule[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public ScoreBasedIdleAutonomyRuleSetter ScoreBasedIdleAutonomyRules_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreBasedIdleAutonomyRules", typeof(ScoreBasedIdleAutonomyRule[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreBasedIdleAutonomyRules", typeof(ScoreBasedIdleAutonomyRule), index, guid));
		return new ScoreBasedIdleAutonomyRuleSetter
		{
			Setter = this
		};
	}

	public void ScoreBasedIdleAutonomyRules_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreBasedIdleAutonomyRules", typeof(ScoreBasedIdleAutonomyRule[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ScoreBasedIdleAutonomyRules_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ScoreBasedIdleAutonomyRules", typeof(ScoreBasedIdleAutonomyRule[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetIdleCooldownTime(float idleCooldownTime)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("IdleCooldownTime", typeof(float), -1, 0uL));
		SetFieldValue(idleCooldownTime);
	}

	public void SetNumberOfBestAutonomyRulesToRandomizeFrom(int numberOfBestAutonomyRulesToRandomizeFrom)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NumberOfBestAutonomyRulesToRandomizeFrom", typeof(int), -1, 0uL));
		SetFieldValue(numberOfBestAutonomyRulesToRandomizeFrom);
	}

	public AutonomyTagSetter AutonomyTags_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(AutonomyTag[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(AutonomyTag), index, guid));
		return new AutonomyTagSetter
		{
			Setter = this
		};
	}

	public void AutonomyTags_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(AutonomyTag[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void AutonomyTags_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutonomyTags", typeof(AutonomyTag[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetWorkAutonomyTags(ulong workAutonomyTags)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("WorkAutonomyTags", typeof(ulong), -1, 0uL));
		SetFieldValue(workAutonomyTags);
	}

	public TownAutonomyRuleSetter TownAutonomyRules_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyRules", typeof(TownAutonomyRule[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyRules", typeof(TownAutonomyRule), index, guid));
		return new TownAutonomyRuleSetter
		{
			Setter = this
		};
	}

	public void TownAutonomyRules_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyRules", typeof(TownAutonomyRule[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void TownAutonomyRules_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyRules", typeof(TownAutonomyRule[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public void SetTownAutonomyWaitTime(float townAutonomyWaitTime)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyWaitTime", typeof(float), -1, 0uL));
		SetFieldValue(townAutonomyWaitTime);
	}

	public void SetTownAutonomyBaseRequirement(ulong townAutonomyBaseRequirement)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyBaseRequirement", typeof(ulong), -1, 0uL));
		SetFieldValue(townAutonomyBaseRequirement);
	}

	public void SetTownAutonomyTakeWalkRule(ulong townAutonomyTakeWalkRule)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyTakeWalkRule", typeof(ulong), -1, 0uL));
		SetFieldValue(townAutonomyTakeWalkRule);
	}

	public void SetTownAutonomyGoToFakeHomeRule(ulong townAutonomyGoToFakeHomeRule)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyGoToFakeHomeRule", typeof(ulong), -1, 0uL));
		SetFieldValue(townAutonomyGoToFakeHomeRule);
	}

	public void SetNPCsOnAWalkCapacity(float nPCsOnAWalkCapacity)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("NPCsOnAWalkCapacity", typeof(float), -1, 0uL));
		SetFieldValue(nPCsOnAWalkCapacity);
	}

	public void SetTownAutonomyPickFromTopChoices(int townAutonomyPickFromTopChoices)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyPickFromTopChoices", typeof(int), -1, 0uL));
		SetFieldValue(townAutonomyPickFromTopChoices);
	}

	public void SetTownAutonomyWalkSpeed(float townAutonomyWalkSpeed)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyWalkSpeed", typeof(float), -1, 0uL));
		SetFieldValue(townAutonomyWalkSpeed);
	}

	public void SetTownAutonomyWalkInteraction(ulong townAutonomyWalkInteraction)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyWalkInteraction", typeof(ulong), -1, 0uL));
		SetFieldValue(townAutonomyWalkInteraction);
	}

	public void SetTownAutonomyWalkSpeedFastMultiplier(float townAutonomyWalkSpeedFastMultiplier)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyWalkSpeedFastMultiplier", typeof(float), -1, 0uL));
		SetFieldValue(townAutonomyWalkSpeedFastMultiplier);
	}

	public void SetTownAutonomyWalkSpeedSlowMultiplier(float townAutonomyWalkSpeedSlowMultiplier)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("TownAutonomyWalkSpeedSlowMultiplier", typeof(float), -1, 0uL));
		SetFieldValue(townAutonomyWalkSpeedSlowMultiplier);
	}

	public ActionChainingAutonomySetter ActionChainingAutonomies_GetArrayElement(int index, ulong guid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ActionChainingAutonomies", typeof(ActionChainingAutonomy[]), -1, 0uL));
		ObjectHierarchy.Add(new ObjectHierarchyItem("ActionChainingAutonomies", typeof(ActionChainingAutonomy), index, guid));
		return new ActionChainingAutonomySetter
		{
			Setter = this
		};
	}

	public void ActionChainingAutonomies_SetArraySize(int size)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ActionChainingAutonomies", typeof(ActionChainingAutonomy[]), -1, 0uL));
		SetFieldArraySize(size);
	}

	public void ActionChainingAutonomies_RemoveAtIndex(int index)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ActionChainingAutonomies", typeof(ActionChainingAutonomy[]), -1, 0uL));
		RemoveFieldArrayAtIndex(index);
	}

	public AutonomySetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
