using TMPro;

public class UISettingSearchReferencesResultItem : UIListItemBase
{
	public TextMeshProUGUI Label;

	private string _resultLine = "";

	public void Init(string resultLine)
	{
		_resultLine = resultLine;
		string[] array = resultLine.Split('>');
		string text = "";
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string text3 = text2;
			int num = -1;
			string text4 = "";
			if (text2.Contains(":"))
			{
				string[] array3 = text2.Split(':');
				text3 = array3[0];
				if (array3[1].Contains("|"))
				{
					string[] array4 = array3[1].Split('|');
					num = int.Parse(array4[0]);
					text4 = array4[1];
				}
				else
				{
					num = int.Parse(array3[1]);
				}
			}
			text = text + text3 + ((text4 != "") ? ("(" + text4 + ")") : ((num != -1) ? ("(" + num + ")") : "")) + " > ";
		}
		text = text.Substring(0, text.Length - 3);
		text = text.Replace("Setting.", "");
		if (text.CustomEndsWith("> GUID"))
		{
			text = "[Declaration] " + text;
			text = text.Bold();
		}
		Label.text = text;
	}

	public void OpenSettings()
	{
		SettingSearchManager.Instance.OpenControlPanel(_resultLine);
	}
}
