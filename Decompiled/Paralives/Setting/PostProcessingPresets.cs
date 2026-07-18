using UnityEngine;

namespace Setting;

public class PostProcessingPresets : SettingBase
{
	public PostProcessingPreset[] AllPostProcessingPresets;

	[SettingItemReference(typeof(PostProcessingPresets), "AllPostProcessingPresets", true)]
	public ulong ThumbnailPostProcessing;

	public ParaHorizonBasedAmbientOcclusion HorizonBasedAmbienOcclusionSettings;

	[Header("Main bloom effect")]
	public bool MainPostProcessDefaultBloomIsTiedToHourOfDay;

	[VisibilityBasedOnBoolField("MainPostProcessDefaultBloomIsTiedToHourOfDay", true)]
	public float BloomIntensityDay;

	[VisibilityBasedOnBoolField("MainPostProcessDefaultBloomIsTiedToHourOfDay", true)]
	public float BloomIntensityNight;

	public override void Start()
	{
		BindActionsApplyPostProcessing();
	}

	public override void UpdateWhenDirty()
	{
		BindActionsApplyPostProcessing();
	}

	private void BindActionsApplyPostProcessing()
	{
		PostProcessingPreset[] allPostProcessingPresets = AllPostProcessingPresets;
		foreach (PostProcessingPreset postProcessingPreset in allPostProcessingPresets)
		{
			postProcessingPreset.ActionApplyPostProcessing = delegate
			{
				PostProcessingManager.Instance.TogglePostProcessingPreset(postProcessingPreset.GUID);
			};
		}
	}

	public PostProcessingPreset GetFilterByGUID(ulong guid)
	{
		if (AllPostProcessingPresets != null)
		{
			PostProcessingPreset[] allPostProcessingPresets = AllPostProcessingPresets;
			foreach (PostProcessingPreset postProcessingPreset in allPostProcessingPresets)
			{
				if (postProcessingPreset.GUID == guid)
				{
					return postProcessingPreset;
				}
			}
		}
		return null;
	}

	public PostProcessingPreset GetPostProcessingPresetByName(string name)
	{
		if (AllPostProcessingPresets != null)
		{
			PostProcessingPreset[] allPostProcessingPresets = AllPostProcessingPresets;
			foreach (PostProcessingPreset postProcessingPreset in allPostProcessingPresets)
			{
				if (postProcessingPreset.DisplayName == name)
				{
					return postProcessingPreset;
				}
			}
		}
		return null;
	}
}
