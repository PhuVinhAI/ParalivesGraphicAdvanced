using UnityEngine;

public class UIWindow : UIContainer
{
	[Header("UI Window")]
	public bool BlockPlayerActionWhenShown;

	public bool RegisterWindowForEscapeButtonEvent = true;

	public bool BringToFrontOnOpen = true;

	public bool HideOtherInterfacesWhenShown;

	public bool PauseTimeWhenShown;

	public bool ForceCursorVisibleUnlocked;

	public UIWindow[] AlwaysOnTopOfTheseUIPrefabs;

	[Tooltip("Set the same group for UI screens among which only one screen can be shown a time (ie tabs)")]
	public UIWindowGroup UIWindowGroup;

	public HybridPlayer PlayerOwner { get; set; }

	public HybridPlayer PlayerOwnerOrDefault
	{
		get
		{
			if (!IsCommonUI)
			{
				return PlayerOwner;
			}
			return PlayerManager.Instance.GetHybridPlayer(0);
		}
	}

	public int PlayerOwnerIndex
	{
		get
		{
			if (!IsPlayerUI)
			{
				return -1;
			}
			return PlayerOwner.Player.PlayerIndex;
		}
	}

	public bool IsPlayerUI => PlayerOwner != null;

	public bool IsCommonUI => PlayerOwner == null;

	protected override void InternalOnShow()
	{
		base.InternalOnShow();
		base.IsUsingGamePad = PlayerOwnerOrDefault.IsUsingGamePad;
		if (BringToFrontOnOpen)
		{
			base.transform.SetAsLastSibling();
		}
		if (base.UIManager != null)
		{
			base.UIManager.RegisterActiveWindow(this, RegisterWindowForEscapeButtonEvent);
		}
	}

	protected override void InternalOnShowOneFrameLater()
	{
		base.InternalOnShowOneFrameLater();
		if (PlayerOwnerOrDefault.IsUsingGamePad)
		{
			FocusDefaultFocusable();
		}
	}

	protected override void InternalOnHide()
	{
		base.InternalOnHide();
		if (base.UIManager != null)
		{
			base.UIManager.UnregisterActiveWindow(this);
		}
	}
}
