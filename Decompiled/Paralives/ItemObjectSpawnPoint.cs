using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Setting;
using UnityEngine;

public class ItemObjectSpawnPoint : ItemObjectComponent
{
	public enum ItemObjectSpawnPointType
	{
		Always,
		Single,
		SingleFromGroup,
		PoissonDiscSampling
	}

	[AutoGUID]
	public ulong GUID;

	public ItemObjectSpawnPointType SpawnType = ItemObjectSpawnPointType.Single;

	[Tooltip("Random chance to spawn this item. A value of 0 makes it not spawn. A value of 100 makes it always spawn.")]
	[VisibilityBasedOnEnumField("SpawnType", new int[] { 1, 2 }, false, false)]
	public float ItemSpawnChance;

	[VisibilityBasedOnEnumField("SpawnType", new int[] { 0, 1 }, false, false)]
	[SettingItemReference(typeof(Items), "AllItems", true)]
	public ulong ItemToSpawn;

	[VisibilityBasedOnEnumField("SpawnType", new int[] { 2, 3 }, false, false)]
	[SettingItemReference(typeof(ScrollingEnvironment), "ItemSpawnGroups", true)]
	public ulong ItemSpawnGroupUnit;

	[Tooltip("A value of 0 will have no effect and items will be spreaded. Higher values will make items more dense in the center of the spawn area.")]
	[VisibilityBasedOnEnumField("SpawnType", new int[] { 3 }, false, false)]
	public float CenterDensityFactor;

	[Tooltip("The random seed used for generation. If set to 0, each generation is going to be random. Other values should produce the same results each time.")]
	[VisibilityBasedOnEnumField("SpawnType", new int[] { 3 }, false, false)]
	public int randomSeed;

	[NonSerialized]
	public List<ItemObjectRoot> _spawnedItems = new List<ItemObjectRoot>();

	private IEnumerator _currentItemObjectSpawnPointSequence;

	public bool DEBUGRegenerate;

	public bool DEBUGChangeSeedAndRegenerate;

	private void ClearAllItems()
	{
		foreach (ItemObjectRoot spawnedItem in _spawnedItems)
		{
			if ((bool)spawnedItem && spawnedItem != null)
			{
				Collider[] componentsInChildren = spawnedItem.GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
				ItemManager.Instance.DestroyItem(spawnedItem);
			}
		}
		_spawnedItems.Clear();
	}

	private void OnDestroy()
	{
		ClearAllItems();
	}

	private void Start()
	{
		if (!SavedGameManager.Instance.HasLoadedSavedGame || PlayerManager.Instance.HybridPlayer1.Player.State == GameStates.PrefabEditor)
		{
			return;
		}
		ItemCubeTransform component = GetComponent<ItemCubeTransform>();
		Vector3 localScale = component.LocalScale;
		component.Size = new Vector3(component.Size.x * localScale.x, component.Size.y * localScale.y, component.Size.z * localScale.z);
		component.LocalScale = Vector3.one;
		base.transform.localScale = Vector3.one;
		switch (SpawnType)
		{
		case ItemObjectSpawnPointType.Always:
		{
			ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(ItemToSpawn, Vector3.zero, Quaternion.identity.eulerAngles);
			if (itemObjectRoot != null)
			{
				itemObjectRoot.transform.SetParent(base.transform, worldPositionStays: true);
				_spawnedItems.Add(itemObjectRoot);
			}
			break;
		}
		case ItemObjectSpawnPointType.Single:
			if (ItemSpawnChance >= 100f || UnityEngine.Random.Range(0f, 100f) >= ItemSpawnChance)
			{
				ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(ItemToSpawn, Vector3.zero, Quaternion.identity.eulerAngles);
				if (itemObjectRoot != null)
				{
					itemObjectRoot.transform.SetParent(base.transform, worldPositionStays: false);
					_spawnedItems.Add(itemObjectRoot);
				}
			}
			break;
		case ItemObjectSpawnPointType.SingleFromGroup:
			if (ItemSpawnChance >= 100f || UnityEngine.Random.Range(0f, 100f) >= ItemSpawnChance)
			{
				ulong itemToSpawn = ScrollingEnvironmentManager.Instance.GetItemToSpawn(ItemSpawnGroupUnit);
				ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(itemToSpawn, Vector3.zero, Quaternion.identity.eulerAngles);
				if (itemObjectRoot != null)
				{
					itemObjectRoot.transform.SetParent(base.transform, worldPositionStays: false);
					_spawnedItems.Add(itemObjectRoot);
				}
			}
			break;
		case ItemObjectSpawnPointType.PoissonDiscSampling:
			ScrollingEnvironmentManager.Instance.PoissonDiscSamplingSpawn(this, base.transform);
			break;
		}
	}

