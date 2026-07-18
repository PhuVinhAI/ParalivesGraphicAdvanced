using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class UpdateCharacterBedDeformation : ParaSystemBase
{
	public override void LateUpdate()
	{
		BedDeformation bedDeformation = Settings.Get<BedDeformation>();
		BedDeformationManager instance = BedDeformationManager.Instance;
		ItemMeshDeformation[] array = instance.BedDeformationCharacters.Keys.ToArray();
		foreach (ItemMeshDeformation itemMeshDeformation in array)
		{
			List<Vector3> list = new List<Vector3>();
			foreach (ulong item in instance.BedDeformationCharacters[itemMeshDeformation])
			{
				list.AddRange(CharacterBodyLocatorManager.Instance.GetCharacterLocatorsPositionsForBedDeformation(item));
			}
			if (itemMeshDeformation.CharacterBodyLocatorsPositions.Count != list.Count)
			{
				itemMeshDeformation.CharacterBodyLocatorsPositions = list;
			}
			bool flag = itemMeshDeformation.RequiresUpdate;
			if (itemMeshDeformation.CharacterBodyLocatorsPositions != null)
			{
				for (int j = 0; j < itemMeshDeformation.CharacterBodyLocatorsPositions.Count; j++)
				{
					Vector3 vector = itemMeshDeformation.CharacterBodyLocatorsPositions[j] - list[j];
					if (CheckVector3DDifference(vector, bedDeformation.PositionDifferenceToUpdate))
					{
						flag = true;
						itemMeshDeformation.CharacterBodyLocatorsPositions[j] = list[j];
						break;
					}
				}
			}
			List<float> list2 = new List<float>();
			bool flag2 = false;
			float[] array2 = new float[2];
			for (int k = 0; k < itemMeshDeformation.OccupiedItemSlotData.Length; k++)
			{
				BedDeformationSlotData bedDeformationSlotData = itemMeshDeformation.OccupiedItemSlotData[k];
				AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(bedDeformationSlotData.CharacterGUID);
				if (bedDeformationSlotData.State != BedDeformationSlotState.AnimateCharacterGetOutClosing && characterByGUID != null && characterByGUID.Data.CurrentInteractionsInQueue != null && characterByGUID.Data.CurrentInteractionsInQueue.Count > 0 && !bedDeformation.BedInteractions.Contains(characterByGUID.Data.CurrentInteractionsInQueue[0].InteractionSettingGUID))
				{
					bedDeformationSlotData.HeightState = BedHeightDeformationSlotState.Lowing;
					bedDeformationSlotData.State = BedDeformationSlotState.AnimateCharacterGetOutClosing;
					bedDeformationSlotData.AnimationStartTime = Time.time;
				}
				if (bedDeformationSlotData.HeightState != BedHeightDeformationSlotState.Idle)
				{
					flag2 = true;
				}
				if (bedDeformationSlotData.State != BedDeformationSlotState.Idle)
				{
					flag2 = true;
				}
				array2[k] = 1f;
				switch (bedDeformationSlotData.HeightState)
				{
				case BedHeightDeformationSlotState.StartDelay:
					flag = true;
					array2[k] = 0f;
					if (Time.time >= bedDeformationSlotData.AnimationHeightStartTime + bedDeformation.HeightDeformationStartDelay)
					{
						bedDeformationSlotData.HeightState = BedHeightDeformationSlotState.Rising;
						bedDeformationSlotData.AnimationHeightStartTime = Time.time;
						bedDeformationSlotData.InUse = true;
						if (instance.BedDeformationCharacters.ContainsKey(itemMeshDeformation) && !instance.BedDeformationCharacters[itemMeshDeformation].Contains(bedDeformationSlotData.CharacterGUID))
						{
							instance.BedDeformationCharacters[itemMeshDeformation].Add(bedDeformationSlotData.CharacterGUID);
						}
					}
					break;
				case BedHeightDeformationSlotState.Rising:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationHeightStartTime + bedDeformation.HeightDeformationStartDuration)
					{
						array2[k] = 1f;
						bedDeformationSlotData.HeightState = BedHeightDeformationSlotState.Deforming;
						bedDeformationSlotData.AnimationHeightStartTime = Time.time;
					}
					else
					{
						array2[k] = Mathf.SmoothStep(0f, 1f, (Time.time - bedDeformationSlotData.AnimationHeightStartTime) / bedDeformation.HeightDeformationStartDuration);
					}
					break;
				case BedHeightDeformationSlotState.Deforming:
					flag = true;
					break;
				case BedHeightDeformationSlotState.EndDelay:
					flag = true;
					array2[k] = 1f;
					if (Time.time >= bedDeformationSlotData.AnimationHeightStartTime + bedDeformation.HeightDeformationEndDelay)
					{
						bedDeformationSlotData.HeightState = BedHeightDeformationSlotState.Lowing;
						bedDeformationSlotData.AnimationHeightStartTime = Time.time;
					}
					break;
				case BedHeightDeformationSlotState.Lowing:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationHeightStartTime + bedDeformation.HeightDeformationEndDuration)
					{
						array2[k] = 0f;
						bedDeformationSlotData.AnimationHeightStartTime = 0f;
						bedDeformationSlotData.HeightState = BedHeightDeformationSlotState.Idle;
						instance.RemoveCharacterOccupationOnBed(bedDeformationSlotData.CharacterGUID);
					}
					else
					{
						array2[k] = Mathf.SmoothStep(1f, 0f, (Time.time - bedDeformationSlotData.AnimationHeightStartTime) / bedDeformation.HeightDeformationEndDuration);
					}
					break;
				}
				switch (bedDeformationSlotData.State)
				{
				case BedDeformationSlotState.GetInDelayStart:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetInAnimationStartDelay)
					{
						bedDeformationSlotData.State = BedDeformationSlotState.AnimateCharacterGetInOpening;
						bedDeformationSlotData.AnimationStartTime = Time.time;
					}
					break;
				case BedDeformationSlotState.AnimateCharacterGetInOpening:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetInAnimationDuration)
					{
						bedDeformationSlotData.DeformationValues = 1f;
						bedDeformationSlotData.State = BedDeformationSlotState.GetInDelayClose;
						bedDeformationSlotData.AnimationStartTime = Time.time;
					}
					else
					{
						bedDeformationSlotData.DeformationValues = Mathf.SmoothStep(0f, 1f, (Time.time - bedDeformationSlotData.AnimationStartTime) / bedDeformation.GetInAnimationDuration);
					}
					break;
				case BedDeformationSlotState.GetInDelayClose:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetInAnimationCloseCoverDelay)
					{
						bedDeformationSlotData.State = BedDeformationSlotState.AnimateCharacterGetInClosing;
						bedDeformationSlotData.AnimationStartTime = Time.time;
					}
					break;
				case BedDeformationSlotState.AnimateCharacterGetInClosing:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetInAnimationDuration)
					{
						bedDeformationSlotData.DeformationValues = 0f;
						bedDeformationSlotData.AnimationStartTime = Time.time;
						bedDeformationSlotData.State = BedDeformationSlotState.Deforming;
					}
					else
					{
						float t = (Time.time - bedDeformationSlotData.AnimationStartTime) / bedDeformation.GetInAnimationDuration;
						bedDeformationSlotData.DeformationValues = Mathf.SmoothStep(1f, 0f, t);
					}
					break;
				case BedDeformationSlotState.Deforming:
					flag = true;
					break;
				case BedDeformationSlotState.AnimateCharacterGetOutOpening:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetOutOpenCoverDuration)
					{
						bedDeformationSlotData.State = BedDeformationSlotState.GetOutDelayClose;
						bedDeformationSlotData.AnimationStartTime = Time.time;
					}
					else
					{
						bedDeformationSlotData.DeformationValues = Mathf.SmoothStep(0f, 1f, (Time.time - bedDeformationSlotData.AnimationStartTime) / bedDeformation.GetOutOpenCoverDuration);
					}
					break;
				case BedDeformationSlotState.GetOutDelayClose:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetOutWaitDalay)
					{
						bedDeformationSlotData.State = BedDeformationSlotState.AnimateCharacterGetOutClosing;
						bedDeformationSlotData.AnimationStartTime = Time.time;
					}
					break;
				case BedDeformationSlotState.AnimateCharacterGetOutClosing:
					flag = true;
					if (Time.time >= bedDeformationSlotData.AnimationStartTime + bedDeformation.GetOutCloseCoverDalay)
					{
						bedDeformationSlotData.DeformationValues = 0f;
						bedDeformationSlotData.AnimationStartTime = Time.time;
						bedDeformationSlotData.CharacterGUID = 0uL;
						bedDeformationSlotData.State = BedDeformationSlotState.Idle;
					}
					else
					{
						bedDeformationSlotData.DeformationValues = Mathf.SmoothStep(1f, 0f, (Time.time - bedDeformationSlotData.AnimationStartTime) / bedDeformation.GetOutCloseCoverDalay);
					}
					break;
				}
				list2.Add(bedDeformationSlotData.DeformationValues);
			}
			if (!flag2)
			{
				instance.BedDeformationCharacters.Remove(itemMeshDeformation);
			}
			if (flag)
			{
				instance.CreateRequest(itemMeshDeformation.TargetObjectTransform, itemMeshDeformation.MeshFilter.mesh, itemMeshDeformation.VerticeData, list, itemMeshDeformation.MaximumVector, itemMeshDeformation.MinimumVector, list2.ToArray(), array2);
				itemMeshDeformation.RequiresUpdate = false;
			}
		}
	}

	private bool CheckVector3DDifference(Vector3 vector, float difference)
	{
		if (!(vector.x > difference) && !(vector.y > difference))
		{
			return vector.z > difference;
		}
		return true;
	}

	private List<Vector3> GetCharacterLocators(ulong characterGUID)
	{
		AssetCharacter character = AssetManager.Instance.GetCharacter(characterGUID);
		CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterGUID);
		List<Vector3> list = new List<Vector3>();
		CharacterBodyLocator[] bodyLocators = Settings.Get<CharacterBodyLocators>().BodyLocators;
		foreach (CharacterBodyLocator characterBodyLocator in bodyLocators)
		{
			if (characterBodyLocator.BoneName != "" && characterBodyLocator.CharacterModel == character.Data.CurrentCharacterModelGUID && loadedCharacterVisual.BoneTransformByName != null && loadedCharacterVisual.BoneTransformByName.ContainsKey(characterBodyLocator.BoneName) && characterBodyLocator.AppliesDeformation)
			{
				BoneTransform boneTransform = loadedCharacterVisual.BoneTransformByName[characterBodyLocator.BoneName];
				Vector3 item = boneTransform.Transform.position + boneTransform.Transform.rotation * characterBodyLocator.PositionOffset;
				list.Add(item);
			}
		}
		return list;
	}
}
