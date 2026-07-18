public class UsefulSkillSetter : SetterAdHoc
{
	public UsefulSkillSetter Reset()
	{
		Setter.Reset();
		return this;
	}

	public void SetGUID(ulong gUID)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("GUID", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(gUID);
	}

	public void SetSkill(ulong skill)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("Skill", typeof(ulong), -1, 0uL));
		Setter.SetFieldValue(skill);
	}

	public void SetMaxSkillLevelCapForApplicationsPoints(int maxSkillLevelCapForApplicationsPoints)
	{
		Setter.ObjectHierarchy.Add(new ObjectHierarchyItem("MaxSkillLevelCapForApplicationsPoints", typeof(int), -1, 0uL));
		Setter.SetFieldValue(maxSkillLevelCapForApplicationsPoints);
	}
}
