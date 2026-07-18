using UnityEngine;

public class ButtonOpenUIWindow : ButtonAction
{
	[Header("UI To Open")]
	public UIWindow UIWindowPrefab;

	public bool HideIfWasAlreadyOpen;

	public bool FadeToBlackTransition;

	protected override void OnButtonPressed()
	{
		if (FadeToBlackTransition)
		{
			UITransitionFade uITransitionFade = UI.Get<UITransitionFade>(0);
			uITransitionFade.ActionFadedIn = OpenUI;
			uITransitionFade.Show();
		}
		else
		{
			OpenUI();
		}
	}

	public void OpenUI()
	{
		int playerIndex = -1;
		UIWindow componentInParent = GetComponentInParent<UIWindow>();
		if (componentInParent != null)
		{
			playerIndex = componentInParent.PlayerOwnerIndex;
		}
		UIWindow byPrefab = UI.GetByPrefab(UIWindowPrefab, playerIndex);
		if (!byPrefab.IsVisible)
		{
			byPrefab.Show();
		}
		else if (HideIfWasAlreadyOpen)
		{
			byPrefab.Hide();
		}
	}
}
