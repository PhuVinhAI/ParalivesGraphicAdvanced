public class UIGameAutoSave : UIWindow
{
	public bool AutoSaveHasCompleted { get; set; }

	private void Update()
	{
		if (base.IsVisible && AutoSaveHasCompleted && base.TimeVisible > 1.8f)
		{
			Hide();
		}
	}

	public override void Show()
	{
		base.Show();
		AutoSaveHasCompleted = false;
	}
}
