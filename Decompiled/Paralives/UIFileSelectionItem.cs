using System.IO;
using TMPro;
using UnityEngine.UI;

public class UIFileSelectionItem : UIListItemBase
{
	public UIFileSelection UIFileSelection;

	public TextMeshProUGUI LabelFileName;

	public Image ImageIcon;

	public string FileName => Path.Substring(Path.LastIndexOf("\\") + 1);

	public string Path { get; set; }

	public bool IsFolder { get; set; }

	public void Init(string path, bool isFolder)
	{
		Path = path;
		IsFolder = isFolder;
		FileInfo fileInfo = new FileInfo(Path);
		LabelFileName.text = fileInfo.Name;
		ImageIcon.sprite = (IsFolder ? AssetManager.Instance.SpriteIconFolder : AssetManager.Instance.GetIconAssociatedWithAssetFileType(path));
	}

	protected override void OnListItemClicked()
	{
		UIFileSelection.Validate();
	}
}
