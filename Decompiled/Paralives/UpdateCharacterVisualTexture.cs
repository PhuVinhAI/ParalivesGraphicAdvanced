using System.Collections.Generic;
using System.Linq;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class UpdateCharacterVisualTexture : ParaSystemBase
{
	public override void Update()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			UpdateCharacterTexture(character);
		}
		foreach (AssetCharacter fakePhotoCharacter in CharacterManager.Instance.FakePhotoCharacters)
		{
			UpdateCharacterTexture(fakePhotoCharacter);
		}
	}

	private void UpdateCharacterTexture(AssetCharacter character)
	{
		if (!character.IsVisualLoaded)
		{
			return;
		}
		AssetCharacterVisualData data = character.Visual.Data;
		if (data != null)
		{
			if (data.IsStandaloneItemsDirty)
			{
				UpdateStandaloneMaterials(character);
			}
			if (data.IsTextureDirty)
			{
				UpdateSkin(character);
			}
		}
	}

	private void UpdateStandaloneMaterials(AssetCharacter character)
	{
		AssetCharacterVisualData data = character.Visual.Data;
		if (!data.IsStandaloneItemsDirty)
		{
			return;
		}
		CharacterModels characterModels = Settings.Get<CharacterModels>();
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		List<SaveDataCharacterEquipment> equipmentList = new List<SaveDataCharacterEquipment>(currentCharacterModel.CurrentEquipment);
		List<ulong> tagsToPrune = EquipmentManager.Instance.FindTagsToHide(character);
		EquipmentManager.Instance.PruneEquipmentList(character, ref equipmentList, tagsToPrune);
		data.NewStandaloneMaterials.Clear();
		foreach (SaveDataCharacterEquipment item in equipmentList)
		{
			EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID == null || !equipmentPieceByGUID.IsStandalone)
			{
				continue;
			}
			ulong currentCharacterModelGUID = character.Data.CurrentCharacterModelGUID;
			CharacterModel modelByGUID = characterModels.GetModelByGUID(currentCharacterModelGUID);
			List<SaveDataCharacterEquipment> currentEquipment = character.GetCurrentCharacterModel().CurrentEquipment;
			Color[] colors = SwatchManager.Instance.GetNullColors();
			foreach (SaveDataCharacterEquipment item2 in currentEquipment)
			{
				if (item2.EquipmentGUID == equipmentPieceByGUID.GUID)
				{
					colors = item2.Colors;
				}
			}
			Material material = MaterialBuilder.Init().WithShaderDefiner((equipmentPieceByGUID.StandaloneShader != null) ? equipmentPieceByGUID.StandaloneShader : modelByGUID.ShaderDefiner).WithColors(colors)
				.BuildNew();
			if (equipmentPieceByGUID.StandaloneShaderParameters != null)
			{
				MaterialCreationUtils.ApplyShaderParameters(ref material, equipmentPieceByGUID.StandaloneShaderParameters);
			}
			EquipmentTexture[] textures = equipmentPieceByGUID.Textures;
			foreach (EquipmentTexture equipmentTexture in textures)
			{
				Texture2D texture = AssetManager.Instance.GetTexture(equipmentTexture.TextureGUID);
				switch (equipmentTexture.TextureType)
				{
				case TextureType.Albedo:
					material.mainTexture = texture;
					break;
				case TextureType.Smoothness:
					material.SetTexture("_TextureSmoothness", texture);
					break;
				case TextureType.Normal:
					material.SetTexture("_TextureNormal", texture);
					break;
				}
			}
			data.NewStandaloneMaterials.Add(material);
		}
		data.IsStandaloneItemsDirty = false;
	}

	private void UpdateSkin(AssetCharacter character)
	{
		CharacterCreatorTags tagSettings = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements requirementSettings = Settings.Get<CharacterRequirements>();
		EquipmentManager instance = EquipmentManager.Instance;
		AssetCharacterVisualData data = character.Visual.Data;
		if (data.TextureRenderQueueIDs.Count == 0)
		{
			data.TextureStatus = CharacterVisualComponentUpdateStatus.Waiting;
			List<SkinLayer> list = new List<SkinLayer>();
			List<ulong> list2 = instance.FindTagsToHide(character);
			SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
			if (currentCharacterModel == null)
			{
				return;
			}
			List<SaveDataCharacterEquipment> equipmentList = new List<SaveDataCharacterEquipment>(currentCharacterModel.CurrentEquipment);
			if (list2.Count > 0)
			{
				instance.PruneEquipmentList(character, ref equipmentList, list2, PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.CharacterCreator);
			}
			List<ulong> list3 = new List<ulong>();
			foreach (SaveDataCharacterEquipment item in equipmentList)
			{
				EquipmentItem equipmentByGUID = Settings.Get<Equipment>().GetEquipmentByGUID(item.EquipmentGUID);
				if (equipmentByGUID == null || equipmentByGUID.Meshes == null || equipmentByGUID.Meshes.Length == 0)
				{
					continue;
				}
				EquipmentMesh[] meshes = equipmentByGUID.Meshes;
				foreach (EquipmentMesh equipmentMesh in meshes)
				{
					if (equipmentMesh.MeshSlotGUIDs != null && equipmentMesh.MeshSlotGUIDs.Length != 0)
					{
						list3.AddRange(equipmentMesh.MeshSlotGUIDs.GetEnumerable());
					}
				}
			}
			equipmentList.AddRange(data.AutoEquipedEquipments);
			foreach (SaveDataCharacterEquipment item2 in equipmentList)
			{
				EquipmentItem equipmentPieceByGUID = instance.GetEquipmentPieceByGUID(item2.EquipmentGUID);
				if (equipmentPieceByGUID != null && !equipmentPieceByGUID.IsStandalone && (equipmentPieceByGUID.Tags == null || instance.ProcessCharacterRequirement(character.GUID, equipmentPieceByGUID, tagSettings, requirementSettings)))
				{
					EquipTextures(item2, list, character, list3);
				}
			}
			if (data.DebugTexture != null)
			{
				list.Add(new SkinLayer
				{
					DebugTexture = data.DebugTexture,
					ZOrder = 0f,
					Colors = new Color[1] { Color.white },
					Position = float2.zero,
					ShaderType = ShaderType.Simple,
					Scale = new float2(0.5f, 1f)
				});
				data.DebugTexture = null;
			}
			IEnumerable<IGrouping<TextureType, SkinLayer>> enumerable = from l in list
				group l by l.TextureType;
			data.TextureRenderQueueIDs.Clear();
			{
				foreach (IGrouping<TextureType, SkinLayer> item3 in enumerable)
				{
					switch (item3.Key)
					{
					case TextureType.Albedo:
						data.TextureRenderQueueIDs.Add("_MainTex", SkinLayeringManager.Instance.RequestSkinRender(item3.ToArray()));
						break;
					case TextureType.Smoothness:
						data.TextureRenderQueueIDs.Add("_TextureSmoothness", SkinLayeringManager.Instance.RequestSkinRender(item3.ToArray()));
						break;
					case TextureType.Normal:
						data.TextureRenderQueueIDs.Add("_TextureNormal", SkinLayeringManager.Instance.RequestSkinRender(item3.ToArray()));
						break;
					}
				}
				return;
			}
		}
		SkinLayeringManager instance2 = SkinLayeringManager.Instance;
		bool flag = true;
		foreach (KeyValuePair<string, int> textureRenderQueueID in data.TextureRenderQueueIDs)
		{
			flag &= instance2.IsSkinRenderReady(textureRenderQueueID.Value);
		}
		if (!flag)
		{
			return;
		}
		foreach (KeyValuePair<string, int> textureRenderQueueID2 in data.TextureRenderQueueIDs)
		{
			if (data.NewTextures.ContainsKey(textureRenderQueueID2.Key))
			{
				data.NewTextures[textureRenderQueueID2.Key] = instance2.GetSkinRenderResult(textureRenderQueueID2.Value);
			}
			else
			{
				data.NewTextures.Add(textureRenderQueueID2.Key, instance2.GetSkinRenderResult(textureRenderQueueID2.Value));
			}
		}
		data.TextureStatus = CharacterVisualComponentUpdateStatus.Completed;
		data.IsTextureDirty = false;
	}

	private void EquipTextures(SaveDataCharacterEquipment equipment, List<SkinLayer> layers, AssetCharacter character, List<ulong> slotBasedVisibilitySlots)
	{
		AssetCharacterVisualData data = character.Visual.Data;
		ulong equipmentGUID = equipment.EquipmentGUID;
		EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(equipmentGUID);
		if (equipmentPieceByGUID == null || equipmentPieceByGUID.Textures == null)
		{
			return;
		}
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(equipmentPieceByGUID.CharacterModelGUID);
		if (modelByGUID == null)
		{
			data.TextureStatus = CharacterVisualComponentUpdateStatus.Completed;
			data.IsTextureDirty = false;
			return;
		}
		bool flag = false;
		if (equipmentPieceByGUID.Meshes != null && equipmentPieceByGUID.Meshes.Length != 0)
		{
			flag = true;
			EquipmentMesh[] meshes = equipmentPieceByGUID.Meshes;
			foreach (EquipmentMesh equipmentMesh in meshes)
			{
				if (flag && !equipmentMesh.HideBecauseOfSlotBasedVisibility(slotBasedVisibilitySlots))
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			return;
		}
		for (int j = 0; j < equipmentPieceByGUID.Textures.Length; j++)
		{
			EquipmentTexture equipmentTexture = equipmentPieceByGUID.Textures[j];
			if (equipmentTexture.Side != BodySides.Unspecified && equipment.Side != BodySides.Unspecified && equipment.Side != equipmentTexture.Side)
			{
				continue;
			}
			Vector2 vector = new Vector2(0.5f, 1f);
			Vector2 vector2 = Vector2.zero;
			float rotation = 0f;
			bool flag2 = true;
			if (equipmentTexture.TextureCondition != 0L)
			{
				EquipmentTextureCondition textureConditionByGUID = Settings.Get<Equipment>().GetTextureConditionByGUID(equipmentTexture.TextureCondition);
				DeformationSlider deformationSliderByGUID = Settings.Get<DeformationSliders>().GetDeformationSliderByGUID(textureConditionByGUID.Deformation);
				flag2 = ((deformationSliderByGUID.OnlyApplyIfDeformationIsActive == 0L || CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, deformationSliderByGUID.OnlyApplyIfDeformationIsActive) == 1f) ? (CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, textureConditionByGUID.Deformation) >= textureConditionByGUID.Value == equipmentTexture.MustMeetCondition) : (!equipmentTexture.MustMeetCondition));
			}
			if (!flag2)
			{
				continue;
			}
			List<Color> list = new List<Color>();
			int num = -1;
			if (equipmentTexture.UseSpecificSwatchColorIndex)
			{
				num = equipmentTexture.SpecificSwatchColorIndexToUse;
			}
			if (equipmentTexture.GlobalColor != 0L)
			{
				ulong num2 = equipmentTexture.GlobalColor;
				CharacterCreatorTag tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(equipmentTexture.GlobalColor);
				if (tagByGUID == null)
				{
					continue;
				}
				bool flag3 = false;
				do
				{
					if (tagByGUID.CanBeAutomaticallyRecoloredByTag != 0L)
					{
						flag3 = GlobalColorManager.Instance.GetGlobalRecoloringStatus(data, num2);
						if (flag3)
						{
							num2 = tagByGUID.CanBeAutomaticallyRecoloredByTag;
							tagByGUID = Settings.Get<CharacterCreatorTags>().GetTagByGUID(num2);
						}
					}
					else
					{
						flag3 = false;
					}
				}
				while (flag3);
				Color[] globalOrOverridenColors = GlobalColorManager.Instance.GetGlobalOrOverridenColors(character, num2, equipmentTexture.Side);
				for (int k = 0; k < globalOrOverridenColors.Length; k++)
				{
					if (num == -1 || k == num)
					{
						list.Add(globalOrOverridenColors[k]);
					}
				}
			}
			else if (equipment.Colors != null && equipmentTexture.SpecificSwatchColorIndexToUse >= 0 && equipmentTexture.SpecificSwatchColorIndexToUse < equipment.Colors.Length)
			{
				for (int l = 0; l < equipment.Colors.Length; l++)
				{
					if (num == -1 || l == num)
					{
						list.Add(equipment.Colors[l]);
					}
				}
			}
			else
			{
				list.Add(equipmentTexture.Color);
			}
			float num3 = (equipmentPieceByGUID.CanChangeOpacity ? (equipment.Opacity * equipmentPieceByGUID.OpacityAttenuationRatio) : 1f);
			for (int m = 0; m < list.Count; m++)
			{
				list[m] = new Color(list[m].r, list[m].g, list[m].b, num3);
			}
			ulong num4 = 0uL;
			num4 = ((!equipment.UsesAlternateZOrder || !equipmentTexture.HasAlternateZOrder) ? equipmentTexture.ZOrderLayer : equipmentTexture.AlternateZOrder);
			ZOrderLayer zOrderLayerByGUID = Settings.Get<Equipment>().GetZOrderLayerByGUID(num4);
			float zOrder = 0f;
			if (zOrderLayerByGUID != null)
			{
				zOrder = zOrderLayerByGUID.ZOrder;
			}
			else
			{
				Debug.LogError($"ERROR: Equipment {equipmentPieceByGUID.DisplayName} refers to a null ZOrder with the guid {num4}");
			}
			ulong patternTexture = 0uL;
			Vector2 patternTiling = Vector2.one;
			if (equipment.PatternGUID != 0L)
			{
				PatternItem patternByGUID = Settings.Get<Patterns>().GetPatternByGUID(equipment.PatternGUID);
				patternTexture = patternByGUID.TextureGUID;
				patternTiling = patternByGUID.PatternTiling;
			}
			if (equipmentTexture.MaskTextureGUID == 0L && list.Count > 0 && (equipmentTexture.ShaderType == ShaderType.Simple || equipmentTexture.ShaderType == ShaderType.GrayMask || equipmentTexture.ShaderType == ShaderType.NonRecolorable))
			{
				list = list.GetRange(0, 1);
			}
			AssetTexture assetOfType = AssetManager.Instance.GetAssetOfType<AssetTexture>(equipmentTexture.TextureGUID);
			if (assetOfType == null)
			{
				if (Application.isEditor)
				{
					Debug.Log("Error with the textures of " + equipmentPieceByGUID.DisplayName);
				}
				continue;
			}
			if (equipmentPieceByGUID.IsDecal)
			{
				Texture2D texture = assetOfType.Texture;
				int2 referenceTextureSize = modelByGUID.ReferenceTextureSize;
				vector = new Vector2((float)texture.width / (float)referenceTextureSize.x * 0.5f, (float)texture.height / (float)referenceTextureSize.y) * equipment.RealScale;
				if (equipment.Flip.x)
				{
					vector.x *= -1f;
				}
				if (equipment.Flip.y)
				{
					vector.y *= -1f;
				}
				vector2 = new Vector2(-0.25f, -0.5f) + new Vector2(equipment.Position.x / (float)referenceTextureSize.x * 0.5f, equipment.Position.y / (float)referenceTextureSize.y);
				rotation = equipment.Rotation;
			}
			if (assetOfType.IsCropped && !equipmentPieceByGUID.IsDecal)
			{
				float num5 = assetOfType.OriginalHeight;
				float num6 = assetOfType.OriginalWidth;
				int num7 = assetOfType.CropMaxY - assetOfType.CropMinY;
				int num8 = assetOfType.CropMaxX - assetOfType.CropMinX;
				int num9 = num8 / 2 + assetOfType.CropMinX;
				int num10 = num7 / 2 + assetOfType.CropMinY;
				float x = ((float)num9 - num6 / 2f) / num6 * 0.5f;
				float y = ((float)num10 - num5 / 2f) / num5;
				vector = Vector2.Scale(vector, new Vector2((float)num8 / num6, (float)num7 / num5));
				vector2 += new Vector2(x, y);
			}
			if (equipmentTexture.MaskTextureGUID != 0L && AssetManager.Instance.GetAsset(equipmentTexture.MaskTextureGUID) is AssetTexture { IsLoaded: var isLoaded, Texture: var texture2 } && !isLoaded && texture2 != null && (assetOfType.Texture.width != texture2.width || assetOfType.Texture.height != texture2.height) && Application.isEditor)
			{
				Debug.LogWarning(equipmentPieceByGUID.DisplayName + " equipment has a Texture and MaskTexture of different sizes. Some colors might display incorrectly. Make sure that both textures have the same size. Both textures have IsCropped at true, make sure the mask has the same pixels as the texture.");
			}
			layers.Add(new SkinLayer
			{
				ZOrder = zOrder,
				Colors = list.ToArray(),
				Texture = assetOfType.Texture,
				TextureType = equipmentTexture.TextureType,
				Position = vector2,
				Scale = vector,
				Rotation = rotation,
				ShaderType = equipmentTexture.ShaderType,
				MaskTexture = equipmentTexture.MaskTextureGUID,
				PatternTexture = patternTexture,
				PatternTiling = patternTiling,
				Opacity = num3
			});
		}
	}
}
