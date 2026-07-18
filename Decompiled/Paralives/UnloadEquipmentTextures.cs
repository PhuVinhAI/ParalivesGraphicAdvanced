using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UnloadEquipmentTextures : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.LiveMode)
		{
			return;
		}
		int num = 0;
		List<AssetCharacter> characters = CharacterManager.Instance.Characters;
		bool flag = false;
		foreach (AssetCharacter item in characters)
		{
			if (!item.IsDummy && item.IsVisualLoaded && item.Visual.Data.IsTextureDirty)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		int num2 = Time.frameCount % 1000;
		EquipmentItem[] equipmentItems = Settings.Get<Equipment>().EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem != null && equipmentItem.Textures != null && equipmentItem.GUID % 1000 == (ulong)num2)
			{
				EquipmentTexture[] textures = equipmentItem.Textures;
				foreach (EquipmentTexture equipmentTexture in textures)
				{
					num += UnloadTextureIfLoaded(equipmentTexture.TextureGUID);
					num += UnloadTextureIfLoaded(equipmentTexture.MaskTextureGUID);
				}
				num += UnloadTextureIfLoaded(equipmentItem.AlternateDeformationTextureMap);
			}
		}
	}

	private int UnloadTextureIfLoaded(ulong textureGUID)
	{
		if (textureGUID == 0L)
		{
			return 0;
		}
		AssetTexture assetOfType = AssetManager.Instance.GetAssetOfType<AssetTexture>(textureGUID);
		if (assetOfType == null)
		{
			return 0;
		}
		if (assetOfType.IsLoaded)
		{
			assetOfType.Unload();
			return 1;
		}
		return 0;
	}
}
