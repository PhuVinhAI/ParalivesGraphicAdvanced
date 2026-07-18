using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class UpdateDirtyItemVisibilities : ParaSystemBase
{
	private List<ulong> _currentLots = new List<ulong>();

	public override void Update()
	{
		Player player = PlayerManager.Instance.GetHybridPlayer(0).Player;
		_currentLots.Clear();
		foreach (AssetLot lot in LotManager.Instance.Lots)
		{
			if (lot.LoadingFromImpostor || lot.ImpostorObject == null)
			{
				_currentLots.Add(lot.GUID);
			}
		}
		bool hasOneLot = _currentLots.Count == 1;
		foreach (ItemObjectRoot dirtyVisibility in ItemManager.Instance.DirtyVisibilities)
		{
			if (!(dirtyVisibility == null))
			{
				UpdateItemVisibility(hasOneLot, dirtyVisibility, player);
			}
		}
		ItemManager.Instance.DirtyVisibilities.Clear();
	}

	private void UpdateItemVisibility(bool hasOneLot, ItemObjectRoot item, Player player)
	{
		bool visible = !item.InvisibleBecauseOfCamera && !item.InvisibleBecauseOfLayers && !item.InvisibleBecauseOfWallMode && !item.ShadowsOnlyBecauseOfItemFade && !item.InvisibleBecauseOfMuseumDonation && !item.InvisibleBecauseOfLotLoading;
		if (ItemManager.Instance.ItemInEditionRoot != null)
		{
			visible = true;
		}
		bool itemInLot = (hasOneLot ? (item.LotPlacedOnGUID == _currentLots[0]) : _currentLots.Contains(item.LotPlacedOnGUID));
		if (item.IsImpostorForLot != 0L)
		{
			MeshRenderer component = item.GetComponent<MeshRenderer>();
			if (visible)
			{
				component.shadowCastingMode = ShadowCastingMode.On;
				item.gameObject.layer = UnityLayersManager.Instance.GameObjects.Object;
			}
			else
			{
				component.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
			}
			return;
		}
		int currentLayer = player.GetLotLayer(item.LotPlacedOnGUID);
		int itemLayer = item.Layer;
		bool invisibleBecauseOfLayers = item.InvisibleBecauseOfLayers;
		if (item.SpawnedBy != null)
		{
			visible = !item.SpawnedBy.InvisibleBecauseOfCamera && !item.SpawnedBy.InvisibleBecauseOfLayers && !item.SpawnedBy.InvisibleBecauseOfWallMode && !item.SpawnedBy.ShadowsOnlyBecauseOfItemFade && !item.SpawnedBy.InvisibleBecauseOfMuseumDonation;
			itemInLot = (hasOneLot ? (item.SpawnedBy.LotPlacedOnGUID == _currentLots[0]) : _currentLots.Contains(item.SpawnedBy.LotPlacedOnGUID));
			itemLayer = item.SpawnedBy.Layer;
			invisibleBecauseOfLayers = item.SpawnedBy.InvisibleBecauseOfLayers;
		}
		List<Object> children = item.GetChildren<ItemObjectSpawner>();
		if (children != null && children.Count > 0)
		{
			ItemObjectRoot spawnedItem = ((ItemObjectSpawner)children[0]).SpawnedItem;
			if (spawnedItem != null)
			{
				RefreshMeshVisibilities(spawnedItem.GetChildren<ItemMeshReference>());
			}
		}
		RefreshMeshVisibilities(item.GetChildren<ItemMeshReference>());
		foreach (ItemObjectText child in item.GetChildren<ItemObjectText>())
		{
			child.TextComponent.renderer.enabled = visible;
		}
		foreach (ItemObjectMannequin child2 in item.GetChildren<ItemObjectMannequin>())
		{
			if (child2.MeshRenderer != null)
			{
				child2.MeshRenderer.enabled = visible;
			}
		}
		foreach (List<ParticleEffectInstance> value in ParticleManager.Instance.AllParticleEffects.Values)
		{
			foreach (ParticleEffectInstance item2 in value)
			{
				if (!(item2.ParentItem != item))
				{
					item2.ParticleEffect.SetShadowCastingMode(visible);
				}
			}
		}
		void RefreshMeshVisibilities(List<Object> meshReferences)
		{
			if (meshReferences == null)
			{
				return;
			}
			foreach (ItemMeshReference meshReference in meshReferences)
			{
				if (!(meshReference == null) && !(meshReference.gameObject == null))
				{
					bool flag = visible;
					if (!invisibleBecauseOfLayers && visible)
					{
						flag = itemLayer + meshReference.LayerOffset <= currentLayer;
					}
					if (ItemManager.Instance.ItemInEditionRoot != null || !itemInLot)
					{
						flag = true;
					}
					ShadowCastingMode shadowCastingMode = meshReference.ShadowCastingMode;
					if (!flag)
					{
						shadowCastingMode = ShadowCastingMode.Off;
					}
					if (meshReference.IsGlass)
					{
						meshReference.MeshRenderer.enabled = flag;
						shadowCastingMode = ShadowCastingMode.Off;
					}
					if (meshReference.gameObject.layer == UnityLayersManager.Instance.GameObjects.ObjectWithStencilBufferHole)
					{
						shadowCastingMode = ShadowCastingMode.Off;
					}
					if (item.ShadowsOnlyBecauseOfItemFade)
					{
						shadowCastingMode = ShadowCastingMode.ShadowsOnly;
						flag = true;
					}
					if (flag)
					{
						meshReference.MeshRenderer.shadowCastingMode = shadowCastingMode;
						meshReference.MeshRenderer.enabled = true;
					}
					else
					{
						meshReference.MeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
						meshReference.MeshRenderer.enabled = false;
					}
					if (visible)
					{
						if (meshReference.HasComponentStencilBufferHole)
						{
							meshReference.gameObject.layer = UnityLayersManager.Instance.GameObjects.ObjectWithStencilBufferHole;
						}
						else if (meshReference.IsGlass)
						{
							meshReference.gameObject.layer = UnityLayersManager.Instance.GameObjects.AfterStencilBuffer;
						}
						else
						{
							meshReference.gameObject.layer = UnityLayersManager.Instance.GameObjects.Object;
						}
					}
					else
					{
						meshReference.gameObject.layer = UnityLayersManager.Instance.GameObjects.ObjectUnraycastable;
					}
				}
			}
		}
	}
}
