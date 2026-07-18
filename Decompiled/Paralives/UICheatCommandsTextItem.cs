using Paralives.UIAnimations;
using Setting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICheatCommandsTextItem : UIListItemBase
{
	[Header("References")]
	public TextMeshProUGUI Label;

	public ContentSizeFitter ContentSizeFitter;

	public Paralives.UIAnimations.AnimationUnit AnimationTextAppear;

	private UICheatCommands _uiCheatCommands;

	public string Text { get; set; }

	public CheatCommandTextStyle Style { get; set; }

	public void Init(UICheatCommands uiCheatCommands, string text, CheatCommandTextStyle style, bool? overrideAnimation = null)
	{
		Text = text;
		Style = style;
		_uiCheatCommands = uiCheatCommands;
		Label.text = ((Style == CheatCommandTextStyle.InputCommand) ? "> " : "") + Text;
		Label.color = GetStyleColor();
		ContentSizeFitter.SetLayoutVertical();
		AnimationTextAppear.Stop();
		if (overrideAnimation.HasValue)
		{
			if (overrideAnimation == true)
			{
				AnimationTextAppear.Play();
			}
		}
		else if (style != CheatCommandTextStyle.InputCommand && style != CheatCommandTextStyle.Suggestion && style != CheatCommandTextStyle.SelectedSuggestion && style != CheatCommandTextStyle.Parameter)
		{
			AnimationTextAppear.Play();
		}
	}

	private Color GetStyleColor()
	{
		Cheats cheats = Settings.Get<Cheats>();
		return Style switch
		{
			CheatCommandTextStyle.Results => cheats.ColorResults, 
			CheatCommandTextStyle.Error => cheats.ColorError, 
			CheatCommandTextStyle.Suggestion => cheats.ColorSuggestion, 
			CheatCommandTextStyle.SelectedSuggestion => cheats.ColorSelectedSuggestion, 
			_ => cheats.ColorDefault, 
		};
	}

	protected override void OnListItemClicked()
	{
		base.OnListItemClicked();
		if (Style == CheatCommandTextStyle.InputCommand)
		{
			_uiCheatCommands.InputCommand.text = Text;
			_uiCheatCommands.OnValidateInput();
		}
	}
}
