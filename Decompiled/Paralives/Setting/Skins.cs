using System.Collections.Generic;
using UnityEngine;

namespace Setting;

[GenerateSettingAPI]
public class Skins : SettingBase
{
	[GenerateDuplicationAPI("")]
	public Skin[] AllSkins;

	[IgnoreGenerateSettingAPI]
	public SkinType[] SkinTypes;

	[IgnoreGenerateSettingAPI]
	public SkinPropertyTag[] SkinPropertyTags;

	[Header("Skin Selection UI References")]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong SkinSelectionUITitlePropertyTag;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong SkinSelectionUIThumbnailPropertyTag;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong SkinSelectionUISuccessChancePropertyTag;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong SkinSelectionUIThumbnailCatalogueItemPropertyTag;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong SkinSelectionUIActionStepsPropertyTag;

	[Header("Skin Properties reference")]
	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong FoodGroupPropertyTag;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	[IgnoreGenerateSettingAPI]
	public ulong SpoilingTimePropertyTag;

	[Header("Level Colors")]
	public IntAndGuid[] LevelDifferences;

	public ColorAndGuid[] LevelColors;

	[Header("Debug")]
	[Dangerous(true, 0f)]
	public bool ItemShowEditSkin;

	public override void Start()
	{
		Refresh();
	}

	public override void UpdateWhenDirty()
	{
		Refresh();
	}

	private void Refresh()
	{
		Skin[] allSkins = AllSkins;
		foreach (Skin skin in allSkins)
		{
			skin.ActionDuplicate = delegate
			{
				SkinDuplicator.Duplicate(skin);
				UIInspector[] array = Object.FindObjectsOfType<UIInspector>();
				for (int j = 0; j < array.Length; j++)
				{
					array[j].SetLayoutDirty();
				}
				Refresh();
			};
		}
	}

	public Skin GetSkinByGUID(ulong GUID)
	{
		Skin[] allSkins = AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.GUID == GUID)
			{
				return skin;
			}
		}
		return null;
	}

	public SkinType GetSkinTypeByGUID(ulong GUID)
	{
		SkinType[] skinTypes = SkinTypes;
		foreach (SkinType skinType in skinTypes)
		{
			if (skinType.GUID == GUID)
			{
				return skinType;
			}
		}
		return null;
	}

	public SkinPropertyTag GetSkinPropertyTagByGUID(ulong GUID)
	{
		SkinPropertyTag[] skinPropertyTags = SkinPropertyTags;
		foreach (SkinPropertyTag skinPropertyTag in skinPropertyTags)
		{
			if (skinPropertyTag.GUID == GUID)
			{
				return skinPropertyTag;
			}
		}
		return null;
	}

	public List<Skin> GetAllSkinsFromBase(ulong baseSkinGUID)
	{
		List<Skin> list = new List<Skin>();
		Skin[] allSkins = AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.GUID == baseSkinGUID)
			{
				list.Add(skin);
			}
			if (skin.ParentSkins == null)
			{
				continue;
			}
			UlongAndGuid[] parentSkins = skin.ParentSkins;
			for (int j = 0; j < parentSkins.Length; j++)
			{
				if (parentSkins[j] == baseSkinGUID)
				{
					list.Add(skin);
				}
			}
		}
		return list;
	}

	public ulong GetRandomSkinByType(ulong skinTypeGUID)
	{
		List<ulong> list = new List<ulong>();
		Skin[] allSkins = AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.SkinType == skinTypeGUID)
			{
				list.Add(skin.GUID);
			}
		}
		if (list.Count > 0)
		{
			return list[Random.Range(0, list.Count)];
		}
		return 0uL;
	}

	public List<Skin> GetSkinsByType(ulong skinTypeGUID)
	{
		List<Skin> list = new List<Skin>();
		Skin[] allSkins = AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.SkinType == skinTypeGUID)
			{
				list.Add(skin);
			}
		}
		return list;
	}

	public ulong GetRandomHighestLevelSkinOfTypeBySkill(ulong skinTypeGUID, ulong skillTagGUID, ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		int num = 0;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		ulong num2 = 0uL;
		Skin[] allSkins = AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.SkinType != skinTypeGUID)
			{
				continue;
			}
			SkinProperty property = skin.GetProperty(skillTagGUID);
			if (property != null)
			{
				dictionary.Add(skin.GUID, property.SkillLevelRequirement);
				if (num2 != 0L && property.SkillRequirement != num2)
				{
					Debug.LogWarning("Two different skills used for same skin, maybe unwanted");
				}
				num2 = property.SkillRequirement;
			}
		}
		int characterSkillLevel = SkillManager.Instance.GetCharacterSkillLevel(character, num2);
		foreach (KeyValuePair<ulong, int> item in dictionary)
		{
			if (characterSkillLevel >= item.Value)
			{
				num = Mathf.Max(num, item.Value);
			}
		}
		List<ulong> list = new List<ulong>();
		foreach (KeyValuePair<ulong, int> item2 in dictionary)
		{
			if (item2.Value == num)
			{
				list.Add(item2.Key);
			}
		}
		if (list.Count > 0)
		{
			return list[Random.Range(0, list.Count)];
		}
		return 0uL;
	}

	public ulong GetRandomKnownSkin(ulong skinTypeGUID, ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		List<ulong> list = new List<ulong>();
		foreach (ulong knownSkin in character.Data.KnownSkins)
		{
			if (GetSkinByGUID(knownSkin).SkinType == skinTypeGUID)
			{
				list.Add(knownSkin);
			}
		}
		if (list.Count > 0)
		{
			return list[Random.Range(0, list.Count)];
		}
		return 0uL;
	}

	public ulong GetFallbackSkinBySkillAndBaseSkin(ulong baseSkinGUID, ulong skinTagGUID, AssetCharacter characterAsset)
	{
		Skin skinByGUID = GetSkinByGUID(baseSkinGUID);
		if (skinByGUID == null)
		{
			return baseSkinGUID;
		}
		if (skinByGUID.ParentSkins == null)
		{
			return baseSkinGUID;
		}
		SkinProperty property = skinByGUID.GetProperty(skinTagGUID);
		if (property == null)
		{
			return baseSkinGUID;
		}
		if (SkillManager.Instance.GetCharacterSkillLevel(characterAsset, property.SkillRequirement) >= property.SkillLevelRequirement)
		{
			return baseSkinGUID;
		}
		if (skinByGUID.ParentSkins != null)
		{
			UlongAndGuid[] parentSkins = skinByGUID.ParentSkins;
			foreach (UlongAndGuid ulongAndGuid in parentSkins)
			{
				ulong fallbackSkinBySkillAndBaseSkin = GetFallbackSkinBySkillAndBaseSkin(ulongAndGuid, skinTagGUID, characterAsset);
				if (fallbackSkinBySkillAndBaseSkin != 0L)
				{
					return fallbackSkinBySkillAndBaseSkin;
				}
			}
		}
		return baseSkinGUID;
	}

	public Color GetLevelDifferenceColor(int difference)
	{
		for (int i = 0; i < LevelDifferences.Length; i++)
		{
			if (difference <= (int)LevelDifferences[i])
			{
				return LevelColors[i];
			}
		}
		return Color.white;
	}
}
