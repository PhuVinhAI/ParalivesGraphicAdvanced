using UnityEngine;

namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Skill
{
	public bool Enabled = true;

	public ulong GUID;

	[TranslatedText("SkillName_", "")]
	public string DisplayName;

	[TranslatedText("SkillDescription_", "DisplayName")]
	public ulong Description;

	[TranslatedText("SkillHowToImprove_", "DisplayName")]
	public ulong HowToImprove;

	[SettingItemReference(typeof(Skills), "AllSkills", true)]
	public ulong ParentKnowledgeSkill;

	public int MaxLevel = 20;

	[Header("Restrictions")]
	[SettingItemReference(typeof(CharacterRequirements), "AllCharacterRequirements", true)]
	public ulong RestrictedToRequirements;

	[Header("Skins")]
	public bool HasSkins;

	[VisibilityBasedOnBoolField("HasSkins", true)]
	public SkillSkinPack[] InitialSkinsPacks;

	[VisibilityBasedOnBoolField("HasSkins", true)]
	public SkillSkinPack[] ExtraInitialSkinsPacks;

	[VisibilityBasedOnBoolField("HasSkins", true)]
	[SettingItemReference(typeof(Skins), "SkinTypes", true)]
	public ulong LevelUpSkinTypes;

	[SettingItemReference(typeof(Skins), "SkinPropertyTags", true)]
	public ulong LevelUpSkinProperty;

	[VisibilityBasedOnBoolField("HasSkins", true)]
	public int SkinLevelDifference;

	public string TranslationKey => "SkillName_" + DisplayName;
}
