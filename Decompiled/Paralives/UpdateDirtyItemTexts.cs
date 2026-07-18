public class UpdateDirtyItemTexts : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectText dirtyText in ItemManager.Instance.DirtyTexts)
		{
			if (dirtyText != null)
			{
				dirtyText.SetText(dirtyText.Item.Root.ItemTexts[dirtyText.Item.GUID].Value);
				dirtyText.RefreshFont();
				dirtyText.RefreshAutoSize();
				dirtyText.RefreshSize();
				dirtyText.RefreshColor();
			}
		}
		ItemManager.Instance.DirtyTexts.Clear();
	}
}
