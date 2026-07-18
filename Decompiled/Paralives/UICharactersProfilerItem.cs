using Setting;
using TMPro;
using UnityEngine;

public class UICharactersProfilerItem : UIListItemBase
{
	public TextMeshProUGUI LabelName;

	public TextMeshProUGUI LabelAutonomy;

	public TextMeshProUGUI LabelStatus;

	public SmallCharacterThumbnailList CharacterThumbnail;

	public TooltipOpenerSimple Tooltip;

	public AssetCharacter Character { get; private set; }

	public void Init(AssetCharacter character)
	{
		Character = character;
		LabelName.text = character.Data.FullName;
		string text = "Visible";
		if (character.Data.IsDead)
		{
			text = "Dead";
		}
		else if (character.Data.TakenAwayBySocialServices)
		{
			text = "Taken Away";
		}
		else if (!character.IsVisualLoaded)
		{
			text = "Unloaded";
		}
		else
		{
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
			if (loadedCharacterVisual != null && !loadedCharacterVisual.IsVisible)
			{
				text = "Hidden";
			}
		}
		LabelStatus.text = text;
		CharacterThumbnail.UpdateCharacter(character);
		if (base.IsMouseHovered)
		{
			Tooltip.TextToShow = CharacterManager.Instance.GetLiveModeDebugCharacterTooltip(character);
		}
		ulong num = 0uL;
		AssetHousehold householdOfCharacter = HouseholdManager.Instance.GetHouseholdOfCharacter(character.GUID);
		if (householdOfCharacter != null)
		{
			num = householdOfCharacter.GUID;
		}
		if (num == HouseholdManager.Instance.CurrentHouseholdGUID)
		{
			LabelAutonomy.text = "In Household";
		}
		else if (character.Data.CurrentTownAutonomyRule != 0L)
		{
			LabelAutonomy.text = Settings.Get<Autonomy>().GetTownAutonomyRuleByGUID(character.Data.CurrentTownAutonomyRule).DisplayName;
			if (character.Data.CurrentTownAutonomyWalkPath.Count > 0)
			{
				TextMeshProUGUI labelAutonomy = LabelAutonomy;
				labelAutonomy.text = labelAutonomy.text + " [" + character.Data.CurrentTownAutonomyWalkPath.Count + "]";
			}
			if (character.Data.EndOfCurrentTownAutonomyAction != 0f)
			{
				TextMeshProUGUI labelAutonomy2 = LabelAutonomy;
				labelAutonomy2.text = labelAutonomy2.text + " " + Mathf.RoundToInt(character.Data.EndOfCurrentTownAutonomyAction - ParaTime.TotalMinutes);
			}
		}
		else
		{
			LabelAutonomy.text = "";
		}
	}
}
