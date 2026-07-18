using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ItemFadingManager : MonoBehaviour
{
	public readonly Dictionary<int, ItemFading> ItemsFade = new Dictionary<int, ItemFading>();

	public GameObjectPool<ItemFadeMonobehaviour> FadeCopiesPool;

	public List<int> ItemInstanceIDToIgnore = new List<int>();

	public static ItemFadingManager Instance { get; private set; }

	private static ItemFadeMonobehaviour CreateNewPooledMeshRenderer(int index)
	{
		GameObject obj = new GameObject("FadeCopy " + index);
		obj.gameObject.SetActive(value: false);
		obj.transform.SetParent(Instance.transform);
		MeshFilter meshFilter = obj.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		Object.DestroyImmediate(meshRenderer.material);
		meshRenderer.material = null;
		ItemFadeMonobehaviour itemFadeMonobehaviour = obj.AddComponent<ItemFadeMonobehaviour>();
		itemFadeMonobehaviour.MeshFilter = meshFilter;
		itemFadeMonobehaviour.MeshRenderer = meshRenderer;
		itemFadeMonobehaviour.Materials = new Material[0];
		return itemFadeMonobehaviour;
	}

	private static void OnAddToPoolMeshRenderer(ItemFadeMonobehaviour itemFadeMonobehaviour)
	{
		itemFadeMonobehaviour.gameObject.SetActive(value: false);
		itemFadeMonobehaviour.MeshFilter.mesh = null;
		itemFadeMonobehaviour.MeshRenderer.material = null;
		Material[] materials = itemFadeMonobehaviour.Materials;
		for (int i = 0; i < materials.Length; i++)
		{
			Object.DestroyImmediate(materials[i]);
		}
		itemFadeMonobehaviour.Materials = new Material[0];
	}

	private void Awake()
	{
		Instance = this;
		FadeCopiesPool = new GameObjectPool<ItemFadeMonobehaviour>(CreateNewPooledMeshRenderer, OnAddToPoolMeshRenderer);
	}

	public void OnUnloadGame()
	{
		foreach (ItemFading value in ItemsFade.Values)
		{
			ItemFadeMonobehaviour[] fadeCopies = value.FadeCopies;
			foreach (ItemFadeMonobehaviour objectToAdd in fadeCopies)
			{
				FadeCopiesPool.AddToPool(objectToAdd);
			}
		}
		ItemsFade.Clear();
	}

	private void OnDrawGizmos()
	{
		_ = Application.isPlaying;
	}

	public void UpdateLastFrameHitTime(ItemObjectRoot itemObjectRoot, float hitTime, bool isNearEndOfFadeDistance)
	{
		if (ItemsFade.TryGetValue(itemObjectRoot.InstanceID, out var value))
		{
			value.LastHitTime = hitTime;
		}
		else if (!isNearEndOfFadeDistance)
		{
			ItemsFade.Add(itemObjectRoot.InstanceID, new ItemFading
			{
				ItemObjectRoot = itemObjectRoot,
				LastHitTime = hitTime
			});
		}
	}
}
