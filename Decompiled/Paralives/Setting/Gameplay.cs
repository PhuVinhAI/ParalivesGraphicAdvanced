using UnityEngine;

namespace Setting;

[TranslatedLabel("Settings_GameplayOptions_")]
[GenerateSettingAPI]
public class Gameplay : SettingBase
{
	[Header("LiveMode")]
	public bool EnableAutonomyForSelectedCharacters = true;

	public bool EnableAutonomyForOtherCharacters = true;

	public bool ShowTogetherCardsOkButton;

	public bool ShowSuccessChanceWheelSpinningAnimation = true;

	public bool ShowCharacterPathLine;

	[Header("BuildMode")]
	public bool UsesWallGrid = true;

	public bool PauseTheGameInBuildMode = true;

	public bool AutomaticallyStartNewWallWhenDonePlacingWall;

	public bool CeilingsCastShadows;

	private bool _previousCeilingShadows;

	public override void Start()
	{
		CheckCeilingShadows();
	}

	public override void UpdateWhenDirty()
	{
		CheckCeilingShadows();
	}

	private void CheckCeilingShadows()
	{
		if (_previousCeilingShadows != CeilingsCastShadows)
		{
			_previousCeilingShadows = CeilingsCastShadows;
			BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		}
	}
}
