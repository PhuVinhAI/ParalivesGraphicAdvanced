public class UpdateCharacterRelationships : ParaSystemBase
{
	public override void Update()
	{
		if (!HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			RelationshipManager.Instance.RefreshHouseholdRelationships(character);
		}
	}
}
