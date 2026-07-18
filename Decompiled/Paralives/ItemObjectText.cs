using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class ItemObjectText : ItemObjectComponent
{
	public string Text;

	public FontTypes FontType;

	public bool IsEditableByUser;

	public bool AutoSize;

	[VisibilityBasedOnBoolField("AutoSize", false)]
	public float FontSize = 1f;

	public int SwatchColorID;

	public TextMeshPro TextComponent { get; set; }

	public RectTransform Rect { get; set; }

	private void Awake()
	{
		TextComponent = base.gameObject.GetOrAddComponent<TextMeshPro>();
		Rect = base.gameObject.GetOrAddComponent<RectTransform>();
		Rect.sizeDelta = GetComponent<ItemCubeTransform>().Size;
		TextComponent.alignment = TextAlignmentOptions.Midline;
		TextComponent.enableAutoSizing = AutoSize;
		TextComponent.fontSizeMin = 0f;
	}

	public void SetText(string text)
	{
		if (TextComponent == null)
		{
			Awake();
		}
		Text = text;
		TextComponent.text = text;
	}

	public void RefreshFont()
	{
		TextComponent.font = FontReferences.Instance.GetFont(FontType);
	}

	public void RefreshAutoSize()
	{
		TextComponent.enableAutoSizing = AutoSize;
	}

	public void RefreshSize()
	{
		TextComponent.fontSize = FontSize;
	}

	public void RefreshColor()
	{
		Color[] array = base.Item.Root.Colors;
		if (base.Item.Root.PreviewColors != null)
		{
			array = base.Item.Root.PreviewColors;
		}
		TextComponent.color = GetFixedTMPColor((array != null && array.Length > SwatchColorID) ? array[SwatchColorID] : Color.black);
	}

	private Color GetFixedTMPColor(Color input)
	{
		return new Color(Mathf.Pow(input.r, 2.20022f), Mathf.Pow(input.g, 2.20022f), Mathf.Pow(input.b, 2.20022f), input.a);
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectText:");
		if (IsEditableByUser)
		{
			yaml.AppendLine(" IsEditableByUser:" + IsEditableByUser);
		}
		if (FontType != FontTypes.Default)
		{
			yaml.AppendLine(" FontType:" + FontType);
		}
		if (AutoSize)
		{
			yaml.AppendLine(" AutoSize:" + AutoSize);
		}
		if (!AutoSize && FontSize != 1f)
		{
			yaml.AppendLine(" FontSize:" + FontSize);
		}
		if (SwatchColorID != 0)
		{
			yaml.AppendLine(" SwatchColorID: " + SwatchColorID);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " IsEditableByUser")
			{
				Put(ref IsEditableByUser);
			}
			if (text == " FontType")
			{
				FontType = EnumService.Parse<FontTypes>(base.Value);
			}
			if (text == " AutoSize")
			{
				Put(ref AutoSize);
			}
			if (text == " FontSize")
			{
				Put(ref FontSize);
			}
			if (text == " SwatchColorID")
			{
				Put(ref SwatchColorID);
			}
		}
	}
}
