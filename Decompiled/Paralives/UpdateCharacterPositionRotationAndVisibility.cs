using Setting;
using UnityEngine;
using UnityEngine.Rendering;

public class UpdateCharacterPositionRotationAndVisibility : ParaSystemBase
{
	public override void Update()
	{
		CharacterCreatorCamera characterCreatorCamera = Settings.Get<CharacterCreatorCamera>();
		Actions actions = Settings.Get<Actions>();
		Player player = PlayerManager.Instance.Players[0];
		Vector3 position = PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.CameraTransform.position;
		float maximumDistanceToRenderCharacter = Settings.Get<Performance>().MaximumDistanceToRenderCharacter;
		bool flag = player.State == GameStates.CharacterCreator;
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (!assetCharacter.IsVisualLoaded)
			{
				continue;
			}
			CharacterVisual loadedCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID);
			if (loadedCharacterVisual == null)
			{
				continue;
			}
			AssetCharacterData data = assetCharacter.Data;
			bool flag2 = false;
			if (player.State == GameStates.CharacterCreator && PlayerManager.Instance.HybridPlayer1.CharacterVisualInEdition.CharacterGUID == assetCharacter.GUID)
			{
				flag2 = true;
			}
			bool flag3 = !flag && !flag2 && !assetCharacter.Visual.Data.InPhotoMode;
			if (!flag3 && !flag2 && (assetCharacter.WaitingToBeUsedByStoryboard || assetCharacter.IsPartOfTutorialHousehold || StoryboardManager.Instance.IsCharacterInStoryboardBeingEditedOrPlayed(assetCharacter.GUID)))
			{
				flag3 = true;
			}
			if (loadedCharacterVisual.Renderer != null && SavedGameManager.Instance.IsGameLoaded)
			{
				bool num = data.OnZoneWallObject != null;
				int num2 = (num ? (data.OnZoneWallObject.Layer + (data.OnZoneWallPlatformObject.IsCeiling ? 1 : 0)) : (-1));
				bool flag4 = num && num2 <= player.GetLotLayer(data.OnZoneWallObject.LotPlacedOnGUID);
				flag4 |= data.IsOnTerrain;
				if (!data.IsOnTerrain && data.OnZoneWallObject == null)
				{
					flag4 = true;
				}
				flag3 = flag3 && flag4;
				if (flag3 && !flag2)
				{
					float num3 = Vector3.Distance(position, loadedCharacterVisual.transform.position);
					flag3 = flag3 && num3 <= maximumDistanceToRenderCharacter;
				}
			}
			if (!assetCharacter.DoNotLoadVisual && player.IsInSelectStoryteller)
			{
				flag3 = false;
			}
			if (assetCharacter.IsDummy)
			{
				flag3 = true;
			}
			if (assetCharacter.Data.CarriedByCharacterGUID != 0)
			{
				CharacterVisual loadedCharacterVisual2 = CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.Data.CarriedByCharacterGUID);
				if (loadedCharacterVisual2 != null)
				{
					flag3 = loadedCharacterVisual2.IsVisible;
				}
			}
			if (loadedCharacterVisual.IsVisible != flag3)
			{
				loadedCharacterVisual.IsVisibilityDirty = true;
				loadedCharacterVisual.SetVisibility(flag3);
				RefreshAnimationItems(assetCharacter, flag3);
			}
			CharacterVisual characterVisual = (flag2 ? CharacterManager.Instance.GetCharacterCreatorVisual(assetCharacter.GUID) : loadedCharacterVisual);
			float num4 = assetCharacter.Visual.Data.CharacterYOffset * characterVisual.RigRootScale;
			if (flag2)
			{
				CharacterCreatorCameraItem cameraSettingsByModelID = characterCreatorCamera.GetCameraSettingsByModelID(data.CurrentCharacterModelGUID);
				(bool, Vector3, float) editInPlaceInfo = characterCreatorCamera.GetEditInPlaceInfo(cameraSettingsByModelID);
				LimitedCreatorAccess limitedCreatorAccessByGUID = Settings.Get<CharacterCreatorAccess>().GetLimitedCreatorAccessByGUID(PlayerManager.Instance.Players[0].LimitedCharacterCreatorAccess);
				if (editInPlaceInfo.Item1 || (limitedCreatorAccessByGUID != null && limitedCreatorAccessByGUID.EditInPlace))
				{
					Vector3 position2 = ((!(editInPlaceInfo.Item2 == Vector3.zero)) ? (editInPlaceInfo.Item2 + new Vector3(0f, num4, 0f)) : new Vector3(data.Position.x, data.Position.y + num4, data.Position.z));
					if (float.IsNaN(position2.x) || float.IsNaN(position2.y) || float.IsNaN(position2.z))
					{
						position2 = new Vector3(0f, num4, 0f);
						if (Application.isEditor)
						{
							Vector3 item = editInPlaceInfo.Item2;
							string text = item.ToString();
							item = data.Position;
							Debug.LogError("Position has Nan. EditsInPlacePosition: " + text + " CharacterDataPosition: " + item.ToString());
						}
					}
					characterVisual.transform.position = position2;
				}
				else
				{
					characterVisual.transform.localPosition = new Vector3(0f, num4, 0f);
				}
			}
			else
			{
				if (float.IsNaN(data.Position.x) || float.IsNaN(data.Position.y) || float.IsNaN(data.Position.z))
				{
					data.Position = TownWaypointManager.Instance.GetRandomEntryPoint().transform.position;
					if (Application.isEditor)
					{
						Vector3 item = data.Position;
						Debug.LogError("CharacterDataPosition has NaN: " + item.ToString());
					}
				}
				characterVisual.transform.localPosition = new Vector3(data.Position.x, data.Position.y + num4, data.Position.z);
			}
			if (data.Rotation.IsNaN())
			{
				data.Rotation = Quaternion.identity;
			}
			loadedCharacterVisual.transform.localRotation = data.Rotation;
			if (data.CurrentInteractionsInQueue.Count == 0)
			{
				ulong currentPosture = data.CurrentPosture;
				ulong defaultPostureForCharacter = actions.GetDefaultPostureForCharacter(assetCharacter.GUID);
				if (currentPosture != defaultPostureForCharacter)
				{
					data.CurrentPosture = defaultPostureForCharacter;
					data.AnimationContainerNotTiedToAnAction = null;
				}
			}
		}
	}

	private void RefreshAnimationItems(AssetCharacter characterAsset, bool isVisible)
	{
		foreach (AnimationItem animationItem in ItemManager.Instance.GetAnimationItems(characterAsset.GUID))
		{
			GameObject itemObject = animationItem.ItemObject;
			if (itemObject == null)
			{
				continue;
			}
			ItemObjectRoot component = itemObject.GetComponent<ItemObjectRoot>();
			if (component == null)
			{
				continue;
			}
			foreach (ItemMeshReference child in component.GetChildren<ItemMeshReference>())
			{
				if (isVisible)
				{
					child.MeshRenderer.shadowCastingMode = ShadowCastingMode.On;
					child.MeshRenderer.enabled = true;
				}
				else
				{
					child.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					child.MeshRenderer.enabled = false;
				}
			}
		}
	}
}
