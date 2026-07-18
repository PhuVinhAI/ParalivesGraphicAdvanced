using Setting;
using UnityEngine;

public class GlobalColorManager : MonoBehaviour
{
	public static GlobalColorManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
	}

	public bool GetGlobalRecoloringStatus(AssetCharacterVisualData characterVisualData, ulong tag)
	{
		foreach (SaveDataCharacterGlobalColor globalColor in characterVisualData.GlobalColors)
		{
			if (globalColor.Tag == tag)
			{
				return globalColor.FollowsAutoRecoloringRules;
			}
		}
		return true;
	}

	public void SetGlobalRecoloringStatus(AssetCharacterVisualData characterVisualData, ulong tag, bool newStatus)
	{
		for (int i = 0; i < characterVisualData.GlobalColors.Count; i++)
		{
			if (characterVisualData.GlobalColors[i].Tag == tag)
			{
				characterVisualData.GlobalColors[i].FollowsAutoRecoloringRules = newStatus;
				return;
			}
		}
		characterVisualData.GlobalColors.Add(new SaveDataCharacterGlobalColor
		{
			Tag = tag,
			FollowsAutoRecoloringRules = newStatus
		});
	}

	public void SetGlobalColor(AssetCharacter character, ulong tag, Color[] colors, BodySides side, int playerID = 0, int actionID = 0, ulong assetCharacterVisualGUID = 0uL, Color[] previousColors = null)
	{
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(tag);
		for (int i = 0; i < character.Visual.Data.GlobalColors.Count; i++)
		{
			SaveDataCharacterGlobalColor saveDataCharacterGlobalColor = character.Visual.Data.GlobalColors[i];
			if (saveDataCharacterGlobalColor.Tag != tag || saveDataCharacterGlobalColor.Side != side)
			{
				continue;
			}
			if (actionID != 0 && saveDataCharacterGlobalColor.Colors != null)
			{
				UndoRedoManager.Instance.AddAction(new SetGlobalSwatchAction
				{
					ActionID = actionID,
					AssetCharacterVisualGUID = assetCharacterVisualGUID,
					PreviousColors = previousColors,
					NewColors = colors,
					Side = side,
					TagGUID = tag,
					AssetCharacterGUID = character.GUID,
					ColorOverride = saveDataCharacterGlobalColor.WasOverridenManually
				}, playerID);
				if (tagByGUID.GlobalColorOverrides != null)
				{
					GlobalColorOverride[] globalColorOverrides = tagByGUID.GlobalColorOverrides;
					foreach (GlobalColorOverride globalColorOverride in globalColorOverrides)
					{
						if (ProcessGlobalColorRequirement(character.GUID, globalColorOverride))
						{
							saveDataCharacterGlobalColor.WasOverridenManually = true;
						}
					}
				}
			}
			saveDataCharacterGlobalColor.Colors = colors;
			return;
		}
		character.Visual.Data.GlobalColors.Add(new SaveDataCharacterGlobalColor
		{
			Colors = colors,
			Tag = tag,
			Side = side
		});
		if (actionID != 0)
		{
			Debug.Log($"?? tag {tagByGUID.DisplayName} actioID {actionID} new {colors[0]}");
			UndoRedoManager.Instance.AddAction(new SetGlobalSwatchAction
			{
				ActionID = actionID,
				AssetCharacterVisualGUID = assetCharacterVisualGUID,
				NewColors = colors,
				Side = side,
				TagGUID = tag,
				AssetCharacterGUID = character.GUID,
				ColorOverride = false
			}, playerID);
		}
	}

	public void SetGlobalColorPreview(AssetCharacterVisualData characterVisualData, ulong tag, Color[] colors, BodySides side)
	{
		for (int i = 0; i < characterVisualData.GlobalColors.Count; i++)
		{
			SaveDataCharacterGlobalColor saveDataCharacterGlobalColor = characterVisualData.GlobalColors[i];
			if (saveDataCharacterGlobalColor.Tag == tag && saveDataCharacterGlobalColor.Side == side)
			{
				saveDataCharacterGlobalColor.Colors = colors;
				break;
			}
		}
	}

	public Color[] GetGlobalColorColors(AssetCharacter character, ulong tag, BodySides side)
	{
		foreach (SaveDataCharacterGlobalColor globalColor in character.Visual.Data.GlobalColors)
		{
			if (globalColor.Tag == tag && globalColor.Side == side && globalColor.Colors != null && globalColor.Colors.Length != 0)
			{
				return globalColor.Colors;
			}
		}
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(tag);
		SaveDataCharacterGlobalColor saveDataCharacterGlobalColor = new SaveDataCharacterGlobalColor();
		saveDataCharacterGlobalColor.Tag = tag;
		saveDataCharacterGlobalColor.Side = side;
		saveDataCharacterGlobalColor.Colors = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(tagByGUID.SwatchGroup, tagByGUID.SwatchThumbnailType).GetColors();
		character.Visual.Data.GlobalColors.Add(saveDataCharacterGlobalColor);
		return saveDataCharacterGlobalColor.Colors;
	}

	public Color[] GetGlobalOrOverridenColors(AssetCharacter character, ulong tag, BodySides side)
	{
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(tag);
		if (tagByGUID.GlobalColorReferenceOverride != 0L)
		{
			tag = tagByGUID.GlobalColorReferenceOverride;
		}
		foreach (SaveDataCharacterGlobalColor globalColor in character.Visual.Data.GlobalColors)
		{
			if (globalColor.Tag != tag || globalColor.Side != side || globalColor.Colors == null || globalColor.Colors.Length == 0)
			{
				continue;
			}
			if (tagByGUID.GlobalColorOverrides != null && !globalColor.WasOverridenManually)
			{
				GlobalColorOverride[] globalColorOverrides = tagByGUID.GlobalColorOverrides;
				foreach (GlobalColorOverride globalColorOverride in globalColorOverrides)
				{
					if (ProcessGlobalColorRequirement(character.GUID, globalColorOverride))
					{
						return globalColorOverride.OverrideColors.ToColorArray();
					}
				}
			}
			return globalColor.Colors;
		}
		SaveDataCharacterGlobalColor saveDataCharacterGlobalColor = new SaveDataCharacterGlobalColor();
		saveDataCharacterGlobalColor.Tag = tag;
		saveDataCharacterGlobalColor.Side = side;
		saveDataCharacterGlobalColor.Colors = SwatchManager.Instance.GetFirstDefaultSwatchForGroup(tagByGUID.SwatchGroup, tagByGUID.SwatchThumbnailType).GetColors();
		character.Visual.Data.GlobalColors.Add(saveDataCharacterGlobalColor);
		return saveDataCharacterGlobalColor.Colors;
	}

	public bool ProcessGlobalColorRequirement(ulong characterGUID, GlobalColorOverride globalColorOverride)
	{
		ContextEvaluationManager instance = ContextEvaluationManager.Instance;
		ContextRequirement[] requirements = globalColorOverride.Requirements;
		foreach (ContextRequirement requirement in requirements)
		{
			if (!instance.Evaluate(requirement, new ContextData
			{
				CharacterGUID = characterGUID
			}))
			{
				return false;
			}
		}
		return true;
	}
}
