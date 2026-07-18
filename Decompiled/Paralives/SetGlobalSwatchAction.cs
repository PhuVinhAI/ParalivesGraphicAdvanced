using System.Collections.Generic;
using Setting;
using UnityEngine;

public class SetGlobalSwatchAction : UndoRedoAction
{
	public ulong AssetCharacterVisualGUID;

	public ulong AssetCharacterGUID;

	public ulong TagGUID;

	public Color[] NewColors;

	public Color[] PreviousColors;

	public BodySides Side;

	public bool ColorOverride;

	public override void Undo()
	{
		SetGlobalSwatch(PreviousColors);
	}

	public override void Redo()
	{
		SetGlobalSwatch(NewColors);
	}

	private void SetGlobalSwatch(Color[] colors)
	{
		AssetCharacterVisual assetCharacterVisual = (AssetCharacterVisual)AssetManager.Instance.GetAsset(AssetCharacterVisualGUID);
		List<SaveDataCharacterGlobalColor> globalColors = assetCharacterVisual.Data.GlobalColors;
		bool flag = false;
		CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(TagGUID);
		for (int i = 0; i < globalColors.Count; i++)
		{
			if (globalColors[i].Tag != TagGUID || globalColors[i].Side != Side)
			{
				continue;
			}
			globalColors[i].Colors = colors;
			if (tagByGUID.GlobalColorOverrides != null)
			{
				GlobalColorOverride[] globalColorOverrides = tagByGUID.GlobalColorOverrides;
				foreach (GlobalColorOverride globalColorOverride in globalColorOverrides)
				{
					if (GlobalColorManager.Instance.ProcessGlobalColorRequirement(AssetCharacterGUID, globalColorOverride))
					{
						globalColors[i].WasOverridenManually = ColorOverride;
					}
				}
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			globalColors.Add(new SaveDataCharacterGlobalColor
			{
				Colors = colors,
				Tag = TagGUID,
				Side = Side
			});
		}
		assetCharacterVisual.IsSaveDirty = true;
		assetCharacterVisual.Data.IsTextureDirty = true;
		Swatch swatchByColor = SwatchManager.Instance.GetSwatchByColor(colors, 0uL);
		UICharacterCreatorGlobalSwatches activeCharacterCreatorGlobalSwatches = UI.GetOrNull<UICharacterCreator>(base.PlayerIndex).UICharacterCreatorContextualList.ActiveCharacterCreatorGlobalSwatches;
		if (activeCharacterCreatorGlobalSwatches != null)
		{
			activeCharacterCreatorGlobalSwatches.SwatchList.RefreshSelected(swatchByColor?.GUID ?? 0);
		}
	}
}
