namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class UsefulSkill
{
	[AlwaysHidden]
	public ulong GUID;

	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	public ulong Skill;

	[Tooltip("Limit of skill level to take into account for application points (cap). If 0, no cap.")]
	public int MaxSkillLevelCapForApplicationsPoints;
}
