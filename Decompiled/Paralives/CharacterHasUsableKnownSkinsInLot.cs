using System.Collections.Generic;
using Setting;

public class CharacterHasUsableKnownSkinsInLot : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || requirement.ItemSkinType == 0L)
		{
			return false;
		}
		return ItemManager.Instance.GetUsableKnownSkins(character, requirement.ItemSkinType, returnRandomAndFirstOneOnly: true).Count > 0;
	}

	public override (bool, ulong) EvaluateSkin(ContextRequirement requirement, ContextData data)
	{
		AssetCharacter character = _assetManager.GetCharacter(data.CharacterGUID);
		if (character == null || requirement.ItemSkinType == 0L)
		{
			return (false, 0uL);
		}
		List<Skin> usableKnownSkins = ItemManager.Instance.GetUsableKnownSkins(character, requirement.ItemSkinType, returnRandomAndFirstOneOnly: true);
		return (usableKnownSkins.Count > 0, (usableKnownSkins.Count > 0) ? usableKnownSkins[0].GUID : 0);
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "...";
		if (requirement.ItemSkinType != 0L)
		{
			SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(requirement.ItemSkinType);
			text = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "NULL");
		}
		return "Character knows skin of type [" + text + "] usable in lot";
	}
}
