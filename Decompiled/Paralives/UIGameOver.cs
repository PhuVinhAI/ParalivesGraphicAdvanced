using Setting;
using UnityEngine;

public class UIGameOver : UIWindow
{
	private float timer;

	protected override void OnShow()
	{
		timer = 0f;
		base.OnShow();
	}

	private void Update()
	{
		if (base.IsVisible && !(timer < 0f))
		{
			if (timer < 5f)
			{
				timer += Time.unscaledDeltaTime;
				return;
			}
			timer = -1f;
			ShowPrompt();
		}
	}

	private void ShowPrompt()
	{
		UIPrompt uIPrompt = UI.Get<UIPrompt>(base.PlayerOwnerIndex);
		uIPrompt.CanHideWithEscapeButton = false;
		uIPrompt.ActionOnClickOut = delegate
		{
			ShowPrompt();
		};
		uIPrompt.Show("UIGameOver_Title", "UIGameOver_Message", new UIPromptData
		{
			ButtonText = "UIGameOver_MainMenu",
			CallbackAction = delegate
			{
				Hide();
				SystemManager.Instance.RegisterMessage(new MessageUnloadGame());
			}
		}, new UIPromptData
		{
			ButtonText = "UIGameOver_NewHousehold",
			CallbackAction = delegate
			{
				Hide();
				HouseholdManager.Instance.CreateNewHousehold(base.PlayerOwnerIndex);
				PlayerManager.Instance.GetHybridPlayer(base.PlayerOwnerIndex).HybridCamera.FreeCamera.TargetDistance = Settings.Get<FreeCamera>().MaxZoomDistance;
			}
		});
	}
}
