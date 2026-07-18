using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class RaycastSystem : ParaSystemBase
{
	public override void UpdateForPlayer(Player player)
	{
		HybridReferences instance = HybridReferences.Instance;
		player.CurrentObjectRaycastMeshColliderType = ColliderType.None;
		player.CurrentRaycastCharacterVisual = null;
		player.HasRaycastObject = false;
		player.RaycastGameObject = null;
		player.CurrentRaycastCharacterNearerThanItem = false;
		Ray ray = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.ScreenPointToRay(CursorManager.Instance.MouseLockedInPlace ? ((Vector3)CursorManager.Instance.MouseLockedPosition) : Input.mousePosition);
		bool flag = player.State == GameStates.CharacterCreator || player.State == GameStates.Photo;
		if (flag && CharacterManager.Instance.LoadedCharacterVisuals.Count > 0)
		{
			RaycastCharacter(player, ray);
		}
		int num = ((!flag) ? (1 << LayerMask.NameToLayer("CharacterVisual")) : 0);
		int layerMask = UnityLayersManager.Instance.RaycastLayerMask | num;
		Physics.Raycast(ray, out var hitInfo, 1000f, layerMask);
		if (hitInfo.collider != null)
		{
			RaycastTarget component = hitInfo.collider.GetComponent<RaycastTarget>();
			if (component != null)
			{
				if (component.ColliderType == ColliderType.Terrain && CheckIfTerrainHole(hitInfo))
				{
					Physics.Raycast(ray, out hitInfo, 1000f, UnityLayersManager.Instance.RaycastLayerMask ^ (1 << UnityLayersManager.Instance.GameObjects.Terrain));
					if (hitInfo.collider != null)
					{
						component = hitInfo.collider.GetComponent<RaycastTarget>();
					}
				}
				instance.DebugPositionWidget.SetPosition(hitInfo.point);
				player.CurrentObjectRaycastMeshColliderType = component.ColliderType;
				if (component.ColliderType == ColliderType.Object)
				{
					player.CurrentlyRaycastItemInstanceID = component.RaycastObject.GetComponent<ItemObjectRoot>().InstanceID;
				}
				if (component.ColliderType == ColliderType.Character)
				{
					if (!flag)
					{
						ulong characterGUID = ulong.Parse(component.transform.name);
						player.CurrentRaycastCharacterVisual = CharacterManager.Instance.GetLoadedCharacterVisual(characterGUID);
						player.CurrentCharacterRaycastWorldPosition = hitInfo.point;
						player.RaycastHitCollider = null;
					}
				}
				else
				{
					player.CurrentObjectRaycastWorldPosition = hitInfo.point;
					player.RaycastHitCollider = (MeshCollider)hitInfo.collider;
					player.RaycastGameObject = component.RaycastObject;
					player.HasRaycastObject = true;
					player.RaycastHitTriangleIndex = hitInfo.triangleIndex;
				}
			}
		}
		else
		{
			HybridReferences.Instance.DebugPositionWidget.Hide();
		}
		if (player.CurrentRaycastCharacterVisual != null && player.RaycastGameObject != null)
		{
			float num2 = Vector3.Distance(ray.origin, player.CurrentCharacterRaycastWorldPosition);
			float num3 = Vector3.Distance(ray.origin, player.CurrentObjectRaycastWorldPosition);
			player.CurrentRaycastCharacterNearerThanItem = num2 < num3;
		}
	}

	private void RaycastCharacter(Player player, Ray ray)
	{
		RaycastHitRenderer hitInfo;
		if (player.State == GameStates.CharacterCreator)
		{
			if (SuperRaycast.Raycast(ray, GetRendererFromCharacterVisual(PlayerManager.Instance.GetHybridPlayer(player.PlayerIndex).CharacterVisualInEdition), out hitInfo))
			{
				player.CurrentCharacterRaycastWorldPosition = hitInfo.point;
				player.CurrentRaycastCharacterVisual = hitInfo.gameObject.GetComponentInParent<CharacterVisual>();
				player.CurrentCharacterUVCoords = hitInfo.uv;
			}
		}
		else if (player.State == GameStates.Photo)
		{
			Renderer[] renderers = UI.Get<UIPhotoMode>(player.PlayerIndex).GetRenderers();
			if (SuperRaycast.Raycast(ray, renderers, out hitInfo))
			{
				player.CurrentCharacterRaycastWorldPosition = hitInfo.point;
				player.CurrentRaycastCharacterVisual = hitInfo.gameObject.GetComponentInParent<CharacterVisual>();
				player.CurrentCharacterUVCoords = hitInfo.uv;
			}
		}
	}

	public static bool CheckIfTerrainHole(RaycastHit hit)
	{
		TerrainChunkItem terrainChunkAtWorldPosition = TerrainManager.Instance.Chunks.GetTerrainChunkAtWorldPosition(hit.point);
		if (terrainChunkAtWorldPosition == null)
		{
			return false;
		}
		AssetTerrainChunkData assetData = terrainChunkAtWorldPosition.AssetData;
		if (assetData == null)
		{
			return false;
		}
		Texture2D terrainHeightMapTexture = assetData.TerrainHeightMapTexture;
		if (terrainHeightMapTexture == null)
		{
			return false;
		}
		Texture2D terrainFirstFloorUnderGroundTexture = assetData.TerrainFirstFloorUnderGroundTexture;
		if (terrainFirstFloorUnderGroundTexture == null)
		{
			return false;
		}
		Vector2 textureCoord = hit.textureCoord;
		textureCoord.x *= terrainHeightMapTexture.width;
		textureCoord.y *= terrainHeightMapTexture.height;
		Color pixel = terrainHeightMapTexture.GetPixel((int)textureCoord.x, (int)textureCoord.y);
		return terrainFirstFloorUnderGroundTexture.GetPixel((int)textureCoord.x, (int)textureCoord.y).r < pixel.r;
	}

	private Renderer GetRendererFromCharacterVisual(CharacterVisual character)
	{
		if (character == null)
		{
			return null;
		}
		AssetCharacter character2 = AssetManager.Instance.GetCharacter(character.CharacterGUID);
		if (character2 == null)
		{
			return null;
		}
		AssetCharacterVisual visual = character2.Visual;
		if (visual == null)
		{
			return null;
		}
		AssetCharacterVisualData data = visual.Data;
		if (data == null)
		{
			return null;
		}
		if (data.MeshStatus != CharacterVisualComponentUpdateStatus.Idle)
		{
			data.WaitToBeRaycast = true;
			return null;
		}
		if (data.WaitToBeRaycast)
		{
			data.WaitToBeRaycast = false;
			return null;
		}
		return character.Renderer;
	}

	public static (RaycastHit hit, ColliderType type, GameObject gameObject) Cast(Vector3 origin, Vector3 direction, float distance = 1f, bool includeTerrain = true, bool includeFloor = true, bool includeWalls = true, bool includeObjects = true, bool includeWidgets = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		RaycastHit item = default(RaycastHit);
		ColliderType item2 = ColliderType.None;
		GameObject item3 = null;
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		Physics.Raycast(new Ray(origin, direction), out var hitInfo, distance, layerMask);
		if (hitInfo.collider != null)
		{
			RaycastTarget component = hitInfo.collider.GetComponent<RaycastTarget>();
			if (component != null)
			{
				item = hitInfo;
				item3 = component.RaycastObject;
				item2 = component.ColliderType;
			}
		}
		return (hit: item, type: item2, gameObject: item3);
	}

	public static (RaycastHit hit, ColliderType type, GameObject gameObject) CastAndGoThroughTerrainHoles(Vector3 origin, Vector3 direction, float distance = 1f, bool includeTerrain = true, bool includeFloor = true, bool includeWalls = true, bool includeObjects = true, bool includeWidgets = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		var (raycastHit, colliderType, item) = Cast(origin, direction, distance, includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		if (colliderType == ColliderType.Terrain && CheckIfTerrainHole(raycastHit))
		{
			(raycastHit, colliderType, item) = Cast(origin, direction, distance, includeTerrain: false, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		}
		return (hit: raycastHit, type: colliderType, gameObject: item);
	}

	public static (float3, float3, ColliderType, GameObject[] gameObjects) CastAll(Vector3 origin, Vector3 direction, float distance = 1f, bool includeTerrain = true, bool includeFloor = true, bool includeWalls = true, bool includeObjects = true, bool includeWidgets = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		float3 item = float3.zero;
		float3 item2 = float3.zero;
		ColliderType item3 = ColliderType.None;
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		RaycastHit[] array = Physics.RaycastAll(new Ray(origin, direction), distance, layerMask);
		GameObject[] array2 = new GameObject[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider != null)
			{
				RaycastTarget component = raycastHit.collider.GetComponent<RaycastTarget>();
				if (component != null)
				{
					item = raycastHit.point;
					item2 = raycastHit.normal;
					array2[i] = component.RaycastObject;
					item3 = component.ColliderType;
				}
			}
		}
		return (item, item2, item3, gameObjects: array2);
	}

	public static (float3 point, float3 normal, ColliderType colliderType, GameObject gameObject)[] CastAllGetAll(Vector3 origin, Vector3 direction, float distance = 1f, bool includeTerrain = true, bool includeFloor = true, bool includeWalls = true, bool includeObjects = true, bool includeWidgets = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		RaycastHit[] array = Physics.RaycastAll(new Ray(origin, direction), distance, layerMask);
		(float3, float3, ColliderType, GameObject)[] array2 = new(float3, float3, ColliderType, GameObject)[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider != null)
			{
				RaycastTarget component = raycastHit.collider.GetComponent<RaycastTarget>();
				if (component != null)
				{
					array2[i].Item1 = raycastHit.point;
					array2[i].Item2 = raycastHit.normal;
					array2[i].Item3 = component.ColliderType;
					array2[i].Item4 = component.RaycastObject;
				}
			}
		}
		return array2;
	}

	public static (RaycastHit hit, ColliderType type, GameObject gameObject) ScreenCastAndGoThroughTerrain(Vector3 screenPosition, bool includeTerrain = false, bool includeFloor = false, bool includeWalls = false, bool includeObjects = false, bool includeWidgets = false, Vector3 rayOffset = default(Vector3), bool hitBackfaces = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		var (raycastHit, colliderType, item) = ScreenCast(screenPosition, includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, rayOffset, hitBackfaces, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		if (colliderType == ColliderType.Terrain && CheckIfTerrainHole(raycastHit))
		{
			(raycastHit, colliderType, item) = ScreenCast(screenPosition, includeTerrain: false, includeFloor, includeWalls, includeObjects, includeWidgets, rayOffset, hitBackfaces, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		}
		return (hit: raycastHit, type: colliderType, gameObject: item);
	}

	public static (RaycastHit hit, ColliderType type, GameObject gameObject) ScreenCast(Vector3 screenPosition, bool includeTerrain = false, bool includeFloor = false, bool includeWalls = false, bool includeObjects = false, bool includeWidgets = false, Vector3 rayOffset = default(Vector3), bool hitBackfaces = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		Physics.SyncTransforms();
		ColliderType item = ColliderType.None;
		GameObject item2 = null;
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		Physics.queriesHitBackfaces = hitBackfaces;
		Ray ray = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.ScreenPointToRay(screenPosition);
		ray.origin += rayOffset;
		Physics.Raycast(ray, out var hitInfo, 1000f, layerMask);
		Physics.queriesHitBackfaces = queriesHitBackfaces;
		if (hitInfo.collider != null)
		{
			RaycastTarget component = hitInfo.collider.GetComponent<RaycastTarget>();
			if (component != null)
			{
				item2 = component.RaycastObject;
				item = component.ColliderType;
			}
		}
		return (hit: hitInfo, type: item, gameObject: item2);
	}

	public static List<(RaycastHit hit, ColliderType type, GameObject gameObject)> ScreenCastAll(Vector3 screenPosition, bool includeTerrain = false, bool includeFloor = false, bool includeWalls = false, bool includeObjects = false, bool includeWidgets = false, Vector3 rayOffset = default(Vector3), bool hitBackfaces = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false, float distance = 1000f)
	{
		Physics.SyncTransforms();
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, includeWidgets, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		bool queriesHitBackfaces = Physics.queriesHitBackfaces;
		Physics.queriesHitBackfaces = hitBackfaces;
		Ray ray = PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.ScreenPointToRay(screenPosition);
		ray.origin += rayOffset;
		RaycastHit[] array = Physics.RaycastAll(ray, distance, layerMask);
		Physics.queriesHitBackfaces = queriesHitBackfaces;
		List<(RaycastHit, ColliderType, GameObject)> list = new List<(RaycastHit, ColliderType, GameObject)>();
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit item = array2[i];
			if (item.collider != null)
			{
				RaycastTarget component = item.collider.GetComponent<RaycastTarget>();
				if (component != null)
				{
					list.Add((item, component.ColliderType, component.RaycastObject));
				}
			}
		}
		list.Sort(((RaycastHit hit, ColliderType type, GameObject gameObject) a, (RaycastHit hit, ColliderType type, GameObject gameObject) b) => a.hit.distance.CompareTo(b.hit.distance));
		return list;
	}

	public static List<GameObject> CastAll(Vector3 screenPosition, bool includeTerrain = true, bool includeFloor = true, bool includeWalls = true, bool includeObjects = true, bool inclideResizeWidget = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		List<GameObject> list = new List<GameObject>();
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, inclideResizeWidget, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		RaycastHit[] array = Physics.RaycastAll(PlayerManager.Instance.HybridPlayer1.HybridCamera.Camera.ScreenPointToRay(screenPosition), 1000f, layerMask);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].collider != null)
			{
				RaycastTarget component = array[i].collider.GetComponent<RaycastTarget>();
				if (component != null)
				{
					list.Add(component.RaycastObject);
				}
			}
		}
		return list;
	}

	public static (List<float3> points, List<float3> normals, List<ColliderType> colliders, List<GameObject> gameObjects) BoxCastAll(Vector3 origin, Vector3 direction, Vector3 halfExtends, Quaternion rotation, float maxDistance, bool includeTerrain = true, bool includeFloor = true, bool includeWalls = true, bool includeObjects = true, bool includeResizeWidget = false, bool includeInvisibleObjects = false, bool includeInvisibleWalls = false, bool includeInvisibleFloors = false)
	{
		List<float3> list = new List<float3>();
		List<float3> list2 = new List<float3>();
		List<ColliderType> list3 = new List<ColliderType>();
		List<GameObject> list4 = new List<GameObject>();
		int layerMask = GenerateMask(includeTerrain, includeFloor, includeWalls, includeObjects, includeResizeWidget, includeInvisibleObjects, includeInvisibleWalls, includeInvisibleFloors);
		RaycastHit[] array = Physics.BoxCastAll(origin, halfExtends, direction, rotation, maxDistance, layerMask);
		for (int i = 0; i < array.Length; i++)
		{
			RaycastHit raycastHit = array[i];
			if (raycastHit.collider != null)
			{
				RaycastTarget component = raycastHit.collider.GetComponent<RaycastTarget>();
				if (component != null)
				{
					list.Add(raycastHit.point);
					list2.Add(raycastHit.normal);
					list4.Add(component.RaycastObject);
					list3.Add(component.ColliderType);
				}
			}
		}
		return (points: list, normals: list2, colliders: list3, gameObjects: list4);
	}

	public static int GenerateMask(bool includeTerrain, bool includeFloor, bool includeWalls, bool includeObjects, bool includeResizeWidget, bool includeUnraycastableObjects, bool includeInvisibleWalls, bool includeInvisibleFloors)
	{
		UnityLayersManager.GameObjectsLayers gameObjects = UnityLayersManager.Instance.GameObjects;
		int num = 0;
		if (includeWalls)
		{
			num |= 1 << gameObjects.Wall;
		}
		if (includeFloor)
		{
			num |= 1 << gameObjects.Floor;
		}
		if (includeObjects)
		{
			num |= (1 << gameObjects.Object) | (1 << gameObjects.ObjectWithStencilBufferHole) | (1 << gameObjects.AfterStencilBuffer);
		}
		if (includeTerrain)
		{
			num |= 1 << gameObjects.Terrain;
		}
		if (includeResizeWidget)
		{
			num |= 1 << gameObjects.ResizeWidget;
		}
		if (includeUnraycastableObjects)
		{
			num |= 1 << gameObjects.ObjectUnraycastable;
		}
		if (includeInvisibleWalls)
		{
			num |= 1 << gameObjects.WallInvisible;
		}
		if (includeInvisibleFloors)
		{
			num |= 1 << gameObjects.FloorInvisible;
		}
		return num;
	}
}
