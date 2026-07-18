using System;
using System.Collections.Generic;
using Setting;
using UnityEngine;

public class FireManager
{
	private static readonly Lazy<FireManager> lazy = new Lazy<FireManager>(() => new FireManager());

	public Dictionary<ulong, List<ItemObjectRoot>> ItemsOnFirePerLot = new Dictionary<ulong, List<ItemObjectRoot>>();

	public Dictionary<ulong, List<int>> FireObjects = new Dictionary<ulong, List<int>>();

	private Vector3 _fireFinalSize;

	public static FireManager Instance => lazy.Value;

	public static float ItemFireTimer { get; set; }

	public static float CharacterFireTimer { get; set; }

	public Vector3 FireFinalSize
	{
		get
		{
			if (_fireFinalSize == Vector3.zero)
			{
				CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(Settings.Get<Fire>().FireItemGUID);
				GameObject gameObject = AssetManager.Instance.GetPrefab(itemByGUID.Prefab).Load(forEdition: false, isNestedPrefab: false, 0uL);
				ItemObjectRoot component = gameObject.GetComponent<ItemObjectRoot>();
				gameObject.transform.position = new Vector3(-1000f, -1000f, -1000f);
				_fireFinalSize = component.CubeTransform.FinalSize;
				UnityEngine.Object.Destroy(gameObject);
			}
			return _fireFinalSize;
		}
		private set
		{
			_fireFinalSize = value;
		}
	}

	public void ClearAllItemsOnFire()
	{
		ItemsOnFirePerLot.Clear();
		FireObjects.Clear();
	}

	public void ExtinguishFireOnCharacter(ulong characterGUID)
	{
		AssetCharacter characterByGUID = CharacterManager.Instance.GetCharacterByGUID(characterGUID);
		NeedManager.Instance.ForceReliefNeed(Settings.Get<Fire>().GetAwayFromFireNeed, characterByGUID);
	}

	public void SetFireOnItem(ItemObjectRoot root)
	{
		ulong itemStateOnFire = Settings.Get<ItemStates>().ItemStateOnFire;
		if (!root.StateValues.ContainsKey(itemStateOnFire))
		{
			ItemManager.Instance.ProcessStateEffectRule(root, new ItemEffects
			{
				Duration = 0f,
				State = itemStateOnFire,
				StateEffect = StateRuleEffect.AddState,
				Value = 1f
			});
		}
		if (!ItemsOnFirePerLot.ContainsKey(root.LotPlacedOnGUID))
		{
			ItemsOnFirePerLot.Add(root.LotPlacedOnGUID, new List<ItemObjectRoot> { root });
		}
		else
		{
			ItemsOnFirePerLot[root.LotPlacedOnGUID].Add(root);
		}
		if (FireObjects.ContainsKey(root.LotPlacedOnGUID) && FireObjects[root.LotPlacedOnGUID].Contains(root.InstanceID))
		{
			FireObjects[root.LotPlacedOnGUID].Remove(root.InstanceID);
		}
	}

	public void ExtinguishFireOnItem(ItemObjectRoot root)
	{
		ItemManager instance = ItemManager.Instance;
		ulong itemStateOnFire = Settings.Get<ItemStates>().ItemStateOnFire;
		if (root.IsOnFire)
		{
			instance.ProcessStateEffectRule(root, new ItemEffects
			{
				Duration = 0f,
				State = itemStateOnFire,
				StateEffect = StateRuleEffect.SetValue
			});
			ItemsOnFirePerLot[root.LotPlacedOnGUID].Remove(root);
			AssetLot assetLot = AssetManager.Instance.GetAsset(root.LotPlacedOnGUID) as AssetLot;
			if (assetLot.ItemInstanceOnFire.ContainsKey(root.InstanceID))
			{
				foreach (ParticleEffectInstance item in assetLot.ItemInstanceOnFire[root.InstanceID])
				{
					ParticleManager.Instance.StopParticleEffect(item);
				}
				assetLot.ItemInstanceOnFire.Remove(root.InstanceID);
			}
		}
		ulong itemStateBurnt = Settings.Get<ItemStates>().ItemStateBurnt;
		if (!root.IsBurnt)
		{
			instance.ProcessStateEffectRule(root, new ItemEffects
			{
				Duration = 0f,
				State = itemStateOnFire,
				StateEffect = StateRuleEffect.RemoveState
			});
			instance.ProcessStateEffectRule(root, new ItemEffects
			{
				Duration = 0f,
				State = itemStateBurnt,
				StateEffect = StateRuleEffect.RemoveState
			});
		}
	}

