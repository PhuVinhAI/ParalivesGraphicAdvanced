using TMPro;

public class UISkillsInProgressBar : UIListItemBase
{
	public TextMeshProUGUI LevelLabel;

	public UISkillItemProgressBar ProgressBar;

	public void UpdateSkillItemProgress(int level, float progress, bool isProgressing, float speed, ulong characterGUID, bool showThumbnail)
	{
		LevelLabel.text = level.ToString();
		ProgressBar.UpdateBurst(0f);
		ProgressBar.UpdateBar(progress, isProgressing, speed, characterGUID, showThumbnail);
	}

	public void UpdateBurst(float progress)
	{
		ProgressBar.UpdateBurst(progress);
	}
}
