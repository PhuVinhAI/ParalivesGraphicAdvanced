namespace Setting;

public class SocialGroups : SettingBase
{
	public SocialGroupRuleUnit[] SocialGroupRules;

	[Tooltip("If true, when adding an interaction, it will add with to all the memeber of the group plus the selected characters.")]
	public bool InsertInteractionToAllMemberOfGroup = true;

	public SocialGroupRuleUnit GetSocialGroupRuleByGUID(ulong guid)
	{
		SocialGroupRuleUnit[] socialGroupRules = SocialGroupRules;
		foreach (SocialGroupRuleUnit socialGroupRuleUnit in socialGroupRules)
		{
			if (socialGroupRuleUnit.GUID == guid)
			{
				return socialGroupRuleUnit;
			}
		}
		return null;
	}
}
