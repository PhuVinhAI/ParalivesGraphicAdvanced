using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine;

public class ItemObjectMannequin : ItemObjectComponent
{
	[Tooltip("If list remains empty it will accept all tags except tag set to IgnoreOutfitType, tags here will ignore IgnoreOutfitType")]
	[SettingItemReference(typeof(CharacterCreatorTags), "Tags", true)]
	public List<UlongAndGuid> TagsToAccept = new List<UlongAndGuid>();

	public OutfitEquippingType OutfitEquippingType;

	public ulong CurrentOutfitGUID { get; set; }

	public MeshRenderer MeshRenderer { get; set; }

	public MeshFilter MeshFilter { get; set; }

	private void Start()
	{
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		MeshRenderer = gameObject.AddComponent<MeshRenderer>();
		MeshFilter = gameObject.AddComponent<MeshFilter>();
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectMannequin:");
		AppendPrimitiveList(yaml, TagsToAccept, "TagsToAccept", "TagToAccept", 1);
		if (OutfitEquippingType != OutfitEquippingType.EquipOutfit)
		{
			int outfitEquippingType = (int)OutfitEquippingType;
			yaml.AppendLine(" OutfitEquippingType:" + outfitEquippingType);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			if (text == " TagsToAccept")
			{
				PutPrimitiveList(lines, TagsToAccept, ref i, "  TagToAccept");
			}
			if (text == " OutfitEquippingType")
			{
				OutfitEquippingType = EnumService.Parse<OutfitEquippingType>(base.Value);
			}
		}
	}
}
