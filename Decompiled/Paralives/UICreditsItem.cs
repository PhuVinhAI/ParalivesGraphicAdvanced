using System;
using System.Text;
using Setting;
using UnityEngine;
using UnityEngine.UI;

public class UICreditsItem : UIListItemBase
{
	[Header("References")]
	public TranslatedText TranslatedTextHeader;

	public TranslatedText TranslatedTextTitle;

	public Text LabelNames;

	public RectTransform RectTransform;

	public void Init(Credit credit, string[] fileLines = null, int startAtLine = 0)
	{
		TranslatedTextHeader.gameObject.SetActive(credit.Type == CreditType.Header);
		TranslatedTextHeader.Key = "Credit_" + credit.DisplayName;
		TranslatedTextTitle.gameObject.SetActive(credit.Type != CreditType.Header);
		TranslatedTextTitle.Key = "Credit_" + credit.DisplayName;
		LabelNames.enabled = credit.Type != CreditType.Header;
		if (credit.Type == CreditType.NameFromField)
		{
			LabelNames.text = credit.Names;
		}
		else if (credit.Type == CreditType.NamesFromTextFile)
		{
			AssetText assetText = (AssetText)AssetManager.Instance.GetAsset(credit.TextFile);
			LabelNames.text = assetText.Text;
			assetText.Unload();
		}
		else if (credit.Type == CreditType.NamesFromTextFileLoadPerLine)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = startAtLine; i < startAtLine + credit.NumberOfLinesPerUIItem; i++)
			{
				if (i < fileLines.Length)
				{
					stringBuilder.Append(fileLines[i]);
					stringBuilder.Append(Environment.NewLine);
				}
			}
			LabelNames.text = stringBuilder.ToString();
			if (startAtLine != 0)
			{
				TranslatedTextTitle.Key = string.Empty;
				TranslatedTextTitle.Text.text = string.Empty;
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(RectTransform);
	}
}
