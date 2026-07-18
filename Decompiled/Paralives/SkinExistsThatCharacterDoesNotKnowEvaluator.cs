using System.Collections.Generic;
using Setting;

public class SkinExistsThatCharacterDoesNotKnowEvaluator : ContextEvaluator
{
	public override bool Evaluate(ContextRequirement requirement, ContextData data)
	{
		if (requirement.ItemSkinType == 0L)
		{
			return false;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(data.CharacterGUID);
		if (character == null)
		{
			return false;
		}
		List<ulong> list = new List<ulong>();
		Skin[] allSkins = Settings.Get<Skins>().AllSkins;
		foreach (Skin skin in allSkins)
		{
			if (skin.IsVisibleInSkinSelectionMenu && skin.SkinType == requirement.ItemSkinType && !character.Data.KnownSkins.Contains(skin.GUID))
			{
				list.Add(skin.GUID);
			}
		}
		return list.Count > 0;
	}

	public override string GetControlPanelDisplayName(ContextRequirement requirement)
	{
		string text = "...";
		if (requirement.ItemSkinType != 0L)
		{
			SkinType skinTypeByGUID = Settings.Get<Skins>().GetSkinTypeByGUID(requirement.ItemSkinType);
			text = ((skinTypeByGUID != null) ? skinTypeByGUID.DisplayName : "NULL");
		}
		return "Skin exists of type [" + text + "] that character does not know";
	}
}
