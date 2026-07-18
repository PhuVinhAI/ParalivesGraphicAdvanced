using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UIEscapeMenu : UIWindow
{
	public GameObject ButtonCreateNewHousehold;

	public GameObject ButtonStoryteller;

	public GameObject ButtonUnstuck;

	public RectTransform ParentOfContentSizeFitters;

	public static bool IsLayoutDirty { get; set; }

	protected override void OnShow()
	{
		base.OnShow();
		AudioManager.Instance.SetAudioSystemGameMode(base.PlayerOwner.Player, AudioSystemGameMode.PauseMenu, newValue: true);
		CursorManager.Instance.MouseLockedInPlace = false;
		ButtonCreateNewHousehold.SetActive(HouseholdManager.Instance.HasCurrentHousehold && !HouseholdManager.Instance.CurrentHousehold.IsTemporaryHousehold && !base.PlayerOwner.Player.IsInIntro);
		ButtonStoryteller.SetActive(!base.PlayerOwner.Player.IsInIntro);
		ButtonUnstuck.SetActive(HouseholdManager.Instance.HasCurrentHousehold && !base.PlayerOwner.Player.IsInIntro);
	}

	private void Update()
	{
		if (base.IsVisible && IsLayoutDirty)
		{
			RefreshButtonLabelContentSizeFitter();
			IsLayoutDirty = false;
		}
	}

	protected override void InternalOnShowOneFrameLater()
	{
		base.InternalOnShowOneFrameLater();
		RefreshButtonLabelContentSizeFitter();
	}

	public void RefreshButtonLabelContentSizeFitter()
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(ParentOfContentSizeFitters);
	}

	protected override void OnHide()
	{
		base.OnHide();
		AudioManager.Instance.SetAudioSystemGameMode(base.PlayerOwner.Player, AudioSystemGameMode.PauseMenu, newValue: false);
	}

	public override void Back()
	{
		Hide();
	}

	public void OnUnstuckClicked()
	{
		UI.Get<UIPrompt>(0).ShowYesNo("General_Unstuck", "UIPrompt_UnstuckAreYouSure", delegate
		{
			Hide();
			HouseholdManager.Instance.UnstuckHousehold();
		}, defaultIsYes: true, null, 0uL, 0uL);
	}
}
