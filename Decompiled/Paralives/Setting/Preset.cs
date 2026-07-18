namespace Setting;

[GenerateSettingAPI]
public class Preset : SettingBase
{
	public PresetItem[] Presets;

	public PresetResetter[] PresetResetters;

	public PresetItem GetPresetByGUID(ulong guid)
	{
		PresetItem[] presets = Presets;
		foreach (PresetItem presetItem in presets)
		{
			if (presetItem.GUID == guid)
			{
				return presetItem;
			}
		}
		return null;
	}

	public override void Start()
	{
		SetActions();
	}

	public override void UpdateWhenDirty()
	{
		SetActions();
	}

	private void SetActions()
	{
		PresetItem[] presets = Presets;
		foreach (PresetItem item in presets)
		{
			item.ApplyPreset = delegate
			{
				PresetManager.Instance.ApplyPresetItem(item, AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID()));
			};
			item.UpdatePreset = delegate
			{
				PresetManager.Instance.UpdatePreset(item, AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID()));
			};
		}
		PresetResetter[] presetResetters = PresetResetters;
		foreach (PresetResetter item2 in presetResetters)
		{
			item2.CreateNewPresetFromSelectedCharacter = delegate
			{
				UI.Get<UIForm>(0).Show("Create a new preset", new UIFormItemData
				{
					LabelKey = "Preset name",
					SetAction = item2.CallbackNewPresetName
				});
			};
			item2.ApplyReset = delegate
			{
				PresetManager.Instance.ApplyPresetResetter(AssetManager.Instance.GetCharacter(PlayerManager.Instance.Players[0].GetSelectedCharacterGUID()), item2);
			};
		}
	}
}
