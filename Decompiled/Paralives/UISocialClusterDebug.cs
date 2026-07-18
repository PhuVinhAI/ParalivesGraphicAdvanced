using System;
using TMPro;
using UnityEngine;

public class UISocialClusterDebug : UIContainer
{
	[Header("References")]
	public TextMeshProUGUI EnumLabel;

	public TextMeshProUGUI TopLabel;

	private bool IsInCharacterEnum => PlayerManager.Instance.Players[0].SelectedCharactersGUID.Count == 1;

	private void Update()
	{
		_ = base.IsVisible;
	}

	public override void Show()
	{
		base.Show();
		UpdateLabels();
	}

	public void OnClickEnumLeft()
	{
		if (IsInCharacterEnum)
		{
			SocialClusterDebugPositionGizmos.CurrentShownCharacterScore--;
			if (SocialClusterDebugPositionGizmos.CurrentShownCharacterScore < SocialClusterDebugPositionGizmos.CharacterPositionScoreFunctions.DistanceToMoveToPosition)
			{
				SocialClusterDebugPositionGizmos.CurrentShownCharacterScore = SocialClusterDebugPositionGizmos.CharacterPositionScoreFunctions.All;
			}
		}
		else
		{
			SocialClusterDebugPositionGizmos.CurrentShownPositionScore--;
			if (SocialClusterDebugPositionGizmos.CurrentShownPositionScore < SocialClusterDebugPositionGizmos.PositionScoreFonctions.DistanceAndAngleFromSocialTarget)
			{
				SocialClusterDebugPositionGizmos.CurrentShownPositionScore = SocialClusterDebugPositionGizmos.PositionScoreFonctions.All;
			}
		}
		UpdateLabels();
	}

	private void UpdateLabels()
	{
		if (IsInCharacterEnum)
		{
			EnumLabel.text = InsertSpaces(SocialClusterDebugPositionGizmos.CurrentShownCharacterScore.ToString());
			TopLabel.text = "Selected Character Position Score";
		}
		else
		{
			EnumLabel.text = InsertSpaces(SocialClusterDebugPositionGizmos.CurrentShownPositionScore.ToString());
			TopLabel.text = "Position Score";
		}
	}

	private string InsertSpaces(string input)
	{
		string text = string.Empty;
		for (int i = 0; i < input.Length; i++)
		{
			char c = input[i];
			if (char.IsUpper(c))
			{
				text += " ";
			}
			text += c;
		}
		return text.Trim();
	}

	public void OnClickEnumRight()
	{
		if (IsInCharacterEnum)
		{
			SocialClusterDebugPositionGizmos.CurrentShownCharacterScore++;
			if ((int)SocialClusterDebugPositionGizmos.CurrentShownCharacterScore > Enum.GetValues(typeof(SocialClusterDebugPositionGizmos.CharacterPositionScoreFunctions)).Length - 1)
			{
				SocialClusterDebugPositionGizmos.CurrentShownCharacterScore = SocialClusterDebugPositionGizmos.CharacterPositionScoreFunctions.DistanceToMoveToPosition;
			}
		}
		else
		{
			SocialClusterDebugPositionGizmos.CurrentShownPositionScore++;
			if ((int)SocialClusterDebugPositionGizmos.CurrentShownPositionScore > Enum.GetValues(typeof(SocialClusterDebugPositionGizmos.PositionScoreFonctions)).Length - 1)
			{
				SocialClusterDebugPositionGizmos.CurrentShownPositionScore = SocialClusterDebugPositionGizmos.PositionScoreFonctions.DistanceAndAngleFromSocialTarget;
			}
		}
		UpdateLabels();
	}
}
