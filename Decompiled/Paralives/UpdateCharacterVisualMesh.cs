using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterVisualMesh : ParaSystemBase
{
	public override void Update()
	{
		foreach (AssetCharacter character in CharacterManager.Instance.Characters)
		{
			UpdateCharacterMesh(character);
		}
		foreach (AssetCharacter fakePhotoCharacter in CharacterManager.Instance.FakePhotoCharacters)
		{
			UpdateCharacterMesh(fakePhotoCharacter);
		}
	}

	private void UpdateCharacterMesh(AssetCharacter character)
	{
		if (!character.IsVisualLoaded)
		{
			return;
		}
		AssetCharacterVisualData data = character.Visual.Data;
		if (data == null)
		{
			return;
		}
		EquipmentManager instance = EquipmentManager.Instance;
		SaveDataCharacterModel currentCharacterModel = character.GetCurrentCharacterModel();
		if (currentCharacterModel == null)
		{
			return;
		}
		List<SaveDataCharacterEquipment> equipmentList = new List<SaveDataCharacterEquipment>(currentCharacterModel.CurrentEquipment);
		List<ulong> list = new List<ulong>();
		List<ulong> tagsToPrune = instance.FindTagsToHide(character);
		if (data.IsStandaloneItemsDirty || data.IsAutoEquipedDirty || data.IsMeshCompositionDirty)
		{
			instance.PruneEquipmentList(character, ref equipmentList, tagsToPrune, PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.CharacterCreator);
		}
		if (!data.IsAutoEquipedDirty && !data.IsMeshCompositionDirty)
		{
			return;
		}
		data.IsAutoEquipedDirty = !data.ForMannequin;
		foreach (SaveDataCharacterEquipment item in equipmentList)
		{
			EquipmentItem equipmentByGUID = Settings.Get<Equipment>().GetEquipmentByGUID(item.EquipmentGUID);
			if (equipmentByGUID == null || equipmentByGUID.IsStandalone || equipmentByGUID.Meshes == null || equipmentByGUID.Meshes.Length == 0)
			{
				continue;
			}
			EquipmentMesh[] meshes = equipmentByGUID.Meshes;
			foreach (EquipmentMesh equipmentMesh in meshes)
			{
				if (equipmentMesh.MeshSlotGUIDs != null && equipmentMesh.MeshSlotGUIDs.Length != 0)
				{
					list.AddRange(equipmentMesh.MeshSlotGUIDs.GetEnumerable());
				}
			}
		}
		if (data.IsAutoEquipedDirty)
		{
			UpdateAutoEquippedEquipments(character, equipmentList, list);
		}
		if (data.IsStandaloneItemsDirty || data.IsAutoEquipedDirty || data.IsMeshCompositionDirty)
		{
			UpdateAudioEquipment(character);
		}
		if (data.IsMeshCompositionDirty)
		{
			UpdateMesh(character, equipmentList, list);
		}
	}

	private void UpdateAutoEquippedEquipments(AssetCharacter character, List<SaveDataCharacterEquipment> equipmentToShow, List<ulong> slotBasedVisibilitySlots)
	{
		EquipmentManager instance = EquipmentManager.Instance;
		_ = character.Visual;
		AssetCharacterVisualData data = character.Visual.Data;
		List<ulong> list = new List<ulong>();
		List<(ulong, BodySides)> list2 = new List<(ulong, BodySides)>();
		foreach (SaveDataCharacterEquipment item in equipmentToShow)
		{
			EquipmentItem equipmentPieceByGUID = instance.GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID != null && equipmentPieceByGUID.Tags != null)
			{
				UlongAndGuid[] tags = equipmentPieceByGUID.Tags;
				foreach (UlongAndGuid ulongAndGuid in tags)
				{
					if (!list.Contains(ulongAndGuid))
					{
						list.Add(ulongAndGuid);
					}
				}
			}
			AddFilledSlot(list2, equipmentPieceByGUID, item, slotBasedVisibilitySlots);
		}
		data.AutoEquipedEquipments.Clear();
		Equipment equipment = Settings.Get<Equipment>();
		CharacterCreatorTags tagSettings = Settings.Get<CharacterCreatorTags>();
		CharacterRequirements requirementSettings = Settings.Get<CharacterRequirements>();
		Dictionary<ulong, List<ulong>> dictionary = new Dictionary<ulong, List<ulong>>();
		EquipmentItem[] equipmentItems = equipment.EquipmentItems;
		foreach (EquipmentItem equipmentItem in equipmentItems)
		{
			if (equipmentItem.CharacterModelGUID != character.Data.CurrentCharacterModelGUID || (equipmentItem.AutoEquipHasAdditionalRequirements && !instance.ProcessRequirementForAutoEquipItems(character.GUID, equipmentItem, tagSettings, requirementSettings)) || IsEquipmentInCurrentEquipments(equipmentItem.GUID))
			{
				continue;
			}
			if (equipmentItem.AutoEquipWhenSlotIsEmpty != 0)
			{
				Dictionary<BodySides, bool> occupiedBodySides = equipmentItem.GetOccupiedBodySides();
				foreach (var item2 in list2)
				{
					if (item2.Item1 == equipmentItem.AutoEquipWhenSlotIsEmpty && occupiedBodySides.ContainsKey(item2.Item2))
					{
						occupiedBodySides[item2.Item2] = true;
					}
				}
				foreach (KeyValuePair<BodySides, bool> item3 in occupiedBodySides)
				{
					if (!item3.Value)
					{
						data.AutoEquipedEquipments.Add(new SaveDataCharacterEquipment
						{
							EquipmentGUID = equipmentItem.GUID,
							Side = item3.Key
						});
					}
				}
			}
			float num = EvaluateAutoEquipBasedOnSlider(character, equipmentItem);
			if (num != 0f && !list.Contains(equipmentItem.GUID))
			{
				data.AutoEquipedEquipments.Add(new SaveDataCharacterEquipment
				{
					EquipmentGUID = equipmentItem.GUID,
					Side = BodySides.Unspecified,
					Opacity = num
				});
			}
			if (equipmentItem.AutoEquipIfTagIsEmpty == 0L || list.Contains(equipmentItem.AutoEquipIfTagIsEmpty))
			{
				continue;
			}
			if (equipmentItem.AutoEquipRandomlyIfEmptyTag)
			{
				if (!character.IsDummy)
				{
					if (dictionary.ContainsKey(equipmentItem.AutoEquipIfTagIsEmpty))
					{
						dictionary[equipmentItem.AutoEquipIfTagIsEmpty].Add(equipmentItem.GUID);
						continue;
					}
					dictionary.Add(equipmentItem.AutoEquipIfTagIsEmpty, new List<ulong> { equipmentItem.GUID });
				}
			}
			else
			{
				EquipmentManager.Instance.EquipOrUnequipEquipment(character, equipmentItem.GUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
			}
		}
		foreach (ulong key in dictionary.Keys)
		{
			List<ulong> list3 = dictionary[key];
			UnityEngine.Random.InitState((int)character.GUID);
			int index = UnityEngine.Random.Range(0, list3.Count);
			UnityEngine.Random.InitState((int)DateTime.Now.Ticks);
			ulong equipmentGUID = list3[index];
			EquipmentManager.Instance.EquipOrUnequipEquipment(character, equipmentGUID, toEquip: true, BodySides.Unspecified, 0uL, null, 0uL, -1, 0uL, 0uL, null, 0uL);
		}
		data.IsAutoEquipedDirty = false;
		bool IsEquipmentInCurrentEquipments(ulong num2)
		{
			foreach (SaveDataCharacterEquipment item4 in equipmentToShow)
			{
				if (item4.EquipmentGUID == num2)
				{
					return true;
				}
			}
			return false;
		}
	}

	public float EvaluateAutoEquipBasedOnSlider(AssetCharacter character, EquipmentItem equipment)
	{
		float num = 1f;
		bool flag = false;
		if (equipment.AutoEquipBasedOnSliderGroups == null || equipment.AutoEquipBasedOnSliderGroups.Length == 0)
		{
			return 0f;
		}
		AutoEquipSliderLogicGroup[] autoEquipBasedOnSliderGroups = equipment.AutoEquipBasedOnSliderGroups;
		foreach (AutoEquipSliderLogicGroup autoEquipSliderLogicGroup in autoEquipBasedOnSliderGroups)
		{
			bool flag2 = true;
			if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length != 0)
			{
				AutoEquipSliderLogic[] autoEquipBasedOnSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnSlider;
				foreach (AutoEquipSliderLogic autoEquipSliderLogic in autoEquipBasedOnSlider)
				{
					float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, autoEquipSliderLogic.Slider);
					float sliderThreshold = autoEquipSliderLogic.SliderThreshold;
					characterSliderValue = (float)Mathf.RoundToInt(characterSliderValue * 1000f) / 1000f;
					sliderThreshold = (float)Mathf.RoundToInt(sliderThreshold * 1000f) / 1000f;
					flag2 &= ComparaisonService.Compare(autoEquipSliderLogic.SliderThresholdOperation, characterSliderValue, sliderThreshold);
					if (!flag2)
					{
						break;
					}
				}
			}
			if (flag2 && autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length != 0)
			{
				AutoEquipSliderDeltaLogic[] autoEquipBasedOnDeltaSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider;
				foreach (AutoEquipSliderDeltaLogic autoEquipSliderDeltaLogic in autoEquipBasedOnDeltaSlider)
				{
					float characterSliderValue2 = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, autoEquipSliderDeltaLogic.Slider1);
					float value = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, autoEquipSliderDeltaLogic.Slider2) - characterSliderValue2;
					flag2 &= ComparaisonService.Compare(autoEquipSliderDeltaLogic.SliderThresholdOperation, value, autoEquipSliderDeltaLogic.SliderDeltaThreshold);
					if (!flag2)
					{
						break;
					}
				}
			}
			if (!flag2)
			{
				continue;
			}
			flag = true;
			float num2 = 1f;
			if (autoEquipSliderLogicGroup.AutoEquipBasedOnSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnSlider.Length != 0)
			{
				AutoEquipSliderLogic[] autoEquipBasedOnSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnSlider;
				foreach (AutoEquipSliderLogic autoEquipSliderLogic2 in autoEquipBasedOnSlider)
				{
					if (autoEquipSliderLogic2.FadeRange != 0f)
					{
						float num3 = 0f;
						float sliderThreshold2 = autoEquipSliderLogic2.SliderThreshold;
						float num4 = Mathf.Clamp(Mathf.Abs(MathExtensions.GetRatio(max: (autoEquipSliderLogic2.SliderThresholdOperation != ComparaisonOperator.LessOrEqualThan && autoEquipSliderLogic2.SliderThresholdOperation != ComparaisonOperator.LessThan) ? (sliderThreshold2 + autoEquipSliderLogic2.FadeRange) : (sliderThreshold2 - autoEquipSliderLogic2.FadeRange), value: CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, autoEquipSliderLogic2.Slider), min: sliderThreshold2)), 0f, 1f);
						if (num4 < num2)
						{
							num2 = num4;
						}
					}
				}
			}
			if (autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider != null && autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider.Length != 0)
			{
				AutoEquipSliderDeltaLogic[] autoEquipBasedOnDeltaSlider = autoEquipSliderLogicGroup.AutoEquipBasedOnDeltaSlider;
				foreach (AutoEquipSliderDeltaLogic autoEquipSliderDeltaLogic2 in autoEquipBasedOnDeltaSlider)
				{
					if (autoEquipSliderDeltaLogic2.FadeRange != 0f)
					{
						float num5 = 0f;
						float sliderDeltaThreshold = autoEquipSliderDeltaLogic2.SliderDeltaThreshold;
						num5 = ((autoEquipSliderDeltaLogic2.SliderThresholdOperation != ComparaisonOperator.LessOrEqualThan && autoEquipSliderDeltaLogic2.SliderThresholdOperation != ComparaisonOperator.LessThan) ? (sliderDeltaThreshold + autoEquipSliderDeltaLogic2.FadeRange) : (sliderDeltaThreshold - autoEquipSliderDeltaLogic2.FadeRange));
						float characterSliderValue3 = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, autoEquipSliderDeltaLogic2.Slider1);
						float num6 = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, autoEquipSliderDeltaLogic2.Slider2) - characterSliderValue3;
						if (autoEquipSliderDeltaLogic2.SliderThresholdOperation == ComparaisonOperator.InAbsoluteRange)
						{
							num6 = Mathf.Abs(num6);
						}
						float num7 = Mathf.Clamp(Mathf.Abs(num6.GetRatio(sliderDeltaThreshold, num5)), 0f, 1f);
						if (num7 < num2)
						{
							num2 = num7;
						}
					}
				}
			}
			if (num2 < num)
			{
				num = num2;
			}
		}
		if (flag)
		{
			return num;
		}
		return 0f;
	}

	private void UpdateMesh(AssetCharacter character, List<SaveDataCharacterEquipment> equipmentToShow, List<ulong> slotBasedVisibilitySlots)
	{
		AssetCharacterVisualData data = character.Visual.Data;
		CharacterModel modelByGUID = Settings.Get<CharacterModels>().GetModelByGUID(character.Data.CurrentCharacterModelGUID);
		if (modelByGUID == null)
		{
			data.MeshStatus = CharacterVisualComponentUpdateStatus.Completed;
			data.IsMeshCompositionDirty = false;
			return;
		}
		data.MeshStatus = CharacterVisualComponentUpdateStatus.Waiting;
		if (!modelByGUID.DeformationsAddedToList)
		{
			return;
		}
		ulong assetRigGUID = modelByGUID.AssetRigGUID;
		AssetRig assetRig = (AssetRig)AssetManager.Instance.GetAsset(assetRigGUID);
		bool flag = assetRig != null;
		if (flag && assetRig.IsLoading)
		{
			return;
		}
		EquipmentManager instance = EquipmentManager.Instance;
		Settings.Get<CharacterCreatorTags>();
		Settings.Get<CharacterRequirements>();
		List<(ulong GUID, EquipmentMesh EquipmentMesh)> equipmentMeshes = new List<(ulong, EquipmentMesh)>();
		List<ulong> list = new List<ulong>();
		bool hasMeshesThatAreStillLoading = false;
		foreach (SaveDataCharacterEquipment item in equipmentToShow)
		{
			EquipmentItem equipmentPieceByGUID = instance.GetEquipmentPieceByGUID(item.EquipmentGUID);
			if (equipmentPieceByGUID != null)
			{
				if (!equipmentPieceByGUID.IsStandalone)
				{
					AddEquipmentMesh(equipmentMeshes, item, ref hasMeshesThatAreStillLoading);
				}
				else
				{
					list.Add(equipmentPieceByGUID.Meshes[0].MeshGUID);
				}
			}
		}
		foreach (SaveDataCharacterEquipment autoEquipedEquipment in data.AutoEquipedEquipments)
		{
			EquipmentItem equipmentPieceByGUID2 = instance.GetEquipmentPieceByGUID(autoEquipedEquipment.EquipmentGUID);
			if (equipmentPieceByGUID2 != null && !equipmentPieceByGUID2.IsStandalone)
			{
				AddEquipmentMesh(equipmentMeshes, autoEquipedEquipment, ref hasMeshesThatAreStillLoading);
			}
		}
		if (hasMeshesThatAreStillLoading)
		{
			return;
		}
		for (int i = 0; i < equipmentMeshes.Count; i++)
		{
			(ulong, EquipmentMesh) tuple = equipmentMeshes[i];
			if (tuple.Item2 != null && tuple.Item2.HideBecauseOfSlotBasedVisibility(slotBasedVisibilitySlots))
			{
				equipmentMeshes.RemoveAt(i);
				i--;
			}
		}
		EquipmentConflict[] equipmentConflictProcessing = Settings.Get<Equipment>().EquipmentConflictProcessing;
		foreach (EquipmentConflict equipmentConflict in equipmentConflictProcessing)
		{
			EnumAndGuid<BodySides>[] sidesToConsider = equipmentConflict.SidesToConsider;
			foreach (EnumAndGuid<BodySides> enumAndGuid in sidesToConsider)
			{
				bool flag2 = false;
				ulong num = 0uL;
				UlongAndGuid[] slotsProcessingOrder = equipmentConflict.SlotsProcessingOrder;
				foreach (UlongAndGuid ulongAndGuid in slotsProcessingOrder)
				{
					GetConflictingPieces(ulongAndGuid, enumAndGuid, out var hasConflict, out var winnerGUID, out var _);
					if (!hasConflict)
					{
						continue;
					}
					if (!flag2)
					{
						flag2 = true;
						num = winnerGUID;
					}
					for (int m = 0; m < equipmentMeshes.Count; m++)
					{
						(ulong, EquipmentMesh) tuple2 = equipmentMeshes[m];
						if (tuple2.Item2.Side == enumAndGuid && tuple2.Item2.MeshSlotGUIDs != null && tuple2.Item2.MeshSlotGUIDs.Contains(ulongAndGuid) && tuple2.Item1 != num)
						{
							equipmentMeshes.RemoveAt(m);
							m--;
						}
					}
				}
			}
		}
		List<BoneWeight> list2 = new List<BoneWeight>();
		if (flag)
		{
			foreach (var item2 in equipmentMeshes)
			{
				AssetMesh assetMesh = RemapBoneWeights(assetRig, item2.EquipmentMesh);
				list2.AddRange(assetMesh.Mesh.boneWeights);
			}
		}
		CombineInstance[] array = new CombineInstance[equipmentMeshes.Count];
		for (int n = 0; n < equipmentMeshes.Count; n++)
		{
			AssetMesh assetMesh2 = (AssetMesh)AssetManager.Instance.GetAsset(equipmentMeshes[n].EquipmentMesh.MeshGUID);
			array[n].mesh = assetMesh2.Mesh;
			array[n].transform = Matrix4x4.identity;
		}
		Mesh mesh = new Mesh();
		mesh.name = "CharacterCombined";
		mesh.CombineMeshes(array);
		if (flag)
		{
			mesh.bindposes = assetRig.BindPoses;
			mesh.boneWeights = list2.ToArray();
		}
		List<Mesh> list3 = new List<Mesh> { mesh };
		foreach (ulong item3 in list)
		{
			list3.Add(AssetManager.Instance.GetMesh(item3));
		}
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(character.GUID);
		List<Vector2> locatorUVs = FillLocatorData(modelByGUID, loadedCharacterVisual);
		(List<Mesh>, List<Vector3>) tuple3 = ApplyDeformations(character, modelByGUID, list3, mesh, locatorUVs);
		UpdateLocatorData(tuple3.Item2, modelByGUID, loadedCharacterVisual);
		CharacterVisual characterCreatorVisual = CharacterManager.Instance.GetCharacterCreatorVisual(character.GUID);
		if (characterCreatorVisual != null)
		{
			FillLocatorData(modelByGUID, characterCreatorVisual);
			UpdateLocatorData(tuple3.Item2, modelByGUID, characterCreatorVisual);
		}
		data.NewMeshes = tuple3.Item1;
		data.MeshStatus = CharacterVisualComponentUpdateStatus.Completed;
		data.IsMeshCompositionDirty = false;
		void GetConflictingPieces(ulong slot, BodySides side, out bool reference2, out ulong reference, out ulong reference3)
		{
			reference = 0uL;
			ulong num2 = 0uL;
			ulong num3 = 0uL;
			MeshTickness meshTickness = MeshTickness.SkinTight;
			MeshTickness meshTickness2 = MeshTickness.SkinTight;
			int num4 = 0;
			foreach (var item4 in equipmentMeshes)
			{
				if (item4.EquipmentMesh.Side == side && item4.EquipmentMesh.MeshSlotGUIDs != null && item4.EquipmentMesh.MeshSlotGUIDs.Contains(slot))
				{
					switch (num4)
					{
					case 0:
						num2 = item4.GUID;
						meshTickness = item4.EquipmentMesh.MeshTickness;
						break;
					case 1:
						num3 = item4.GUID;
						meshTickness2 = item4.EquipmentMesh.MeshTickness;
						break;
					}
					num4++;
				}
			}
			reference2 = num2 != 0L && num3 != 0L && num2 != num3;
			reference = ((meshTickness >= meshTickness2) ? num2 : num3);
			reference3 = ((reference == num2) ? num3 : num2);
		}
	}

	private List<Vector2> FillLocatorData(CharacterModel characterModel, CharacterVisual visual)
	{
		List<Vector2> list = new List<Vector2>();
		if (visual != null)
		{
			visual.LocatorDeformations.Clear();
			CharacterBodyLocator[] bodyLocators = Settings.Get<CharacterBodyLocators>().BodyLocators;
			foreach (CharacterBodyLocator characterBodyLocator in bodyLocators)
			{
				if (characterBodyLocator.CharacterModel == characterModel.GUID && characterBodyLocator.UsesDeformations)
				{
					visual.LocatorDeformations.Add((characterBodyLocator.GUID, Vector3.zero));
					list.Add(characterBodyLocator.UVCoordinates);
				}
			}
		}
		return list;
	}

	private void UpdateLocatorData(List<Vector3> deformedLocators, CharacterModel characterModel, CharacterVisual visual)
	{
		if (deformedLocators != null && deformedLocators.Count > 0)
		{
			int deformationAxisRemappingX = (int)characterModel.DeformationAxisRemappingX;
			int deformationAxisRemappingY = (int)characterModel.DeformationAxisRemappingY;
			int deformationAxisRemappingZ = (int)characterModel.DeformationAxisRemappingZ;
			for (int i = 0; i < deformedLocators.Count; i++)
			{
				float x = Mathf.Sign(deformationAxisRemappingX) * deformedLocators[i][Mathf.Abs(deformationAxisRemappingX) - 1];
				float y = Mathf.Sign(deformationAxisRemappingY) * deformedLocators[i][Mathf.Abs(deformationAxisRemappingY) - 1];
				float z = Mathf.Sign(deformationAxisRemappingZ) * deformedLocators[i][Mathf.Abs(deformationAxisRemappingZ) - 1];
				Vector3 item = new Vector3(x, y, z);
				visual.LocatorDeformations[i] = (visual.LocatorDeformations[i].locatorGUID, item);
			}
		}
	}

	private void AddEquipmentMesh(List<(ulong, EquipmentMesh)> meshes, SaveDataCharacterEquipment saveDataCharacterEquipment, ref bool hasMeshesThatAreStillLoading)
	{
		EquipmentItem equipmentPieceByGUID = EquipmentManager.Instance.GetEquipmentPieceByGUID(saveDataCharacterEquipment.EquipmentGUID);
		if (equipmentPieceByGUID == null || equipmentPieceByGUID.Meshes == null)
		{
			return;
		}
		ulong alternateDeformationTextureMap = equipmentPieceByGUID.AlternateDeformationTextureMap;
		EquipmentMesh[] meshes2 = equipmentPieceByGUID.Meshes;
		foreach (EquipmentMesh equipmentMesh in meshes2)
		{
			if ((equipmentMesh.Side != BodySides.Unspecified && saveDataCharacterEquipment.Side != BodySides.Unspecified && saveDataCharacterEquipment.Side != equipmentMesh.Side) || equipmentMesh.MeshGUID == 0L)
			{
				continue;
			}
			AssetManager.Instance.GetMesh(equipmentMesh.MeshGUID, async: true);
			AssetMesh assetMesh = (AssetMesh)AssetManager.Instance.GetAsset(equipmentMesh.MeshGUID);
			if (assetMesh != null)
			{
				if (equipmentPieceByGUID.AlternateDeformationTextureMap != 0L && assetMesh.IsLoaded)
				{
					assetMesh.RemapVertexColors(alternateDeformationTextureMap);
				}
				meshes.Add((saveDataCharacterEquipment.EquipmentGUID, equipmentMesh));
				if (!assetMesh.IsLoaded)
				{
					hasMeshesThatAreStillLoading = true;
				}
			}
		}
	}

	private void AddFilledSlot(List<(ulong, BodySides)> filledSlots, EquipmentItem equipmentPiece, SaveDataCharacterEquipment saveDataCharacterEquipment, List<ulong> slotBasedVisibilitySlots)
	{
		if (equipmentPiece == null || equipmentPiece.Meshes == null)
		{
			return;
		}
		EquipmentMesh[] meshes = equipmentPiece.Meshes;
		foreach (EquipmentMesh equipmentMesh in meshes)
		{
			if (equipmentMesh.MeshSlotGUIDs == null || equipmentMesh.HideBecauseOfSlotBasedVisibility(slotBasedVisibilitySlots))
			{
				continue;
			}
			UlongAndGuid[] meshSlotGUIDs = equipmentMesh.MeshSlotGUIDs;
			foreach (UlongAndGuid ulongAndGuid in meshSlotGUIDs)
			{
				if (equipmentMesh.Side == BodySides.Unspecified || saveDataCharacterEquipment.Side == BodySides.Unspecified)
				{
					filledSlots.Add((ulongAndGuid, BodySides.Unspecified));
					filledSlots.Add((ulongAndGuid, BodySides.Left));
					filledSlots.Add((ulongAndGuid, BodySides.Right));
				}
				else if (saveDataCharacterEquipment.Side == equipmentMesh.Side)
				{
					filledSlots.Add((ulongAndGuid, equipmentMesh.Side));
				}
			}
		}
	}

	public AssetMesh RemapBoneWeights(AssetRig assetRig, EquipmentMesh equipmentMesh)
	{
		AssetMesh assetMesh = (AssetMesh)AssetManager.Instance.GetAsset(equipmentMesh.MeshGUID);
		if (!assetMesh.IsBoneRemapingDone)
		{
			assetMesh.IsBoneRemapingDone = true;
			BoneWeight[] boneWeights = assetMesh.Mesh.boneWeights;
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			for (int i = 0; i < assetMesh.BoneNames.Length; i++)
			{
				dictionary.Add(i, assetMesh.BoneNames[i]);
			}
			BoneWeight[] array = new BoneWeight[boneWeights.Length];
			for (int j = 0; j < boneWeights.Length; j++)
			{
				BoneWeight boneWeight = boneWeights[j];
				try
				{
					boneWeight.boneIndex0 = assetRig.BoneNamesToIndex[dictionary[boneWeight.boneIndex0]];
				}
				catch
				{
				}
				try
				{
					boneWeight.boneIndex1 = assetRig.BoneNamesToIndex[dictionary[boneWeight.boneIndex1]];
				}
				catch
				{
				}
				try
				{
					boneWeight.boneIndex2 = assetRig.BoneNamesToIndex[dictionary[boneWeight.boneIndex2]];
				}
				catch
				{
				}
				try
				{
					boneWeight.boneIndex3 = assetRig.BoneNamesToIndex[dictionary[boneWeight.boneIndex3]];
				}
				catch
				{
				}
				array[j] = boneWeight;
			}
			assetMesh.Mesh.boneWeights = array;
		}
		return assetMesh;
	}

	public (List<Mesh> deformedMeshes, List<Vector3> deformedLocators) ApplyDeformations(AssetCharacter character, CharacterModel characterModel, List<Mesh> allMeshes, Mesh originalCharacterMesh, List<Vector2> locatorUVs)
	{
		_ = character.Visual.Data;
		DeformationSliders deformationSliders = Settings.Get<DeformationSliders>();
		if (character.GetCurrentCharacterModel() != null)
		{
			List<(ulong, float, float, ulong, bool)> list = new List<(ulong, float, float, ulong, bool)>();
			DeformationSlider[] sliders = deformationSliders.Sliders;
			foreach (DeformationSlider deformationSlider in sliders)
			{
				if (deformationSlider.CharacterModelGUID != character.Data.CurrentCharacterModelGUID)
				{
					continue;
				}
				float characterSliderValue = CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, deformationSlider.GUID);
				if (characterSliderValue == -1f || (deformationSlider.OnlyApplyIfDeformationIsActive != 0L && CharacterDeformationSliderManager.Instance.GetCharacterSliderValue(character, deformationSlider.OnlyApplyIfDeformationIsActive) != 1f))
				{
					continue;
				}
				characterSliderValue = CharacterDeformationSliderManager.Instance.RemapDeformationSliderValuesWithRangeLimiting(deformationSlider, characterSliderValue, character);
				if (characterSliderValue != deformationSlider.DefaultValue)
				{
					var (meshDeformationSliderItem, item) = CharacterDeformationSliderManager.Instance.GetMeshDeformationSliderItemAndValue(deformationSlider, characterSliderValue);
					if (meshDeformationSliderItem != null)
					{
						list.Add((meshDeformationSliderItem.DeformationTargetGUID, item, meshDeformationSliderItem.Multiplier, meshDeformationSliderItem.AlternateDeformationGUID, meshDeformationSliderItem.UsesAlternateDeformation));
					}
				}
			}
			if (list.Count > 0)
			{
				DeformationRequest deformationRequest = MeshDeformationManager.Instance.CreateRequest(allMeshes, list, characterModel, locatorUVs);
				UnityEngine.Object.Destroy(originalCharacterMesh);
				return (deformedMeshes: deformationRequest.NewMeshes, deformedLocators: deformationRequest.DeformedLocators);
			}
		}
		List<Vector3> list2 = new List<Vector3>();
		foreach (Vector2 locatorUV in locatorUVs)
		{
			_ = locatorUV;
			list2.Add(Vector3.zero);
		}
		return (deformedMeshes: allMeshes, deformedLocators: list2);
	}

	public void UpdateAudioEquipment(AssetCharacter character)
	{
		character.Visual.Data.CurrentAudioEquipment.Clear();
		AudioEquipment[] audioEquipments = Settings.Get<Audio>().AudioEquipments;
		foreach (AudioEquipment audioEquipment in audioEquipments)
		{
			if ((audioEquipment.MustHaveAnyTags != null && audioEquipment.MustHaveAnyTags.Length != 0) || (audioEquipment.MustNotHaveTags != null && audioEquipment.MustNotHaveTags.Length != 0))
			{
				CheckEquipment(character, audioEquipment, character.Visual.Data.AutoEquipedEquipments);
				CheckEquipment(character, audioEquipment, character.GetCurrentCharacterModel().CurrentEquipment);
			}
		}
		static void CheckEquipment(AssetCharacter assetCharacter, AudioEquipment audioEquipment2, List<SaveDataCharacterEquipment> equipmentList)
		{
			ulong num = 0uL;
			foreach (SaveDataCharacterEquipment equipment in equipmentList)
			{
				EquipmentItem equipmentByGUID = Settings.Get<Equipment>().GetEquipmentByGUID(equipment.EquipmentGUID);
				if (equipmentByGUID != null)
				{
					if (equipmentByGUID.Tags == null || equipmentByGUID.Tags.Length == 0)
					{
						continue;
					}
					UlongAndGuid[] tags = equipmentByGUID.Tags;
					foreach (UlongAndGuid value in tags)
					{
						if (audioEquipment2.MustNotHaveTags != null && audioEquipment2.MustNotHaveTags.Length != 0)
						{
							if (audioEquipment2.MustNotHaveTags.Contains(value))
							{
								num = 0uL;
								break;
							}
							num = audioEquipment2.GUID;
						}
						if (audioEquipment2.MustHaveAnyTags != null && audioEquipment2.MustHaveAnyTags.Length != 0)
						{
							num = ((!audioEquipment2.MustHaveAnyTags.Contains(value)) ? 0 : audioEquipment2.GUID);
							break;
						}
					}
				}
				if (num != 0L && !assetCharacter.Visual.Data.CurrentAudioEquipment.Contains(num))
				{
					assetCharacter.Visual.Data.CurrentAudioEquipment.AddUnique(num);
				}
			}
		}
	}
}
