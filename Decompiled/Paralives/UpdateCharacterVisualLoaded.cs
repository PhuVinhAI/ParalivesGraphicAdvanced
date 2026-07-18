using System.Collections.Generic;
using Setting;
using UnityEngine;

public class UpdateCharacterVisualLoaded : ParaSystemBase
{
	private int _characterIndexToCheckDistance;

	public override void Update()
	{
		Performance performance = Settings.Get<Performance>();
		List<ulong> charactersInCurrentHousehold = HouseholdManager.Instance.GetCharactersInCurrentHousehold();
		Transform lookTarget = PlayerManager.Instance.HybridPlayer1.HybridCamera.FreeCamera.LookTarget;
		List<ulong> list = new List<ulong>();
		for (int i = 0; i < charactersInCurrentHousehold.Count; i++)
		{
			AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(charactersInCurrentHousehold[i]);
			if (characterByGUID != null)
			{
				AssetCharacterData data = characterByGUID.Data;
				list.Add((data.OnLotPerimeterZone != null) ? data.OnLotPerimeterZone.RealLotGUID : data.LastFrequentedLotGUID);
			}
		}
		for (int j = 0; j < CharacterManager.Instance.Characters.Count; j++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[j];
			AssetCharacterData data2 = assetCharacter.Data;
			if (assetCharacter.IsDummy || assetCharacter.Visual.Data.InPhotoMode)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Dummy or Photo Mode - Always loaded", "Update", 35, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				if (!assetCharacter.IsVisualLoaded)
				{
					CharacterManager.Instance.ReloadCharacterVisual(assetCharacter);
				}
				continue;
			}
			bool isInHousehold = assetCharacter.IsInHousehold;
			if (!isInHousehold && performance.NeverLoadNPCVisuals)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Never load NPC visuals debug - NPCs are always unloaded", "Update", 47, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				if (assetCharacter.IsVisualLoaded)
				{
					CharacterManager.Instance.UnloadCharacterVisual(assetCharacter);
				}
				continue;
			}
			if (assetCharacter.WaitingToLoadInLot != 0L)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Waiting to load in a lot", "Update", 57, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				if (!PathfindingManager.Instance.DirtyObjectLists.IsDone() || PathfindingManager.Instance.IsDirty || GameLoadingManager.Instance.RunningRequestCount > 0)
				{
					continue;
				}
				AssetLot lotByGUID = LotManager.Instance.GetLotByGUID(assetCharacter.WaitingToLoadInLot);
				if (lotByGUID == null)
				{
					lotByGUID = LotManager.Instance.GetLotByGUID(LotManager.Instance.GetProxyLot(assetCharacter.WaitingToLoadInLot));
				}
				(PathfindingManager.FindRandomPositionInLotResult, Vector3) tuple = PathfindingManager.Instance.FindRandomPositionInLot(lotByGUID, PathfindingManager.FindRandomPositionValidPositions.InsideLotZones | PathfindingManager.FindRandomPositionValidPositions.InsideLotZonesGetRandomInZone);
				if (tuple.Item1 == PathfindingManager.FindRandomPositionInLotResult.Success)
				{
					assetCharacter.Data.Position = tuple.Item2;
				}
				else
				{
					assetCharacter.Data.Position = ZoneManager.Instance.GetLotPerimeterZoneObjectByGUID(lotByGUID.GUID).RandomPositionInZone();
					PathfindingManager.Instance.Unstuck(assetCharacter);
				}
				assetCharacter.WaitingToLoadInLot = 0uL;
			}
			bool flag = data2.CurrentOccupationIndex != -1 && OccupationsManager.Instance.IsOccupationRabbitHole(assetCharacter, data2.CurrentOccupationIndex);
			bool flag2 = (!data2.IsDead || !(ParaTime.TotalMinutes > data2.TimeOfDeath + 13f)) && !data2.TakenAwayBySocialServices && !data2.IsAtDaycare && !flag && (isInHousehold || data2.TownAutonomyDestinationState != TownAutonomyDestinationState.OutOfTown) && data2.CurrentRabbitHole == 0;
			bool flag3 = false;
			bool flag4 = assetCharacter.WaitingToBeUsedByStoryboard || assetCharacter.IsPartOfTutorialHousehold || StoryboardManager.Instance.IsCharacterInStoryboardBeingEditedOrPlayed(assetCharacter.GUID);
			if (!isInHousehold && (performance.AlwaysKeepNPCVisualsLoaded || flag4) && !data2.IsDead)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC - Force loaded if AlwaysKeepNPCVisualsLoaded, or if part of a storybaord", "Update", 88, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				flag2 = true;
				flag3 = true;
			}
			if (isInHousehold || flag3)
			{
				if (assetCharacter.IsVisualLoaded != flag2)
				{
					Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Should be loaded: " + flag2, "Update", 97, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
					if (!flag2)
					{
						CharacterManager.Instance.UnloadCharacterVisual(assetCharacter, !flag && data2.CurrentRabbitHole == 0);
					}
					else
					{
						CharacterManager.Instance.ReloadCharacterVisual(assetCharacter);
					}
				}
				continue;
			}
			if (assetCharacter.DoNotLoadVisual)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Do not load visual", "Update", 108, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				CharacterManager.Instance.UnloadCharacterVisual(assetCharacter);
				continue;
			}
			if (j == _characterIndexToCheckDistance)
			{
				bool flag5 = Vector3.Distance(data2.Position, lookTarget.position) < performance.MaximumDistanceToUnloadNPC && !PlayerManager.Instance.HybridPlayer1.IsInTownMap();
				if (data2.IsNearCameraLastTimeChanged == 0f)
				{
					data2.IsNearCamera = flag5;
					data2.IsNearCameraLastTimeChanged = Time.unscaledTime;
				}
				if (data2.IsNearCamera == flag5)
				{
					data2.IsNearCameraLastTimeChanged = Time.unscaledTime;
				}
				else if (Time.unscaledTime - data2.IsNearCameraLastTimeChanged >= (flag5 ? performance.NPCLoadTimer : performance.NPCUnloadTimer))
				{
					data2.IsNearCamera = flag5;
				}
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Is near camera: " + data2.IsNearCamera, "Update", 129, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
			}
			AssetLot assetLot = null;
			if (data2.CurrentTownAutonomyWalkPath.Count == 0)
			{
				if (data2.CurrentTownAutonomyTargetLot != 0L)
				{
					assetLot = LotManager.Instance.GetLotByGUID(data2.CurrentTownAutonomyTargetLot);
				}
				else if (data2.OnLotPerimeterZone != null)
				{
					assetLot = LotManager.Instance.GetLotByGUID(data2.OnLotPerimeterZone.RealLotGUID);
				}
			}
			if (assetLot != null)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Character is in lot " + assetLot.GUID, "Update", 142, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
			}
			bool flag6 = true;
			if (assetLot != null && HouseholdManager.Instance.OwnsLot(assetLot.GUID) && data2.CurrentTownAutonomyTargetLot == assetLot.GUID)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is at player house, cannot unload", "Update", 148, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				flag6 = false;
			}
			SocialGroup socialGroup = assetCharacter.SocialGroup;
			if (socialGroup != null && socialGroup.CharactersInGroup.Count > 1)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is in group, cannot unload", "Update", 156, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				flag6 = false;
			}
			bool isInImpostorLot = assetCharacter.IsInImpostorLot;
			if (assetLot != null && assetLot.ImpostorObject == null)
			{
				if (list.Contains(assetLot.GUID))
				{
					Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is at non-impostor lot, WITH HOUSEHOLD CHARACTERS PRESENT, cannot unload", "Update", 166, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
					flag6 = false;
					flag2 = true;
				}
				assetCharacter.IsInImpostorLot = false;
			}
			if (flag2 && flag6 && assetLot != null && assetLot.ImpostorObject != null)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is in an impostor lot, unload", "Update", 177, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				flag2 = false;
				assetCharacter.IsInImpostorLot = true;
			}
			if (flag2 && flag6 && !data2.IsNearCamera)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is away from the camera for more than 10 seconds, unload", "Update", 185, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				flag2 = false;
			}
			if (flag2 && flag6 && LifeStageManager.Instance.GetCurrentLifeStageOfCharacter(assetCharacter).NPCsAreNotLoaded)
			{
				Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is a baby or a toddler, unload", "Update", 192, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
				List<ulong> ownedLotsOfCharacterHousehold = HouseholdManager.Instance.GetOwnedLotsOfCharacterHousehold(assetCharacter.GUID);
				if (ownedLotsOfCharacterHousehold != null && ownedLotsOfCharacterHousehold.Count > 0)
				{
					Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "NPC is a baby or a toddler, warp them home", "Update", 196, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
					assetCharacter.IsInImpostorLot = true;
					assetCharacter.WaitingToLoadInLot = (data2.CurrentTownAutonomyTargetLot = ownedLotsOfCharacterHousehold[0]);
				}
				flag2 = false;
			}
			if (assetCharacter.IsVisualLoaded == flag2)
			{
				continue;
			}
			Logger<UpdateCharacterVisualLoaded>.GetLogger()?.LogCharacter(assetCharacter.GUID, "Should be loaded: " + flag2, "Update", 205, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Characters\\UpdateCharacterVisualLoaded.cs");
			if (!flag2)
			{
				CharacterManager.Instance.UnloadCharacterVisual(assetCharacter, !flag && data2.CurrentRabbitHole == 0);
				continue;
			}
			PathfindingManager.Instance.Unstuck(assetCharacter);
			if (isInImpostorLot && !assetCharacter.IsInImpostorLot)
			{
				assetCharacter.WaitingToLoadInLot = assetLot.GUID;
			}
			else
			{
				CharacterManager.Instance.ReloadCharacterVisual(assetCharacter);
			}
		}
		_characterIndexToCheckDistance++;
		if (_characterIndexToCheckDistance >= CharacterManager.Instance.Characters.Count)
		{
			_characterIndexToCheckDistance = 0;
		}
	}
}
