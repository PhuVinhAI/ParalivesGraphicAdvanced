using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Setting;
using UnityEngine;

public class ScrollingEnvironmentManager : MonoBehaviour
{
	public class SpawnQueueItem
	{
		public ulong ScrollingEnvironmentGUID { get; set; }

		public bool Fliped { get; set; }
	}

	public class SpawnedScrollingEnvironment
	{
		public ItemObjectRoot ItemObject { get; set; }
	}

	public enum ScrollingState
	{
		Disabled,
		Running,
		Paused
	}

	public class PoissonDiscSamplingSettings
	{
		public float CenterDistanceDensityFactor = 20f;

		public int MaxIterationsBeforeRejection = 30;
	}

	public Transform PoolParent;

	public IEnumerator CurrentItemObjectSpawnPointSequence;

	public IEnumerator FullSpawnSequence;

	private float _currentXPosition;

	public bool IsRunning;

	private ItemStates itemStateSetting;

	private Surfaces surfaceSetting;

	private ItemAutoTiling autoTilingSetting;

	private int _totalSpawnedChunks;

	private int _spawnLeftBeforePause;

	public GameObjectPoolDictionary<ItemObjectRoot> _itemObjectPoolDictionary;

	public static CodeProfiler _createItemProfiler = new CodeProfiler();

	public static ScrollingEnvironmentManager Instance { get; set; }

	public Queue<IEnumerator> ItemObjectSpawnPointQueue { get; private set; } = new Queue<IEnumerator>();

	public Queue<SpawnQueueItem> ChunkSpawnQueue { get; private set; } = new Queue<SpawnQueueItem>();

	public List<SpawnedScrollingEnvironment> SpawnedScrollingEnvironments { get; private set; } = new List<SpawnedScrollingEnvironment>();

	public float CurrentXPosition => _currentXPosition;

	public ScrollingState CurrentState { get; set; }

	private void Awake()
	{
		Instance = this;
		_itemObjectPoolDictionary = new GameObjectPoolDictionary<ItemObjectRoot>(delegate(ulong key, int index)
		{
			ItemObjectRoot itemObjectRoot = CreateItem(key, Vector3.zero, Vector3.zero);
			OnItemAddedToPool(itemObjectRoot);
			return itemObjectRoot;
		}, OnItemAddedToPool);
	}

