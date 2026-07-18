using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterHighlightZone : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		if (player.State != GameStates.CharacterCreator)
		{
			return;
		}
		HybridPlayer hybridPlayer = PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex);
		if (hybridPlayer.CharacterVisualInEdition.HighlightMaterial == null)
		{
			return;
		}
		AssetCharacter character = AssetManager.Instance.GetCharacter(hybridPlayer.CharacterVisualInEdition.CharacterGUID);
		if (character == null)
		{
			return;
		}
		CharacterModels characterModels = Settings.Get<CharacterModels>();
		CharacterCreatorTags characterCreatorTags = Settings.Get<CharacterCreatorTags>();
		CharacterHighlightZones characterHighlightZones = Settings.Get<CharacterHighlightZones>();
		ulong currentCharacterModelGUID = character.Data.CurrentCharacterModelGUID;
		CharacterModel modelByGUID = characterModels.GetModelByGUID(currentCharacterModelGUID);
		bool flag = false;
		ulong num = player.CharacterCreatorTags[0];
		HybridCamera hybridCamera = hybridPlayer.HybridCamera;
		CharacterCreatorCameraItem cameraSettingsByModelID = Settings.Get<CharacterCreatorCamera>().GetCameraSettingsByModelID(currentCharacterModelGUID);
		float num2 = (hybridCamera.CharacterCreatorCamera.CurrentDistance - cameraSettingsByModelID.CloseZoomDistance) / (cameraSettingsByModelID.FarZoomDistance - cameraSettingsByModelID.CloseZoomDistance);
		CharacterHighlightZoneColorDefinition colorZoneDefinition = characterHighlightZones.GetColorZoneDefinition(num, num2);
		if (colorZoneDefinition == null)
		{
			return;
		}
		if (player.CurrentRaycastCharacterVisual != null && modelByGUID.HighlightTextureMapGUID != 0L && !InputManager.Instance.IsPointerOverUI(player.PlayerIndex))
		{
			Material highlightMaterial = hybridPlayer.CharacterVisualInEdition.HighlightMaterial;
			Texture2D texture = AssetManager.Instance.GetTexture(modelByGUID.HighlightTextureMapGUID);
			Color pixel = texture.GetPixel((int)(player.CurrentCharacterUVCoords.x * (float)texture.width), (int)(player.CurrentCharacterUVCoords.y * (float)texture.height));
			float num3 = 0f;
			if (colorZoneDefinition.ColorMask.r > 0f)
			{
				num3 = pixel.r;
			}
			if (colorZoneDefinition.ColorMask.g > 0f)
			{
				num3 = pixel.g;
			}
			if (colorZoneDefinition.ColorMask.b > 0f)
			{
				num3 = pixel.b;
			}
			if (colorZoneDefinition.ColorMask.a > 0f)
			{
				num3 = pixel.a;
			}
			flag = highlightMaterial.GetColor("_ZoneColor") != colorZoneDefinition.ColorMask && highlightMaterial.GetFloat("_MaskValue") != num3;
			highlightMaterial.SetColor("_ZoneColor", colorZoneDefinition.ColorMask);
			highlightMaterial.SetFloat("_MaskValue", num3);
			highlightMaterial.SetColor("_HighlightColor", characterHighlightZones.HighlightColor);
			highlightMaterial.SetTexture("_CharacterTexture", hybridPlayer.CharacterVisualInEdition.TextureDictionary["_MainTex"]);
			LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(player.LimitedCharacterCreatorAccess);
			if (hybridPlayer.ButtonConfirm.Down)
			{
				bool flag2 = false;
				CharacterHighlightZone[] highlightZones = characterHighlightZones.HighlightZones;
				foreach (CharacterHighlightZone characterHighlightZone in highlightZones)
				{
					if (!characterHighlightZone.CharacterModels.Contains(currentCharacterModelGUID) || characterHighlightZone.CharacterCreatorMainTag != num)
					{
						continue;
					}
					if (limitedCreatorAccessByGUID != null)
					{
						bool flag3 = false;
						UlongAndGuid[] characterCreatorTags2 = characterHighlightZone.CharacterCreatorTags;
						foreach (UlongAndGuid ulongAndGuid in characterCreatorTags2)
						{
							if (flag3)
							{
								continue;
							}
							UlongAndGuid[] tags = limitedCreatorAccessByGUID.Tags;
							foreach (UlongAndGuid ulongAndGuid2 in tags)
							{
								ulong parent = characterCreatorTags.GetParent(ulongAndGuid, allowMainTag: false);
								if (!(ulongAndGuid != ulongAndGuid2) || !(parent != ulongAndGuid2))
								{
									flag3 = true;
								}
							}
						}
						if (!flag3)
						{
							continue;
						}
					}
					if (characterHighlightZone.ZoomRangeGUID != 0L)
					{
						ZoomRange zoomRangeByGUID = characterCreatorTags.GetZoomRangeByGUID(characterHighlightZone.ZoomRangeGUID);
						if (num2 > zoomRangeByGUID.MaxZoomLevel || num2 < zoomRangeByGUID.MinZoomLevel)
						{
							continue;
						}
					}
					if (!(Mathf.Abs(characterHighlightZone.MaskValue - num3) < characterHighlightZones.Precision))
					{
						continue;
					}
					flag2 = true;
					player.CharacterCreatorCurrentTagGUIDs = characterHighlightZone.CharacterCreatorTags.ToUlongArray();
					List<ulong> list = new List<ulong>();
					list.Add(characterHighlightZone.CharacterCreatorTags[0]);
					for (ulong parent2 = characterCreatorTags.GetParent(characterHighlightZone.CharacterCreatorTags[0]); parent2 != 0L; parent2 = characterCreatorTags.GetParent(parent2))
					{
						if (!list.Contains(parent2))
						{
							list.Add(parent2);
						}
					}
					list.Reverse();
					for (int l = list.Count; l < 4; l++)
					{
						list.Add(0uL);
					}
					player.CharacterCreatorTags = list.ToArray();
					ulong selectedCharacterGUID = player.GetSelectedCharacterGUID();
					AssetCharacterVisualData data = AssetManager.Instance.GetCharacter(selectedCharacterGUID).Visual.Data;
					data.IsMeshCompositionDirty = true;
					data.IsTextureDirty = true;
					data.IsAutoEquipedDirty = true;
					data.IsStandaloneItemsDirty = true;
					UI.Get<UICharacterCreator>(player.PlayerIndex).RefreshTagList();
					UI.Get<UICharacterCreator>(player.PlayerIndex).ScrollToTag(characterHighlightZone.CharacterCreatorTags[0]);
					Settings.Get<Audio>().CharacterCreator.AudioSelectHighlight.Play();
				}
				if (!flag2)
				{
					player.CharacterCreatorCurrentTagGUIDs = new ulong[0];
				}
			}
		}
		else
		{
			Material highlightMaterial2 = hybridPlayer.CharacterVisualInEdition.HighlightMaterial;
			flag = highlightMaterial2.GetColor("_ZoneColor") != Color.clear;
			highlightMaterial2.SetColor("_ZoneColor", Color.clear);
			highlightMaterial2.SetColor("_HighlightColor", Color.clear);
			highlightMaterial2.SetFloat("_MaskValue", 0f);
		}
		if (flag)
		{
			Settings.Get<Audio>().CharacterCreator.AudioHighlightZone.Play();
		}
	}
}
