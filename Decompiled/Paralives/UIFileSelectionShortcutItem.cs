using UnityEngine;

public class UIFileSelectionShortcutItem : MonoBehaviour
{
	public UIFileSelection UIFileSelection;

	public TranslatedText ShortcutNameTranslatedText;

	private string _path;

	public void Init(string shortcutName, string shortcutPath)
	{
		ShortcutNameTranslatedText.Key = shortcutName;
		_path = shortcutPath;
	}

	public void OnItemClicked()
	{
		UIFileSelection.OnShortcutItemClicked(_path);
	}
}