	private void Update()
	{
		if (FullSpawnSequence != null && !FullSpawnSequence.MoveNext())
		{
			Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg($"[{Time.frameCount}] Finished fully spawning scrolling environment.", "Update", 60, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
			FullSpawnSequence = null;
		}
	}

	private void OnItemAddedToPool(ItemObjectRoot root)
	{
		root.gameObject.SetActive(value: false);
		root.transform.SetParent(PoolParent, worldPositionStays: false);
	}

	public void OnUnloadGame()
	{
		DestroyAndClearAll();
	}

	public void PrefillSpawningObjectsPool()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		ScrollingEnvironment scrollingEnvironment = Settings.Get<ScrollingEnvironment>();
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>();
		ItemSpawnGroup[] itemSpawnGroups = scrollingEnvironment.ItemSpawnGroups;
		for (int i = 0; i < itemSpawnGroups.Length; i++)
		{
			ItemSpawnGroupUnit[] items = itemSpawnGroups[i].Items;
			foreach (ItemSpawnGroupUnit itemSpawnGroupUnit in items)
			{
				if (itemSpawnGroupUnit.RandomSpawnWeight > 0 && itemSpawnGroupUnit.CatalogueItem != 0L)
				{
					if (!dictionary.ContainsKey(itemSpawnGroupUnit.CatalogueItem))
					{
						dictionary[itemSpawnGroupUnit.CatalogueItem] = 0;
					}
					dictionary[itemSpawnGroupUnit.CatalogueItem] += (int)((float)itemSpawnGroupUnit.RandomSpawnWeight * itemSpawnGroupUnit.PreSpawnFactor);
				}
			}
		}
		foreach (KeyValuePair<ulong, int> item in dictionary)
		{
			_itemObjectPoolDictionary.FillTo(item.Key, item.Value);
		}
		var source = (from key in _itemObjectPoolDictionary.GetAllKeys()
			select new
			{
				Key = key,
				Count = _itemObjectPoolDictionary.GetPoolCount(key)
			}).ToList();
		var objectPerTypeInScene = (from x in GetComponentsInChildren<ItemObjectRoot>()
			group x by x.CatalogueGUID into g
			select new
			{
				Key = g.Key,
				Count = g.Count()
			}).ToList();
		string arg = string.Join("\n", source.Select(x => $"{x.Key}: {x.Count} in pool, {objectPerTypeInScene.FirstOrDefault(y => y.Key == x.Key)?.Count ?? 0} in scene"));
		stopwatch.Stop();
		Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg($"Prefilled spawning objects pool. Total objects in pool: {_itemObjectPoolDictionary.GetTotalObjectInPoolCount()} in Time taken: {stopwatch.ElapsedMilliseconds} ms\n-----\n{arg}\n-----\n", "PrefillSpawningObjectsPool", 109, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
	}

	public void Enqueue(ScrollingEnvironmentSquence scrollingEnvironmentSquence)
	{
		ScrollingEnvironmentSquenceUnit[] scrollingEnvironments = scrollingEnvironmentSquence.ScrollingEnvironments;
		foreach (ScrollingEnvironmentSquenceUnit scrollingEnvironmentSquenceUnit in scrollingEnvironments)
		{
			bool flag = false;
			Enqueue(fliped: (!scrollingEnvironmentSquenceUnit.OverideFliped) ? (UnityEngine.Random.Range(0f, 1f) <= 0.5f) : scrollingEnvironmentSquenceUnit.Fliped, scrollingEnvironmentGUID: scrollingEnvironmentSquenceUnit.ScrollingEnvironmentUnit);
		}
	}

	public void Enqueue(ulong scrollingEnvironmentGUID, bool fliped)
	{
		SpawnQueueItem item = new SpawnQueueItem
		{
			ScrollingEnvironmentGUID = scrollingEnvironmentGUID,
			Fliped = fliped
		};
		ChunkSpawnQueue.Enqueue(item);
	}

	public void FullySpawn(ScrollingEnvironmentSquence scrollingEnvironmentSquence, float scrollDistance)
	{
		Enqueue(scrollingEnvironmentSquence);
		FullSpawnSequence = FullySpawnQueues(scrollDistance);
	}

	private IEnumerator FullySpawnQueues(float scrollDistance)
	{
		int num = 10;
		while (ChunkSpawnQueue.Count > 0 && num-- > 0)
		{
			UpdateChunkSpawnQueue();
		}
		yield return null;
		yield return null;
		Stopwatch stopwatch = Stopwatch.StartNew();
		num = 1000;
		if (CurrentItemObjectSpawnPointSequence != null)
		{
			while (CurrentItemObjectSpawnPointSequence.MoveNext() && num-- > 0)
			{
			}
			CurrentItemObjectSpawnPointSequence = null;
		}
		while (ItemObjectSpawnPointQueue.Count > 0 && num-- > 0)
		{
			CurrentItemObjectSpawnPointSequence = ItemObjectSpawnPointQueue.Dequeue();
			while (CurrentItemObjectSpawnPointSequence != null && CurrentItemObjectSpawnPointSequence.MoveNext() && num-- > 0)
			{
			}
			CurrentItemObjectSpawnPointSequence = null;
		}
		stopwatch.Stop();
		Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg($"Fully spawning ItemObjectSpawnPointQueue completed in {stopwatch.ElapsedMilliseconds} ms.", "FullySpawnQueues", 177, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		yield return null;
		yield return null;
		Scroll(scrollDistance);
		PrefillSpawningObjectsPool();
	}

	public void DestroyAndClearAll()
	{
		foreach (SpawnedScrollingEnvironment spawnedScrollingEnvironment in SpawnedScrollingEnvironments)
		{
			if (spawnedScrollingEnvironment.ItemObject != null)
			{
				ItemManager.Instance.DestroyItem(spawnedScrollingEnvironment.ItemObject);
			}
		}
		SpawnedScrollingEnvironments.Clear();
		ChunkSpawnQueue.Clear();
		ItemObjectSpawnPointQueue.Clear();
		CurrentItemObjectSpawnPointSequence = null;
		FullSpawnSequence = null;
		_currentXPosition = 0f;
		CurrentState = ScrollingState.Disabled;
		_itemObjectPoolDictionary.DestroyAndClearAllPools();
		Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg("Scrolling Environment Manager: Destroyed and cleared all spawned environments and pools.", "DestroyAndClearAll", 203, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
	}

	public void Scroll(float distance)
	{
		foreach (SpawnedScrollingEnvironment spawnedScrollingEnvironment2 in SpawnedScrollingEnvironments)
		{
			if (spawnedScrollingEnvironment2.ItemObject != null)
			{
				spawnedScrollingEnvironment2.ItemObject.transform.position -= new Vector3(distance, 0f, 0f);
			}
		}
		_currentXPosition -= distance;
		ScrollingEnvironment scrollingEnvironment = Settings.Get<ScrollingEnvironment>();
		if (SpawnedScrollingEnvironments.Count <= 0)
		{
			return;
		}
		float num = scrollingEnvironment.SpawnPosition.x - scrollingEnvironment.WidthToCover;
		SpawnedScrollingEnvironment spawnedScrollingEnvironment = SpawnedScrollingEnvironments[0];
		if (!(spawnedScrollingEnvironment.ItemObject.transform.position.x < num))
		{
			return;
		}
		Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg($"Scrolling Environment Manager: Despawning environment {spawnedScrollingEnvironment.ItemObject.name} at position {spawnedScrollingEnvironment.ItemObject.transform.position.x} which is past despawn point {num}.", "Scroll", 223, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		ItemObjectSpawnPoint[] componentsInChildren = spawnedScrollingEnvironment.ItemObject.GetComponentsInChildren<ItemObjectSpawnPoint>();
		foreach (ItemObjectSpawnPoint itemObjectSpawnPoint in componentsInChildren)
		{
			foreach (ItemObjectRoot spawnedItem in itemObjectSpawnPoint._spawnedItems)
			{
				_itemObjectPoolDictionary.AddToPool(spawnedItem.CatalogueGUID, spawnedItem);
			}
			itemObjectSpawnPoint._spawnedItems.Clear();
		}
		ItemManager.Instance.DestroyItem(spawnedScrollingEnvironment.ItemObject);
		SpawnedScrollingEnvironments.RemoveAt(0);
	}

	public void UpdateChunkSpawnQueue()
	{
		ScrollingEnvironment scrollingEnvironment = Settings.Get<ScrollingEnvironment>();
		if (_currentXPosition >= scrollingEnvironment.WidthToCover)
		{
			return;
		}
		while (_currentXPosition < scrollingEnvironment.WidthToCover)
		{
			ScrollingEnvironmentUnit scrollingEnvironmentUnit = null;
			bool flag = false;
			if (ChunkSpawnQueue.Count > 0)
			{
				SpawnQueueItem spawnQueueItem = ChunkSpawnQueue.Dequeue();
				scrollingEnvironmentUnit = scrollingEnvironment.GetScrollingEnvironmentUnitByGUID(spawnQueueItem.ScrollingEnvironmentGUID);
				flag = spawnQueueItem.Fliped;
				Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg($"Scrolling Environment Manager: Dequeuing environment {scrollingEnvironmentUnit.DisplayName} with GUID {scrollingEnvironmentUnit.GUID} to spawn at position {_currentXPosition}, fliped: {flag}.", "UpdateChunkSpawnQueue", 255, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
			}
			else
			{
				List<ScrollingEnvironmentUnit> list = scrollingEnvironment.AllScrollingEnvironment.Where((ScrollingEnvironmentUnit scrollingEnvironmentUnit2) => scrollingEnvironmentUnit2.RandomSpawnWeight > 0).ToList();
				if (list.Count > 1 && SpawnedScrollingEnvironments.Count > 0)
				{
					SpawnedScrollingEnvironment lastSpawned = SpawnedScrollingEnvironments.LastOrDefault();
					_ = list.Count;
					list.RemoveAll((ScrollingEnvironmentUnit scrollingEnvironmentUnit2) => scrollingEnvironmentUnit2.CatalogueItem == lastSpawned.ItemObject.CatalogueGUID);
				}
				if (list.Count == 0)
				{
					UnityEngine.Debug.LogWarning("No items available to spawn in the scrolling environment.");
					return;
				}
				scrollingEnvironmentUnit = list[UnityEngine.Random.Range(0, list.Count)];
				flag = UnityEngine.Random.Range(0f, 1f) > 0.5f;
			}
			Vector3 vector = new Vector3(0f, flag ? 180f : 0f, 0f);
			ItemObjectRoot itemObjectRoot = CreateItem(scrollingEnvironmentUnit.CatalogueItem, scrollingEnvironment.SpawnPosition + new Vector3(_currentXPosition, 0f, 0f), vector);
			float x = itemObjectRoot.CubeTransform.FinalSize.x;
			itemObjectRoot.CubeTransform.LocalPosition += new Vector3(x / 2f, 0f, 0f);
			itemObjectRoot.transform.position = itemObjectRoot.CubeTransform.LocalPosition;
			itemObjectRoot.transform.SetParent(base.transform, worldPositionStays: true);
			itemObjectRoot.transform.rotation = Quaternion.Euler(vector);
			_totalSpawnedChunks++;
			itemObjectRoot.name = $"{_totalSpawnedChunks}-{scrollingEnvironmentUnit.DisplayName}";
			SpawnedScrollingEnvironment item = new SpawnedScrollingEnvironment
			{
				ItemObject = itemObjectRoot
			};
			SpawnedScrollingEnvironments.Add(item);
			_currentXPosition += x;
			_spawnLeftBeforePause = Settings.Get<ScrollingEnvironment>().ItemToSpawnPerFrame;
			Logger<ScrollingEnvironmentManager>.GetLogger()?.LogMsg($"Spawned Scrolling Environment: {itemObjectRoot.name}, width {x} at position {_currentXPosition} with random flip: {flag}", "UpdateChunkSpawnQueue", 298, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		}
		Physics.SyncTransforms();
	}

	public ItemObjectRoot CreateItem(ulong itemCatalogueGUID, Vector3 worldPosition, Vector3 rotation)
	{
		CatalogueItem itemByGUID = Settings.Get<Items>().GetItemByGUID(itemCatalogueGUID);
		if (itemByGUID == null)
		{
			return null;
		}
		_createItemProfiler.Start("CreateItem", "CreateItem", 322, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		ulong prefab = itemByGUID.Prefab;
		Color[] colorsForObject = SwatchManager.Instance.GetColorsForObject(itemByGUID.SwatchGroup, itemByGUID.DefaultSwatch);
		_createItemProfiler.Start("SpawnItemFromPrefab", "CreateItem", 326, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		ItemObjectRoot itemObjectRoot = ItemManager.Instance.SpawnItemFromPrefab(itemByGUID.GUID, prefab, 0uL, colorsForObject);
		_createItemProfiler.StopOneLevel();
		itemObjectRoot.InstanceID = InstanceIDManager.Get();
		itemObjectRoot.CubeTransform.LocalPosition = worldPosition;
		itemObjectRoot.CubeTransform.MinAnchor = new Vector3(0.5f, 0.5f, 0.5f);
		itemObjectRoot.CubeTransform.MaxAnchor = new Vector3(0.5f, 0.5f, 0.5f);
		itemObjectRoot.CubeTransform.LocalRotation = rotation;
		itemObjectRoot.transform.position = worldPosition;
		itemObjectRoot.transform.rotation = Quaternion.Euler(rotation);
		ItemManager.Instance.DirtyCubeTransforms.Add(itemObjectRoot.CubeTransform);
		_createItemProfiler.Start("SpawnNestedPrefabs", "CreateItem", 337, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		itemByGUID.SpawnNestedPrefabs(itemObjectRoot);
		_createItemProfiler.StopOneLevel();
		_createItemProfiler.Start("TryAddItemToLocatorAndSlot", "CreateItem", 341, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		ItemLocatorManager.Instance.TryAddItemToLocatorList(itemObjectRoot);
		_createItemProfiler.StopOneLevel();
		_createItemProfiler.Start("TryAddItemToSlot", "CreateItem", 345, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		ItemSlotManager.Instance.TryAddItemToSlotList(itemObjectRoot);
		_createItemProfiler.StopOneLevel();
		itemObjectRoot.transform.SetParent(base.transform, worldPositionStays: true);
		if (itemStateSetting == null)
		{
			itemStateSetting = Settings.Get<ItemStates>();
		}
		if (surfaceSetting == null)
		{
			surfaceSetting = Settings.Get<Surfaces>();
		}
		if (autoTilingSetting == null)
		{
			autoTilingSetting = Settings.Get<ItemAutoTiling>();
		}
		_createItemProfiler.Start("UpdateItemMaterial", "CreateItem", 354, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\LiveMode\\ScrollingEnvironmentManager.cs");
		List<UnityEngine.Object> children = itemObjectRoot.GetChildren<ItemMeshReference>();
		if (children != null)
		{
			foreach (ItemMeshReference item in children)
			{
				ItemManager.Instance.UpdateItemMaterial(item, itemStateSetting, surfaceSetting, autoTilingSetting, PlayerManager.Instance.HybridPlayer1.Player);
			}
		}
		_createItemProfiler.StopOneLevel();
		_createItemProfiler.StopOneLevel();
		return itemObjectRoot;
	}

	public ulong GetItemToSpawn(ulong itemSpawnGroupUnit)
	{
		ItemSpawnGroup itemSpawnGroupByGUID = Settings.Get<ScrollingEnvironment>().GetItemSpawnGroupByGUID(itemSpawnGroupUnit);
		if (itemSpawnGroupByGUID == null)
		{
			return 0uL;
		}
		List<ItemSpawnGroupUnit> list = itemSpawnGroupByGUID.Items.Where((ItemSpawnGroupUnit x) => x.RandomSpawnWeight > 0).ToList();
		if (list.Count == 0)
		{
			return 0uL;
		}
		int maxExclusive = list.Sum((ItemSpawnGroupUnit x) => x.RandomSpawnWeight);
		int num = UnityEngine.Random.Range(0, maxExclusive);
		int num2 = 0;
		foreach (ItemSpawnGroupUnit item in list)
		{
			num2 += item.RandomSpawnWeight;
			if (num < num2)
			{
				return item.CatalogueItem;
			}
		}
		return 0uL;
	}

	public (RandomBag<ItemSpawnGroupUnit> randomBag, float minRadius, float maxRadius) GetSpawnGroupRandomBag(ulong itemSpawnGroupUnit)
	{
		ItemSpawnGroup itemSpawnGroupByGUID = Settings.Get<ScrollingEnvironment>().GetItemSpawnGroupByGUID(itemSpawnGroupUnit);
		if (itemSpawnGroupByGUID == null)
		{
			return (randomBag: null, minRadius: float.MaxValue, maxRadius: float.MinValue);
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		List<ItemSpawnGroupUnit> list = new List<ItemSpawnGroupUnit>();
		ItemSpawnGroupUnit[] items = itemSpawnGroupByGUID.Items;
		foreach (ItemSpawnGroupUnit itemSpawnGroupUnit2 in items)
		{
			if (itemSpawnGroupUnit2.RandomSpawnWeight > 0)
			{
				if (itemSpawnGroupUnit2.PoissonDiscSamplingRadius < num)
				{
					num = itemSpawnGroupUnit2.PoissonDiscSamplingRadius;
				}
				if (itemSpawnGroupUnit2.PoissonDiscSamplingRadius > num2)
				{
					num2 = itemSpawnGroupUnit2.PoissonDiscSamplingRadius;
				}
				for (int j = 0; j < itemSpawnGroupUnit2.RandomSpawnWeight; j++)
				{
					list.Add(itemSpawnGroupUnit2);
				}
			}
		}
		RandomBag<ItemSpawnGroupUnit> randomBag = new RandomBag<ItemSpawnGroupUnit>(list);
		randomBag.Shuffle();
		return (randomBag: randomBag, minRadius: num, maxRadius: num2);
	}

	public void StartScrollingEnvironment()
	{
		if (CurrentState == ScrollingState.Disabled)
		{
			CurrentState = ScrollingState.Running;
		}
		else if (CurrentState == ScrollingState.Paused)
		{
			CurrentState = ScrollingState.Running;
		}
	}

	public void PauseScrollingEnvironment()
	{
		if (CurrentState == ScrollingState.Running)
		{
			CurrentState = ScrollingState.Paused;
		}
	}

	public void PoissonDiscSamplingSpawn(ItemObjectSpawnPoint itemObjectSpawnPoint, Transform spawnedItemParent = null)
	{
		IEnumerator item = PoissonDiscSamplingSpawnSequence(itemObjectSpawnPoint, spawnedItemParent);
		ItemObjectSpawnPointQueue.Enqueue(item);
	}

	public IEnumerator PoissonDiscSamplingSpawnSequence(ItemObjectSpawnPoint itemObjectSpawnPoint, Transform spawnedItemParent)
	{
		Vector3 size = itemObjectSpawnPoint.Item.CubeTransform.FinalSize;
		_createItemProfiler = new CodeProfiler();
		Stopwatch fullSpawnSequenceStopwatch = new Stopwatch();
		Stopwatch spawnItemsLoopStopwatch = new Stopwatch();
		Stopwatch spawnItemsPrePopStopwatch = new Stopwatch();
		Stopwatch spawnItemsPostPopStopwatch = new Stopwatch();
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch raycastStopwatch = new Stopwatch();
		Stopwatch raycastPhysicUpdateStopwatch = new Stopwatch();
		Stopwatch setSpawnedItemActiveStopwatch = new Stopwatch();
		Stopwatch raycastHitCheckStopwatch = new Stopwatch();
		Stopwatch popFromPoolStopwatch = new Stopwatch();
		fullSpawnSequenceStopwatch.Start();
		if (itemObjectSpawnPoint.randomSeed == 0)
		{
			UnityEngine.Random.InitState(UnityEngine.Random.Range(1, int.MaxValue));
		}
		else
		{
			UnityEngine.Random.InitState(itemObjectSpawnPoint.randomSeed);
		}
		PoissonDiscSamplingSettings poissongSettings = new PoissonDiscSamplingSettings
		{
			CenterDistanceDensityFactor = itemObjectSpawnPoint.CenterDensityFactor,
			MaxIterationsBeforeRejection = 20
		};
		var (randomBag, minRadius, maxRadius) = GetSpawnGroupRandomBag(itemObjectSpawnPoint.ItemSpawnGroupUnit);
		stopwatch.Start();
		List<(Vector2 position, ulong itemCatalogueGUID)> spawnPoints = GeneratePoissonPoints(randomBag, minRadius, maxRadius, new Vector2(size.x - 0.01f, size.z - 0.01f), poissongSettings);
		stopwatch.Stop();
		fullSpawnSequenceStopwatch.Stop();
		yield return null;
		fullSpawnSequenceStopwatch.Start();
		if (itemObjectSpawnPoint == null)
		{
			yield break;
		}
		raycastPhysicUpdateStopwatch.Start();
		Physics.SyncTransforms();
		raycastPhysicUpdateStopwatch.Stop();
		float scrollingPositionAtStart = _currentXPosition;
		Vector3 spawnCenter = itemObjectSpawnPoint.Item.transform.position;
		int layerMask = RaycastSystem.GenerateMask(includeTerrain: false, includeFloor: false, includeWalls: false, includeObjects: true, includeResizeWidget: false, includeUnraycastableObjects: false, includeInvisibleWalls: false, includeInvisibleFloors: false);
		int spawnCount = 0;
		spawnItemsLoopStopwatch.Start();
		foreach (var item in spawnPoints)
		{
			spawnItemsPrePopStopwatch.Start();
			float x = item.position.x - size.x / 2f;
			float z = item.position.y - size.z / 2f;
			float x2 = _currentXPosition - scrollingPositionAtStart;
			Vector3 vector = itemObjectSpawnPoint.transform.transform.rotation * new Vector3(x, 0f, z);
			Vector3 vector2 = spawnCenter + vector + new Vector3(x2, 0f, 0f);
			Vector3 origin = new Vector3(vector2.x, vector2.y + 1000f, vector2.z);
			raycastStopwatch.Start();
			RaycastHit[] array = Physics.RaycastAll(origin, Vector3.down, 2000f, layerMask);
			raycastStopwatch.Stop();
			bool flag = false;
			bool flag2 = false;
			raycastHitCheckStopwatch.Start();
			for (int i = 0; i < array.Length; i++)
			{
				RaycastHit raycastHit = array[i];
				if ((object)raycastHit.collider != null && raycastHit.collider.TryGetComponent<ItemObjectSpawnableSurface>(out var component) && (!flag || !(raycastHit.point.y <= vector2.y)))
				{
					flag = true;
					flag2 = component.BlockSpawning;
					vector2 = raycastHit.point;
				}
			}
			raycastHitCheckStopwatch.Stop();
			if (!flag)
			{
				continue;
			}
			if (flag2)
			{
				GizmosManager.Instance.DrawRay(vector2, Vector3.up, 2f, 0f, Color.yellow, 0.1f);
				continue;
			}
			spawnItemsPrePopStopwatch.Stop();
			spawnItemsPostPopStopwatch.Start();
			popFromPoolStopwatch.Start();
			var (itemObjectRoot, flag3) = _itemObjectPoolDictionary.PopWithInfo(item.itemCatalogueGUID);
			popFromPoolStopwatch.Stop();
			if (itemObjectRoot == null)
			{
				spawnItemsPostPopStopwatch.Stop();
				continue;
			}
			itemObjectRoot.transform.localPosition = vector2;
			itemObjectRoot.transform.localRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
			setSpawnedItemActiveStopwatch.Start();
			itemObjectRoot.gameObject.SetActive(value: true);
			if (spawnedItemParent != null)
			{
				itemObjectRoot.transform.SetParent(spawnedItemParent, worldPositionStays: true);
			}
			setSpawnedItemActiveStopwatch.Stop();
			if (spawnedItemParent != null)
			{
				itemObjectRoot.CubeTransform.LocalPosition = spawnedItemParent.InverseTransformPoint(vector2);
			}
			else
			{
				itemObjectRoot.CubeTransform.LocalPosition = vector2;
			}
			itemObjectSpawnPoint._spawnedItems.Add(itemObjectRoot);
			if (!flag3)
			{
				spawnCount++;
			}
			spawnItemsPostPopStopwatch.Stop();
			if (--_spawnLeftBeforePause <= 0)
			{
				spawnItemsLoopStopwatch.Stop();
				fullSpawnSequenceStopwatch.Stop();
				yield return null;
				raycastPhysicUpdateStopwatch.Start();
				Physics.SyncTransforms();
				raycastPhysicUpdateStopwatch.Stop();
				spawnItemsLoopStopwatch.Start();
				fullSpawnSequenceStopwatch.Start();
				_spawnLeftBeforePause = Settings.Get<ScrollingEnvironment>().ItemToSpawnPerFrame;
			}
		}
		Settings.Get<ScrollingEnvironment>().GetItemSpawnGroupByGUID(itemObjectSpawnPoint.ItemSpawnGroupUnit);
	}

	public List<(Vector2 position, ulong itemCatalogueGUID)> GeneratePoissonPoints(RandomBag<ItemSpawnGroupUnit> randomBag, float minRadius, float maxRadius, Vector2 regionSize, PoissonDiscSamplingSettings poissongSettings)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		SpatialGrid2D<int> spatialGrid2D = new SpatialGrid2D<int>(regionSize.x, regionSize.y, minRadius, maxRadius);
		List<(Vector2, ulong)> list = new List<(Vector2, ulong)>();
		List<Vector2> list2 = new List<Vector2>();
		Vector2 vector = new Vector2(regionSize.x / 2f, regionSize.y / 2f);
		Vector2 item = vector;
		list2.Add(item);
		for (int i = 0; i < 6; i++)
		{
			float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
			float num = UnityEngine.Random.Range(minRadius, maxRadius);
			Vector2 item2 = new Vector2(vector.x + Mathf.Cos(f) * num, vector.y + Mathf.Sin(f) * num);
			list2.Add(item2);
		}
		int num2 = 1000;
		int num3 = 5;
		while (list2.Count > 0 && num2-- > 0)
		{
			Vector2 vector2 = list2[0];
			list2.RemoveAt(0);
			int num4 = num3;
			float num5 = Mathf.Atan2(vector2.y - vector.y, vector2.x - vector.x);
			float f2 = (vector2.x - vector.x) / regionSize.x;
			float num6 = Mathf.Max(b: Mathf.Abs((vector2.y - vector.y) / regionSize.y), a: Mathf.Abs(f2)) * poissongSettings.CenterDistanceDensityFactor;
			for (int j = 0; j < poissongSettings.MaxIterationsBeforeRejection; j++)
			{
				ItemSpawnGroupUnit next = randomBag.GetNext();
				float f3 = num5 + UnityEngine.Random.Range(-(float)Math.PI / 2f, (float)Math.PI / 2f);
				Vector2 normalized = new Vector2(Mathf.Cos(f3), Mathf.Sin(f3)).normalized;
				float num7 = next.PoissonDiscSamplingRadius + num6;
				float num8 = num7 + UnityEngine.Random.Range(0f, num7);
				Vector2 vector3 = vector2 + normalized * num8;
				if (spatialGrid2D.AddIfOpen(list.Count, vector3.x, vector3.y, num7))
				{
					list2.Add(vector3);
					if (next.CatalogueItem != 0)
					{
						list.Add((vector3, next.CatalogueItem));
					}
					num4--;
					if (num4 <= 0)
					{
						break;
					}
				}
			}
		}
		stopwatch.Stop();
		_ = stopwatch.ElapsedTicks;
		return list;
	}

	private bool IsValid(Vector2 candidate, Vector2 regionSize, float cellSize, List<Vector2> points, int[,] grid)
	{
		if (candidate.x < 0f || candidate.x >= regionSize.x || candidate.y < 0f || candidate.y >= regionSize.y)
		{
			return false;
		}
		int num = Mathf.FloorToInt(candidate.x / cellSize);
		int num2 = Mathf.FloorToInt(candidate.y / cellSize);
		int num3 = Mathf.Max(0, num - 2);
		int num4 = Mathf.Max(0, num2 - 2);
		int num5 = Mathf.Min(grid.GetLength(0) - 1, num + 2);
		int num6 = Mathf.Min(grid.GetLength(1) - 1, num2 + 2);
		for (int i = num3; i <= num5; i++)
		{
			for (int j = num4; j <= num6; j++)
			{
				if (grid[i, j] != -1 && Vector2.SqrMagnitude(points[grid[i, j]] - candidate) < cellSize * cellSize)
				{
					return false;
				}
			}
		}
		return true;
	}
}
