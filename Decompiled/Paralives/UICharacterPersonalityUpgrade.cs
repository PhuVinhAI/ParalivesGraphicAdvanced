using Setting;

public class UICharacterPersonalityUpgrade : UIWindow
{
	public UIProfile UIProfile;

	public LevelUpTrait LevelUpTrait;

	private ulong _fromLifestage;

	private void Update()
	{
		if (base.IsVisible)
		{
			UIProfile.RefreshPersonalityLevelUp(base.PlayerOwnerIndex, LevelUpTrait);
		}
	}

	public void Init(LevelUpTrait levelUpTrait, ulong fromLifeStage)
	{
		LevelUpTrait = levelUpTrait;
		_fromLifestage = fromLifeStage;
	}

	public override void Show()
	{
		base.Show();
	}

	public void OnCancelUpgrade()
	{
		UIProfile.ReinitTemporaryTraitAndPoints();
		base.Hide();
	}

	public void OnValidateUpgrade()
	{
		if (!UIProfile.ApplyNewTraitPointOrEvolution())
		{
			UI.Get<UIFloatingText>(0).ShowAtCenterOfScreen(Settings.Get<FloatingText>().ProfileLoseMoney, TranslationManager.Get("Notification_NothingChosen"));
			return;
		}
		UIProfile.ReinitTemporaryTraitAndPoints();
		if (_fromLifestage == 0L)
		{
			UIProfile.Character.Data.PersonalityLevel++;
		}
		else
		{
			LifeStageManager.Instance.DecrementLifestageUnlock(_fromLifestage, UIProfile.Character);
		}
		Settings.Get<Audio>().LiveMode.AudioPersonalityUpgradePicked.Play();
		UIProfile.Character.IsSaveDirty = true;
		base.Hide();
	}
}
