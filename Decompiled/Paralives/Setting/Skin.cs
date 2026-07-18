using System;
using System.Collections.Generic;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Skin
{
	public ulong GUID;

	public string DisplayName;

	[SettingItemReference(typeof(Skins), "SkinTypes", true)]
	public ulong SkinType;

	public SkinProperty[] SkinProperties;

	[SettingItemReference(typeof(Skins), "AllSkins", true)]
	[Tooltip("If skins are set here, the SkinProperties of the parent skins (in order) will be used when not found in this specific skin.")]
	public UlongAndGuid[] ParentSkins;

	public bool IsVisibleInSkinSelectionMenu;

	[VisibilityBasedOnBoolField("IsVisibleInSkinSelectionMenu", true)]
	public ContextRequirement[] VisibilityRequirements;

	[InspectorColor("#6CBDBD")]
	[MainModOnly]
	public Action ActionDuplicate;

	public SkinProperty[] GetProperties()
	{
		if (ParentSkins == null)
		{
			return SkinProperties;
		}
		List<ulong> list = new List<ulong>();
		List<SkinProperty> list2 = new List<SkinProperty>();
		if (SkinProperties != null)
		{
			SkinProperty[] skinProperties = SkinProperties;
			foreach (SkinProperty skinProperty in skinProperties)
			{
				list2.Add(skinProperty);
				list.Add(skinProperty.Tag);
			}
		}
		UlongAndGuid[] parentSkins = ParentSkins;
		foreach (UlongAndGuid ulongAndGuid in parentSkins)
		{
			Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(ulongAndGuid);
			if (skinByGUID == null)
			{
				continue;
			}
			SkinProperty[] properties = skinByGUID.GetProperties();
			if (properties == null)
			{
				continue;
			}
			SkinProperty[] skinProperties = properties;
			foreach (SkinProperty skinProperty2 in skinProperties)
			{
				if (!list.Contains(skinProperty2.Tag))
				{
					list2.Add(skinProperty2);
				}
			}
		}
		return list2.ToArray();
	}

	public SkinProperty GetProperty(ulong skinPropertyTagGUID)
	{
		if (SkinProperties != null)
		{
			SkinProperty[] skinProperties = SkinProperties;
			foreach (SkinProperty skinProperty in skinProperties)
			{
				if (skinProperty.Tag == skinPropertyTagGUID)
				{
					return skinProperty;
				}
			}
		}
		if (ParentSkins != null)
		{
			UlongAndGuid[] parentSkins = ParentSkins;
			foreach (UlongAndGuid ulongAndGuid in parentSkins)
			{
				Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(ulongAndGuid);
				if (skinByGUID != null)
				{
					SkinProperty property = skinByGUID.GetProperty(skinPropertyTagGUID);
					if (property != null)
					{
						return property;
					}
				}
			}
		}
		return null;
	}

	public ContextRequirement[] GetVisibilityRequirements()
	{
		if (VisibilityRequirements != null && VisibilityRequirements.Length != 0)
		{
			return VisibilityRequirements;
		}
		if (ParentSkins != null)
		{
			UlongAndGuid[] parentSkins = ParentSkins;
			foreach (UlongAndGuid ulongAndGuid in parentSkins)
			{
				Skin skinByGUID = Settings.Get<Skins>().GetSkinByGUID(ulongAndGuid);
				if (skinByGUID != null)
				{
					ContextRequirement[] visibilityRequirements = skinByGUID.GetVisibilityRequirements();
					if (visibilityRequirements != null)
					{
						return visibilityRequirements;
					}
				}
			}
		}
		return null;
	}
}