	public List<ParticleEffectInstance> SpawnFireParticleOnItem(ItemObjectRoot itemOrigin)
	{
		Fire fire = Settings.Get<Fire>();
		ParticleManager instance = ParticleManager.Instance;
		Vector3 finalSize = itemOrigin.CubeTransform.FinalSize;
		float num = (itemOrigin.IsWallItem ? finalSize.y : finalSize.z);
		float num2 = (itemOrigin.IsWallItem ? finalSize.z : finalSize.y);
		float num3 = finalSize.x * num;
		int num4 = Mathf.Clamp(Mathf.RoundToInt(num3 / fire.AreaInSquareMetersPerFireOnItem), 1, fire.MaximumFiresOnItems);
		float num5 = 360f / (float)num4;
		List<ParticleEffectInstance> list = new List<ParticleEffectInstance>();
		for (int i = 0; i < num4; i++)
		{
			float f = UnityEngine.Random.Range(num5 * (float)i + (float)((i != 0) ? 1 : 0), num5 * (float)(i + 1)) * ((float)Math.PI / 180f);
			Vector2 vector = new Vector2(finalSize.x / 2f * Mathf.Sin(f), num / 2f * Mathf.Cos(f));
			Vector3 zero = Vector3.zero;
			float num6 = UnityEngine.Random.Range((num4 > 1) ? (vector.y * fire.MinimumPositionFromCenter) : 0f, vector.y * fire.MaximumPositionFromCenter);
			zero.x = UnityEngine.Random.Range((num4 > 1) ? (vector.x * fire.MinimumPositionFromCenter) : 0f, vector.x * fire.MaximumPositionFromCenter);
			if (!itemOrigin.IsWallItem)
			{
				zero.y = num2 + 0.5f;
				zero.z = num6;
				(RaycastHit, ColliderType, GameObject) tuple = RaycastSystem.Cast(itemOrigin.transform.position + itemOrigin.transform.rotation * zero, -itemOrigin.transform.up, 5f, includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeWidgets: false, includeInvisibleObjects: true);
				if (tuple.Item1.point != default(Vector3))
				{
					zero.y = tuple.Item1.point.y - itemOrigin.transform.position.y;
				}
				else
				{
					zero.y = ItemManager.Instance.GetFloorestItem(itemOrigin).transform.position.y + 0.01f;
				}
			}
			else
			{
				zero.z = num2;
				zero.y = num6;
				if (RaycastSystem.Cast(itemOrigin.transform.position + itemOrigin.transform.rotation * zero, -itemOrigin.transform.forward, 5f, includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeWidgets: false, includeInvisibleObjects: true).hit.point != default(Vector3))
				{
					zero.z = itemOrigin.CubeTransform.FinalSize.z;
				}
				else
				{
					zero.z = 0f;
				}
			}
			float num7 = UnityEngine.Random.Range(fire.MinimumFireSize, fire.MaximumFireSize);
			Vector3 scale = new Vector3(num7, num7, num7);
			if (num3 < fire.ItemAreaSquaredToResizeFire)
			{
				scale = Vector3.one * Mathf.Clamp(Mathf.InverseLerp(0f, fire.ItemAreaSquaredToResizeFire, num3), fire.MinimumFireSizeForSmallItems, fire.MaximumFireSize);
			}
			list.Add(instance.PlayParticleEffectWithInstance(instance.GetParticleEffectSetting(ParticleEffectTypes.Fire), itemOrigin.transform, 0uL, 0uL, itemOrigin, 0uL, zero, scale));
		}
		BuildModeRefreshManager.IsFloorLayerVisibilityRefreshed = false;
		return list;
	}

