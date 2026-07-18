using UnityEngine;

public class FindCurrentLotAndZoneOfCharacters : ParaSystemBase
{
	private int _npcToRefreshIndex;

	public override void Update()
	{
		if (!SavedGameManager.Instance.IsGameLoaded)
		{
			return;
		}
		for (int i = 0; i < CharacterManager.Instance.Characters.Count; i++)
		{
			AssetCharacter assetCharacter = CharacterManager.Instance.Characters[i];
			if (assetCharacter != null && (assetCharacter.IsInHousehold || i == _npcToRefreshIndex) && assetCharacter.IsVisualLoaded && !assetCharacter.IsDummy && !assetCharacter.Data.IsDeadOrTakenAway && !assetCharacter.DoNotLoadVisual && !(CharacterManager.Instance.GetLoadedCharacterVisual(assetCharacter.GUID) == null))
			{
				UpdateLotZoneAndTerrainReference(assetCharacter);
			}
		}
		_npcToRefreshIndex++;
		if (_npcToRefreshIndex >= CharacterManager.Instance.Characters.Count)
		{
			_npcToRefreshIndex = 0;
		}
	}

	private void UpdateLotZoneAndTerrainReference(AssetCharacter characterAsset)
	{
		LotPerimeterZoneObject onLotPerimeterZone = characterAsset.Data.OnLotPerimeterZone;
		if (onLotPerimeterZone != null)
		{
			characterAsset.Data.LastFrequentedLotGUID = onLotPerimeterZone.RealLotGUID;
		}
		Vector3 vector = characterAsset.Data.Position - characterAsset.Data.LastPositionUsedForZoneObject;
		if (vector.sqrMagnitude < 0.01f)
		{
			return;
		}
		bool flag = vector.y != 0f;
		characterAsset.Data.LastPositionUsedForZoneObject = characterAsset.Data.Position;
		ZoneManager instance = ZoneManager.Instance;
		if (characterAsset.Data.OnZoneWallObject != null && !flag && MathService.ZoneObjectContainsPoint(characterAsset.Data.OnZoneWallObject, characterAsset.Data.Position))
		{
			return;
		}
		bool flag2 = false;
		PathfindingManager.GroundCastResult groundCastResult = PathfindingManager.GroundCastAtWorldPositionByRaycast(characterAsset.Data.Position, 3f);
		if (groundCastResult.Hit)
		{
			if (groundCastResult.IsTerrain)
			{
				characterAsset.Data.IsOnTerrain = true;
				characterAsset.Data.OnZoneWallObject = null;
				characterAsset.Data.OnZoneWallPlatformObject = null;
				characterAsset.Data.OnItemRoot = null;
				characterAsset.Data.OnTerrain3DMesh = TerrainManager.Instance.GetTerrainMaterial3DMeshAtWorldPosition(groundCastResult.HitPosition);
				flag2 = true;
			}
			else
			{
				characterAsset.Data.IsOnTerrain = false;
				characterAsset.Data.OnTerrain3DMesh = null;
				if (groundCastResult.ObjectRoot != null)
				{
					characterAsset.Data.OnZoneWallObject = null;
					characterAsset.Data.OnZoneWallPlatformObject = null;
					characterAsset.Data.OnItemRoot = groundCastResult.ObjectRoot;
					flag2 = true;
				}
				else
				{
					characterAsset.Data.OnZoneWallObject = groundCastResult.ZoneObject;
					characterAsset.Data.OnZoneWallPlatformObject = groundCastResult.ZoneWallPlatformObject;
					characterAsset.Data.OnItemRoot = null;
					characterAsset.Data.OnLotPerimeterZone = instance.GetLotPerimeterZoneObjectByGUID(groundCastResult.ZoneObject.LotPlacedOnGUID);
				}
			}
		}
		else
		{
			characterAsset.Data.IsOnTerrain = false;
			characterAsset.Data.OnZoneWallObject = null;
			characterAsset.Data.OnZoneWallPlatformObject = null;
			characterAsset.Data.OnTerrain3DMesh = null;
			characterAsset.Data.OnItemRoot = null;
			flag2 = true;
		}
		if (flag2 && (!(characterAsset.Data.OnLotPerimeterZone != null) || !MathService.ZoneObjectContainsPoint(characterAsset.Data.OnLotPerimeterZone, characterAsset.Data.Position)))
		{
			instance.TryGetLotPerimeterZoneAtPosition(characterAsset.Data.Position, out var lotPerimeterZone);
			characterAsset.Data.OnLotPerimeterZone = lotPerimeterZone;
		}
	}
}
