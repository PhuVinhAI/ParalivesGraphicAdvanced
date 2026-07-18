using Setting;
using TMPro;
using UnityEngine;

public class UpdateDirtyItemPictures : ParaSystemBase
{
	public override void Update()
	{
		foreach (ItemObjectPicture dirtyPicture in ItemManager.Instance.DirtyPictures)
		{
			if (dirtyPicture == null)
			{
				continue;
			}
			ItemMeshReference component = dirtyPicture.GetComponent<ItemMeshReference>();
			if (component == null)
			{
				continue;
			}
			Material material = component.MeshRenderer.material;
			if (!dirtyPicture.IsMaterialInitialized)
			{
				material = MaterialBuilder.Init().WithShaderType(ShaderType.Simple).WithColor(Color.white)
					.BuildNew();
				dirtyPicture.IsMaterialInitialized = true;
			}
			if (dirtyPicture.Item.Root.HighestSkillPortrait != 0L)
			{
				float num = 0f;
				AssetCharacter assetCharacter = null;
				foreach (AssetCharacter character in CharacterManager.Instance.Characters)
				{
					if (!character.IsDummy)
					{
						float totalExperience = SkillManager.Instance.GetOrCreateSkillsInSaveData(character, dirtyPicture.Item.Root.HighestSkillPortrait).TotalExperience;
						if (totalExperience > num)
						{
							num = totalExperience;
							assetCharacter = character;
						}
					}
				}
				TMP_Text componentInChildren = dirtyPicture.Item.Root.GetComponentInChildren<TMP_Text>();
				Skill skillByGUID = Settings.Get<Skills>().GetSkillByGUID(dirtyPicture.Item.Root.HighestSkillPortrait);
				if (componentInChildren != null && skillByGUID != null)
				{
					if (assetCharacter != null)
					{
						material.mainTexture = assetCharacter.ThumbnailTexture;
						componentInChildren.text = TranslationManager.Get("ItemPortrait_BestInTown", PersonalityManager.Instance.GetGenderFromPronouns(assetCharacter), "<size=150%>" + TranslationManager.Get("SkillName_" + skillByGUID?.DisplayName) + "</size>");
					}
					else
					{
						componentInChildren.text = "<size=150%>" + TranslationManager.Get("SkillName_" + skillByGUID?.DisplayName) + "</size>";
					}
				}
			}
			else if (dirtyPicture.HoveredPreviewPicture != 0L)
			{
				Texture2D texture = AssetManager.Instance.GetTexture(dirtyPicture.HoveredPreviewPicture);
				material.mainTexture = texture;
			}
			else
			{
				ItemObjectPictures itemObjectPictures = dirtyPicture.Item.Root.ItemPictures[dirtyPicture.Item.GUID];
				Texture2D texture2 = AssetManager.Instance.GetTexture(itemObjectPictures.AssetPicture);
				material.mainTexture = texture2;
			}
			component.MeshRenderer.material = material;
			ItemManager.Instance.DirtyFitPictures.AddUnique(dirtyPicture);
		}
		ItemManager.Instance.DirtyPictures.Clear();
	}
}
