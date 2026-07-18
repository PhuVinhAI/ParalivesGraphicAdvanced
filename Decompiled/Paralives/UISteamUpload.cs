using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISteamUpload : UIWindow
{
	public TextMeshProUGUI TitleLabel;

	public Slider ProgressSlider;

	public TextMeshProUGUI ProgressLabel;

	public void Show(string key, float progress)
	{
		base.Show();
		TitleLabel.text = TranslationManager.Get(key);
		UpdateProgress(progress);
	}

	public void UpdateProgress(float progress)
	{
		ProgressSlider.value = progress;
		ProgressLabel.text = TranslationManager.Get("Steamworks_UploadPercentage", Mathf.RoundToInt(progress));
	}
}