	private void Update()
	{
		if (PlayerManager.Instance.HybridPlayer1.Player.State != GameStates.PrefabEditor)
		{
			return;
		}
		if (DEBUGRegenerate)
		{
			DEBUGRegenerate = false;
			_currentItemObjectSpawnPointSequence = null;
			ClearAllItems();
		}
		if (DEBUGChangeSeedAndRegenerate)
		{
			DEBUGChangeSeedAndRegenerate = false;
			randomSeed = UnityEngine.Random.Range(1, int.MaxValue);
			_currentItemObjectSpawnPointSequence = null;
			ClearAllItems();
		}
		if (_currentItemObjectSpawnPointSequence != null)
		{
			if (!_currentItemObjectSpawnPointSequence.MoveNext())
			{
				_currentItemObjectSpawnPointSequence = null;
			}
			return;
		}
		if (_spawnedItems.Count > 0)
		{
			if (SpawnType >= ItemObjectSpawnPointType.PoissonDiscSampling)
			{
				return;
			}
			{
				foreach (ItemObjectRoot spawnedItem in _spawnedItems)
				{
					spawnedItem.transform.position = base.transform.position;
					spawnedItem.transform.rotation = Quaternion.Euler(base.transform.rotation.eulerAngles);
				}
				return;
			}
		}
		switch (SpawnType)
		{
		case ItemObjectSpawnPointType.Always:
		{
			ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(ItemToSpawn, base.transform.position, base.transform.rotation.eulerAngles);
			if (itemObjectRoot != null)
			{
				_spawnedItems.Add(itemObjectRoot);
			}
			break;
		}
		case ItemObjectSpawnPointType.Single:
			if (ItemToSpawn != 0)
			{
				ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(ItemToSpawn, base.transform.position, base.transform.rotation.eulerAngles);
				if (itemObjectRoot != null)
				{
					_spawnedItems.Add(itemObjectRoot);
				}
			}
			break;
		case ItemObjectSpawnPointType.SingleFromGroup:
		{
			if (ItemSpawnGroupUnit == 0)
			{
				break;
			}
			ulong itemToSpawn = ScrollingEnvironmentManager.Instance.GetItemToSpawn(ItemSpawnGroupUnit);
			if (itemToSpawn != 0)
			{
				ItemObjectRoot itemObjectRoot = ScrollingEnvironmentManager.Instance.CreateItem(itemToSpawn, base.transform.position, base.transform.rotation.eulerAngles);
				if (itemObjectRoot != null)
				{
					_spawnedItems.Add(itemObjectRoot);
				}
			}
			break;
		}
		case ItemObjectSpawnPointType.PoissonDiscSampling:
			_currentItemObjectSpawnPointSequence = ScrollingEnvironmentManager.Instance.PoissonDiscSamplingSpawnSequence(this, null);
			break;
		}
	}

	public override void SerializeComponentData(StringBuilder yaml)
	{
		yaml.AppendLine("ItemObjectSpawnPoint:");
		if (GUID != 0L)
		{
			yaml.AppendLine(" GUID:" + GUID);
		}
		if (SpawnType != ItemObjectSpawnPointType.Always)
		{
			yaml.AppendLine(" SpawnType:" + SpawnType);
		}
		if (ItemToSpawn != 0L)
		{
			yaml.AppendLine(" ItemToSpawn:" + ItemToSpawn);
		}
		if (ItemSpawnChance != 0f)
		{
			yaml.AppendLine(" ItemSpawnChance:" + ItemSpawnChance);
		}
		if (ItemSpawnGroupUnit != 0L)
		{
			yaml.AppendLine(" ItemSpawnGroupUnit:" + ItemSpawnGroupUnit);
		}
		if (CenterDensityFactor != 0f)
		{
			yaml.AppendLine(" CenterDensityFactor:" + CenterDensityFactor);
		}
		if (randomSeed != 0)
		{
			yaml.AppendLine(" randomSeed:" + randomSeed);
		}
	}

	public override void DeserializeComponentData(List<(string, string)> lines)
	{
		for (int i = 0; i < lines.Count; i++)
		{
			string text;
			(text, base.Value) = lines[i];
			switch (text)
			{
			case " GUID":
				Put(ref GUID);
				break;
			case " SpawnType":
				SpawnType = EnumService.Parse<ItemObjectSpawnPointType>(base.Value);
				break;
			case " ItemToSpawn":
				Put(ref ItemToSpawn);
				break;
			case " ItemSpawnChance":
				Put(ref ItemSpawnChance);
				break;
			case " ItemSpawnGroupUnit":
				Put(ref ItemSpawnGroupUnit);
				break;
			case " CenterDensityFactor":
				Put(ref CenterDensityFactor);
				break;
			case " randomSeed":
				Put(ref randomSeed);
				break;
			}
		}
	}
}
