using System.Collections.Generic;
using Setting;

public class GameplaySetter : SetterBase
{
	public GameplaySetter()
	{
		ObjectHierarchy = new List<ObjectHierarchyItem>();
		Object = Settings.Get<Gameplay>();
		Type = typeof(Gameplay);
	}

	public void SetEnableAutonomyForSelectedCharacters(bool enableAutonomyForSelectedCharacters)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableAutonomyForSelectedCharacters", typeof(bool), -1, 0uL));
		SetFieldValue(enableAutonomyForSelectedCharacters);
	}

	public void SetEnableAutonomyForOtherCharacters(bool enableAutonomyForOtherCharacters)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("EnableAutonomyForOtherCharacters", typeof(bool), -1, 0uL));
		SetFieldValue(enableAutonomyForOtherCharacters);
	}

	public void SetShowTogetherCardsOkButton(bool showTogetherCardsOkButton)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowTogetherCardsOkButton", typeof(bool), -1, 0uL));
		SetFieldValue(showTogetherCardsOkButton);
	}

	public void SetShowSuccessChanceWheelSpinningAnimation(bool showSuccessChanceWheelSpinningAnimation)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowSuccessChanceWheelSpinningAnimation", typeof(bool), -1, 0uL));
		SetFieldValue(showSuccessChanceWheelSpinningAnimation);
	}

	public void SetShowCharacterPathLine(bool showCharacterPathLine)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("ShowCharacterPathLine", typeof(bool), -1, 0uL));
		SetFieldValue(showCharacterPathLine);
	}

	public void SetUsesWallGrid(bool usesWallGrid)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("UsesWallGrid", typeof(bool), -1, 0uL));
		SetFieldValue(usesWallGrid);
	}

	public void SetPauseTheGameInBuildMode(bool pauseTheGameInBuildMode)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("PauseTheGameInBuildMode", typeof(bool), -1, 0uL));
		SetFieldValue(pauseTheGameInBuildMode);
	}

	public void SetAutomaticallyStartNewWallWhenDonePlacingWall(bool automaticallyStartNewWallWhenDonePlacingWall)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("AutomaticallyStartNewWallWhenDonePlacingWall", typeof(bool), -1, 0uL));
		SetFieldValue(automaticallyStartNewWallWhenDonePlacingWall);
	}

	public void SetCeilingsCastShadows(bool ceilingsCastShadows)
	{
		ObjectHierarchy.Add(new ObjectHierarchyItem("CeilingsCastShadows", typeof(bool), -1, 0uL));
		SetFieldValue(ceilingsCastShadows);
	}

	public GameplaySetter InMod(ulong modGUID)
	{
		base.CurrentMod = modGUID;
		return this;
	}
}
