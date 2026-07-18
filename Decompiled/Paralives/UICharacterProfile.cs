public class UICharacterProfile : UIWindow
{
	public UIProfile UIProfile;

	private void Update()
	{
		if (base.IsVisible)
		{
			UIProfile.Refresh(base.PlayerOwnerIndex);
		}
	}

	public override void Show()
	{
		base.Show();
	}

	public override void Hide()
	{
		base.Hide();
	}

	public override void Back()
	{
		Hide();
	}
}
