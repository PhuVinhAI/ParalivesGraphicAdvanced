using Setting;

public class UIEarlyAccessWarning : UIWindow
{
	public TranslatedText MainText;

	public override void Back()
	{
		Hide();
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			if (Settings.Get<GeneralOptions>().Language == 5933884300885718104L)
			{
				MainText.SetParameters("");
			}
			else
			{
				MainText.SetParameters(TranslationManager.Get("UIEarlyAccessWarning_Spanish"));
			}
		}
	}
}
