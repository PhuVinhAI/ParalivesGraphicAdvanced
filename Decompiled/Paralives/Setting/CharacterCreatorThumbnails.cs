using System;
using Unity.Mathematics;
using UnityEngine;

namespace Setting;

public class CharacterCreatorThumbnails : SettingBase
{
	public class ThumbnailTypeData
	{
		public int2 ThumbnailSize;

		public Color BackgroundColor;
	}

	[ClassGUID("GUID", "DisplayName", "")]
	public class ThumbnailFramingRule
	{
		[Header("General Data")]
		public ulong GUID;

		public string DisplayName;

		public float CameraFieldOfViewOverride = 10f;

		[AssetInspector(AssetType.Animation)]
		public ulong PoseAnimation;

		[Tooltip("If set to 0, this will wait the duration of the animation")]
		public float AnimationDurationOverride;

		[Header("Selection rules")]
		[SettingItemReference(typeof(CharacterModels), "Models", true)]
		public UlongAndGuid[] CharacterModels;

		[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
		public UlongAndGuid[] SectionTags;

		[Header("Camera position")]
		public string BoneName;

		public Vector3 OffsetFromBone;

		public Vector3 LocalEulerAngle;

		public float DistanceFromBone;

		[Header("Test")]
		public Action ActionTestCamera;

		public bool HasModel(ulong characterModel)
		{
			for (int i = 0; i < CharacterModels.Length; i++)
			{
				if (CharacterModels[i] == characterModel)
				{
					return true;
				}
			}
			return false;
		}

		public bool HasTag(ulong tag)
		{
			if (SectionTags == null)
			{
				return false;
			}
			for (int i = 0; i < SectionTags.Length; i++)
			{
				if (SectionTags[i] == tag)
				{
					return true;
				}
			}
			return false;
		}
	}

	[Header("Thumbnail Data")]
	public ThumbnailTypeData PresetData;

	public ThumbnailTypeData EquipmentData;

	public ThumbnailTypeData HeadshotData;

	public ThumbnailTypeData OutfitData;

	[Header("Equipment Thumbnails Rules")]
	public ThumbnailFramingRule[] ThumbnailFramingRules;

	[Header("Directional Light Settings")]
	public float3 DirectionalLightAngle;

	public Color DirectionalLightColor = Color.white;

	public float DirectionalLightIntensity = 1f;

	public override void UpdateWhenDirty()
	{
		RefreshControlPanelButtonCallbacks();
	}

	public override void Start()
	{
		RefreshControlPanelButtonCallbacks();
	}

	private void RefreshControlPanelButtonCallbacks()
	{
		ThumbnailFramingRule[] thumbnailFramingRules = ThumbnailFramingRules;
		foreach (ThumbnailFramingRule rule in thumbnailFramingRules)
		{
			rule.ActionTestCamera = delegate
			{
				if (SavedGameManager.Instance.HasLoadedSavedGame)
				{
					CharacterThumbnailManager.Instance.CreateDebugRequest(rule);
					UIPrompt uIPrompt = UI.Get<UIPrompt>(0);
					uIPrompt.ShowOk("UIPrompt_ThumbnailGeneration", "UIPrompt_ThumbnailGeneratedMessage", null, 0uL);
					uIPrompt.AddMessageParameters(new string[1] { rule.DisplayName });
				}
				else
				{
					UI.Get<UIPrompt>().ShowErrorOk("UIPrompt_ThumbnailGenerationError", null, 0uL);
				}
			};
		}
	}

	public ThumbnailFramingRule GetRuleByGUID(ulong guid)
	{
		for (int i = 0; i < ThumbnailFramingRules.Length; i++)
		{
			if (ThumbnailFramingRules[i].GUID == guid)
			{
				return ThumbnailFramingRules[i];
			}
		}
		return null;
	}

	public ulong GetRuleByModelAndTags(ulong characterModel, ulong[] tags)
	{
		if (tags == null)
		{
			return 0uL;
		}
		ThumbnailFramingRule[] thumbnailFramingRules = ThumbnailFramingRules;
		foreach (ThumbnailFramingRule thumbnailFramingRule in thumbnailFramingRules)
		{
			if (!thumbnailFramingRule.HasModel(characterModel))
			{
				continue;
			}
			for (int j = 0; j < tags.Length; j++)
			{
				if (thumbnailFramingRule.HasTag(tags[j]))
				{
					return thumbnailFramingRule.GUID;
				}
			}
		}
		return 0uL;
	}
}
