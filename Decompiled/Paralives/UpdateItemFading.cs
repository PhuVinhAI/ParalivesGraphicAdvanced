using System;
using System.Collections.Generic;
using System.Linq;
using Setting;
using UnityEngine;

public class UpdateItemFading : ParaSystemBase
{
	public static CodeProfiler UpdateProfiler { get; }

	public override void Update()
	{
		ItemFadingManager instance = ItemFadingManager.Instance;
		Settings.Get<FreeCamera>();
		List<int> list = new List<int>();
		ItemFadingPresets itemFadingPresetsByGuid = Settings.Get<FreeCamera>().GetItemFadingPresetsByGuid(Settings.Get<Accessibility>().ItemFading);
		UpdateProfiler?.Reset();
		UpdateProfiler?.Start("UpdateItemFading", "Update", 21, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		foreach (KeyValuePair<int, ItemFading> item in instance.ItemsFade)
		{
			if (item.Value.State switch
			{
				ItemFading.States.Idle => StartFadeOut(item.Value), 
				ItemFading.States.WaitingAFrameForDirtyHover => UpdateWaitingAFrameForDirtyHover(item.Value, instance, itemFadingPresetsByGuid), 
				ItemFading.States.FadeOut => UpdateFadeOut(item.Value, itemFadingPresetsByGuid), 
				ItemFading.States.Invisible => UpdateInvisible(item.Value, itemFadingPresetsByGuid), 
				ItemFading.States.FadeIn => UpdateFadeIn(item.Value, itemFadingPresetsByGuid), 
				_ => throw new ArgumentOutOfRangeException(), 
			})
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			instance.ItemsFade.Remove(item2);
		}
		UpdateProfiler?.StopOneLevel();
		CodeProfiler updateProfiler = UpdateProfiler;
		if (updateProfiler != null && updateProfiler.GetTotalMilliseconds() > 0.1f)
		{
			UpdateProfiler?.PrintAll();
		}
	}

	private void PrintItemFadesDictionnary(Dictionary<int, ItemFading> itemsFade)
	{
		string text = $"ItemsFade {itemsFade.Count}: \n";
		foreach (KeyValuePair<int, ItemFading> item in itemsFade)
		{
			string text2 = "";
			if (item.Value.FadeCopies != null)
			{
				text2 = string.Join(", ", item.Value.FadeCopies.Select((ItemFadeMonobehaviour x) => x.name).ToArray());
			}
			text += $"{item.Key} {item.Value.ItemObjectRoot.name}: {item.Value.State} , {text2}\n ";
		}
		Debug.Log(text);
	}

	private bool StartFadeOut(ItemFading itemFading)
	{
		UpdateProfiler?.Start("StartFadeOut", "StartFadeOut", 65, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		MeshRenderer[] componentsInChildren = itemFading.ItemObjectRoot.GetComponentsInChildren<MeshRenderer>();
		if (itemFading.ItemObjectRoot.InvisibleBecauseOfLayers)
		{
			itemFading.State = ItemFading.States.Invisible;
			itemFading.FadeCopies = new ItemFadeMonobehaviour[0];
			UpdateProfiler?.StopOneLevel();
			return false;
		}
		itemFading.ItemObjectRoot.gameObject.layer = UnityLayersManager.Instance.GameObjects.ObjectUnraycastable;
		if (PlayerManager.Instance.HybridPlayer1.Player.ItemHovered == itemFading.ItemObjectRoot)
		{
			PlayerManager.Instance.HybridPlayer1.Player.ItemHovered = null;
			foreach (ItemMeshReference child in itemFading.ItemObjectRoot.GetChildren<ItemMeshReference>())
			{
				ItemManager.Instance.DirtyMaterials.AddUnique(child);
			}
		}
		MeshRenderer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = UnityLayersManager.Instance.GameObjects.ObjectUnraycastable;
		}
		itemFading.State = ItemFading.States.WaitingAFrameForDirtyHover;
		UpdateProfiler?.StopOneLevel();
		return false;
	}

	private bool UpdateWaitingAFrameForDirtyHover(ItemFading itemFading, ItemFadingManager itemFadingManager, ItemFadingPresets itemFadingUnit)
	{
		UpdateProfiler?.Start("UpdateWaitingAFrameForDirtyHover", "UpdateWaitingAFrameForDirtyHover", 97, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		MeshRenderer[] componentsInChildren = itemFading.ItemObjectRoot.GetComponentsInChildren<MeshRenderer>();
		itemFading.ItemObjectRoot.ShadowsOnlyBecauseOfItemFade = true;
		ItemManager.Instance.DirtyVisibilities.AddUnique(itemFading.ItemObjectRoot);
		List<ItemFadeMonobehaviour> list = new List<ItemFadeMonobehaviour>();
		UpdateProfiler?.Start("CreateFadeCopies", "UpdateWaitingAFrameForDirtyHover", 104, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			UpdateProfiler?.Start("Pop Pool", "UpdateWaitingAFrameForDirtyHover", 107, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
			ItemFadeMonobehaviour itemFadeMonobehaviour = itemFadingManager.FadeCopiesPool.Pop();
			UpdateProfiler?.StopOneLevel();
			UpdateProfiler?.Start("Setup FadeCopy", "UpdateWaitingAFrameForDirtyHover", 111, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
			itemFadeMonobehaviour.gameObject.SetActive(value: true);
			itemFadeMonobehaviour.transform.SetParent(itemFadingManager.transform);
			itemFadeMonobehaviour.transform.position = meshRenderer.transform.position;
			itemFadeMonobehaviour.transform.rotation = meshRenderer.transform.rotation;
			itemFadeMonobehaviour.transform.localScale = meshRenderer.transform.lossyScale;
			UpdateProfiler?.StopOneLevel();
			itemFadeMonobehaviour.MeshFilter.sharedMesh = meshRenderer.GetComponent<MeshFilter>().sharedMesh;
			UpdateProfiler?.Start("DestroyImmediate Material", "UpdateWaitingAFrameForDirtyHover", 121, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
			UnityEngine.Object.DestroyImmediate(itemFadeMonobehaviour.MeshRenderer.material);
			itemFadeMonobehaviour.MeshRenderer.material = null;
			UpdateProfiler?.StopOneLevel();
			UpdateProfiler?.Start("Setup FadeCopy Materials", "UpdateWaitingAFrameForDirtyHover", 125, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
			Material[] array2 = new Material[meshRenderer.materials.Length];
			for (int j = 0; j < meshRenderer.materials.Length; j++)
			{
				Material material = new Material(meshRenderer.materials[j]);
				material.SetFloat("_DitheringEffectTime", 0f);
				array2[j] = material;
			}
			itemFadeMonobehaviour.MeshRenderer.materials = array2;
			itemFadeMonobehaviour.Materials = array2;
			itemFadeMonobehaviour.MeshRenderer.enabled = meshRenderer.isVisible;
			UpdateProfiler?.StopOneLevel();
			list.Add(itemFadeMonobehaviour);
		}
		UpdateProfiler?.StopOneLevel();
		itemFading.FadeCopies = list.ToArray();
		itemFading.OriginalRenderers = componentsInChildren;
		itemFading.State = ItemFading.States.FadeOut;
		itemFading.AnimationStartTime = Time.unscaledTime;
		UpdateProfiler?.StopOneLevel();
		return false;
	}

	private bool UpdateFadeOut(ItemFading itemFading, ItemFadingPresets itemFadingUnit)
	{
		UpdateProfiler?.Start("UpdateFadeOut", "UpdateFadeOut", 157, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		float num = (Time.unscaledTime - itemFading.AnimationStartTime) / itemFadingUnit.FadeOutDuration;
		if (num >= 1f)
		{
			itemFading.State = ItemFading.States.Invisible;
			for (int i = 0; i < itemFading.FadeCopies.Length; i++)
			{
				itemFading.FadeCopies[i].MeshRenderer.enabled = false;
			}
			UpdateProfiler?.StopOneLevel();
			return false;
		}
		for (int j = 0; j < itemFading.FadeCopies.Length; j++)
		{
			ItemFadeMonobehaviour itemFadeMonobehaviour = itemFading.FadeCopies[j];
			MeshRenderer meshRenderer = itemFading.OriginalRenderers[j];
			itemFadeMonobehaviour.transform.position = meshRenderer.transform.position;
			itemFadeMonobehaviour.transform.rotation = meshRenderer.transform.rotation;
			itemFadeMonobehaviour.transform.localScale = meshRenderer.transform.lossyScale;
			if (meshRenderer.isVisible)
			{
				itemFadeMonobehaviour.MeshRenderer.enabled = true;
				Material[] materials = itemFadeMonobehaviour.Materials;
				for (int k = 0; k < materials.Length; k++)
				{
					materials[k].SetFloat("_DitheringEffectTime", Mathf.SmoothStep(0f, 1f, num));
				}
			}
			else
			{
				itemFadeMonobehaviour.MeshRenderer.enabled = false;
			}
		}
		UpdateProfiler?.StopOneLevel();
		return false;
	}

	private bool UpdateInvisible(ItemFading itemFading, ItemFadingPresets itemFadingUnit)
	{
		UpdateProfiler?.Start("UpdateInvisible", "UpdateInvisible", 199, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		if (Time.unscaledTime > itemFading.LastHitTime + itemFadingUnit.FadeBackInDelay)
		{
			itemFading.State = ItemFading.States.FadeIn;
			itemFading.AnimationStartTime = Time.unscaledTime;
		}
		else
		{
			itemFading.ItemObjectRoot.ShadowsOnlyBecauseOfItemFade = !itemFading.ItemObjectRoot.InvisibleBecauseOfLayers;
			ItemManager.Instance.DirtyVisibilities.AddUnique(itemFading.ItemObjectRoot);
		}
		UpdateProfiler?.StopOneLevel();
		return false;
	}

	private bool UpdateFadeIn(ItemFading itemFading, ItemFadingPresets itemFadingUnit)
	{
		UpdateProfiler?.Start("UpdateFadeIn", "UpdateFadeIn", 216, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\Systems\\Items\\UpdateItemFading.cs");
		float num = (Time.unscaledTime - itemFading.AnimationStartTime) / itemFadingUnit.FadeInDuration;
		if (num >= 1f)
		{
			Remove(itemFading);
			UpdateProfiler?.StopOneLevel();
			return true;
		}
		for (int i = 0; i < itemFading.FadeCopies.Length; i++)
		{
			ItemFadeMonobehaviour itemFadeMonobehaviour = itemFading.FadeCopies[i];
			MeshRenderer meshRenderer = itemFading.OriginalRenderers[i];
			itemFadeMonobehaviour.transform.position = meshRenderer.transform.position;
			itemFadeMonobehaviour.transform.rotation = meshRenderer.transform.rotation;
			itemFadeMonobehaviour.transform.localScale = meshRenderer.transform.lossyScale;
			if (meshRenderer.isVisible)
			{
				itemFadeMonobehaviour.MeshRenderer.enabled = true;
				Material[] materials = itemFadeMonobehaviour.Materials;
				for (int j = 0; j < materials.Length; j++)
				{
					materials[j].SetFloat("_DitheringEffectTime", Mathf.SmoothStep(1f, 0f, num));
				}
			}
			else
			{
				itemFadeMonobehaviour.MeshRenderer.enabled = false;
			}
		}
		UpdateProfiler?.StopOneLevel();
		return false;
	}

	private static void Remove(ItemFading itemFading)
	{
		for (int i = 0; i < itemFading.FadeCopies.Length; i++)
		{
			ItemFadingManager.Instance.FadeCopiesPool.AddToPool(itemFading.FadeCopies[i]);
			itemFading.FadeCopies[i].MeshRenderer.enabled = false;
		}
		itemFading.ItemObjectRoot.ShadowsOnlyBecauseOfItemFade = false;
		ItemManager.Instance.DirtyVisibilities.AddUnique(itemFading.ItemObjectRoot);
	}
}