	public void SpawnFireItem(ItemObjectRoot originItem)
	{
		ItemManager instance = ItemManager.Instance;
		Fire fire = Settings.Get<Fire>();
		if (!FireObjects.ContainsKey(originItem.LotPlacedOnGUID))
		{
			FireObjects.Add(originItem.LotPlacedOnGUID, new List<int>());
		}
		if (fire.MaximumFireObjects == FireObjects[originItem.LotPlacedOnGUID].Count)
		{
			return;
		}
		bool flag = false;
		Vector3 vector = Vector3.zero;
		ItemObjectRoot floorestItem = ItemManager.Instance.GetFloorestItem(originItem);
		for (int i = 0; i < 5; i++)
		{
			Vector2 vector2 = UnityEngine.Random.insideUnitCircle * UnityEngine.Random.Range(fire.RadiusOfSpread / 2f, fire.RadiusOfSpread);
			vector = originItem.CubeTransform.LocalPosition + new Vector3(vector2.x, 0f, vector2.y);
			vector.y = floorestItem.transform.position.y;
			if (instance.CheckOverlapBox(originItem, vector, FireFinalSize, inSameFloorRequirement: false, allowTerrain: true))
			{
				flag = true;
				break;
			}
		}
		if (!flag || !LotManager.Instance.IsPointInsideLot(originItem.LotPlacedOnGUID, vector))
		{
			return;
		}
		(RaycastHit, ColliderType, GameObject) tuple = RaycastSystem.CastAndGoThroughTerrainHoles(vector + Vector3.up, -Vector3.up, 2f, includeTerrain: true, includeFloor: true, includeWalls: false);
		if (!(tuple.Item3 == null) && (!tuple.Item3.TryGetComponent<ItemObjectRoot>(out var component) || component.PathfindingImpact == PathfindingImpact.CanBeWalkedOn) && PathfindingManager.IsPositionOnNavmesh(tuple.Item1.point))
		{
			ItemObjectRoot itemObjectRoot = instance.SpawnItemGeneric(fire.FireItemGUID, originItem.LotPlacedOnGUID);
			float num = floorestItem.transform.position.y;
			TerrainChunk component3;
			if (tuple.Item3.TryGetComponent<ZoneWallPlatformRenderer>(out var component2))
			{
				num = component2.transform.position.y;
				itemObjectRoot.FloorPlacedOn = component2.WallZonePlatform;
				itemObjectRoot.FloorPlacedOn.ItemsOnThis.Add(itemObjectRoot);
				instance.ItemOnFloorInitialize.AddUnique(itemObjectRoot);
			}
			else if (tuple.Item3.TryGetComponent<TerrainChunk>(out component3))
			{
				num = TerrainManager.Instance.GetHeightAtWorldPosition(vector);
			}
			itemObjectRoot.Layer = originItem.Layer;
			itemObjectRoot.InstanceID = InstanceIDManager.Get();
			itemObjectRoot.IsAnimated = true;
			vector = new Vector3(vector.x, num + 0.01f, vector.z);
			Quaternion quaternion = originItem.transform.rotation * Quaternion.Euler(new Vector3(0f, UnityEngine.Random.Range(0f, 359f), 0f));
			ItemCubeTransform cubeTransform = itemObjectRoot.CubeTransform;
			Vector3 localPosition = (itemObjectRoot.transform.localPosition = vector);
			cubeTransform.LocalPosition = localPosition;
			ItemCubeTransform cubeTransform2 = itemObjectRoot.CubeTransform;
			localPosition = (itemObjectRoot.transform.localEulerAngles = quaternion.eulerAngles);
			cubeTransform2.LocalRotation = localPosition;
			itemObjectRoot.transform.localScale = itemObjectRoot.CubeTransform.LocalScale;
			ItemsOnFirePerLot[originItem.LotPlacedOnGUID].Add(itemObjectRoot);
			instance.DirtyCubeTransforms.Remove(itemObjectRoot.CubeTransform);
			FireObjects[originItem.LotPlacedOnGUID].Add(itemObjectRoot.InstanceID);
		}
	}

	public bool CheckLotOnFire(ulong lotGUID)
	{
		if (ItemsOnFirePerLot.ContainsKey(lotGUID))
		{
			return ItemsOnFirePerLot[lotGUID].Count > 0;
		}
		return false;
	}
}
