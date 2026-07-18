public class UpdateCharacterClearOfferedWants : ParaSystemBase
{
	public override void LateUpdate()
	{
		if (ParaTime.IsPaused || PlayerManager.Instance.HybridPlayer1.Player.IsInIntro || !HouseholdManager.Instance.HasCurrentHousehold)
		{
			return;
		}
		foreach (ulong character in HouseholdManager.Instance.CurrentHousehold.Data.Characters)
		{
			AssetManager.Instance.GetCharacter(character)?.Data.OfferedWants.Clear();
		}
	}
}
