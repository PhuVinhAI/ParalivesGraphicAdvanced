using System.Diagnostics;
using UnityEngine;

public class UpdateDirtyItemSizes : ParaSystemBase
{
	public override void Update()
	{
		if (ItemManager.Instance.DirtySizes.Count == 0)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		while (ItemManager.Instance.DirtySizes.Count > 0)
		{
			ItemCubeTransform itemCubeTransform = ItemManager.Instance.DirtySizes[0];
			ItemManager.Instance.DirtySizes.RemoveAt(0);
			if (itemCubeTransform == null)
			{
				continue;
			}
			Transform parent = itemCubeTransform.transform.parent;
			ItemMeshReference component = itemCubeTransform.GetComponent<ItemMeshReference>();
			if (component != null && component.MeshFilter != null)
			{
				Vector3 anchoredSize = CubeTransformService.GetAnchoredSize(parent, itemCubeTransform);
				AssetMesh assetMesh = (AssetMesh)AssetManager.Instance.GetAsset(component.AssetMesh);
				AssetMesh colliderMeshData = assetMesh;
				if (component.OverrideMeshForCollision)
				{
					colliderMeshData = (AssetMesh)AssetManager.Instance.GetAsset(component.MeshForCollision);
				}
				SetMeshes(itemCubeTransform, component, anchoredSize, assetMesh, colliderMeshData);
			}
			else
			{
				itemCubeTransform.Size = CubeTransformService.GetAnchoredSize(parent, itemCubeTransform);
			}
			ItemObjectRoot root = itemCubeTransform.Item.Root;
			foreach (ItemObjectNavMeshLink child in root.GetChildren<ItemObjectNavMeshLink>())
			{
				child.SetDirty();
			}
			ItemHole hole = root.Hole;
			if (root.IsWallItem && hole != null && hole.WallHole && root.WallSectionPlacedOn != null && !root.WallSectionPlacedOn.IsFence)
			{
				SegmentManager.Instance.DirtyMeshes.AddUnique(root.WallSectionPlacedOn.Wall);
			}
			ItemObjectRepeater component2 = itemCubeTransform.GetComponent<ItemObjectRepeater>();
			if (component2 != null)
			{
				ItemManager.Instance.DirtyRepeaters.AddUnique(component2);
			}
			if (GameLoadingManager.State == State.Game && stopwatch.ElapsedMilliseconds > 20)
			{
				break;
			}
		}
	}

	private void SetMeshes(ItemCubeTransform cubeTransform, ItemMeshReference meshReference, Vector3 targetSize, AssetMesh meshData, AssetMesh colliderMeshData)
	{
		if (meshData == null && !meshReference.OverrideMeshForCollision)
		{
			if (ItemManager.Instance.ItemInEdition != null)
			{
				meshReference.SetMesh(null, null);
			}
		}
		else if (cubeTransform.Item.Root.IsResizable && (meshReference.IsResizable.x || meshReference.IsResizable.y || meshReference.IsResizable.z))
		{
			if (meshReference.WasResized)
			{
				Object.Destroy(meshReference.MeshFilter.mesh);
				Object.Destroy(meshReference.MeshCollider.sharedMesh);
			}
			else
			{
				meshReference.WasResized = true;
			}
			Vector3 pivot = new Vector3(0.5f, 0f, 0.5f);
			if (cubeTransform.Item.Root.IsCeilingItem)
			{
				pivot = new Vector3(0.5f, 1f, 0.5f);
			}
			else if (cubeTransform.Item.Root.IsWallItem)
			{
				pivot = new Vector3(0.5f, 0.5f, 0.5f);
			}
			Mesh mesh = MeshResizeManager.ResizeMesh(meshData, targetSize, meshReference.IsResizable, pivot);
			Mesh colliderMesh = mesh;
			if (meshData != colliderMeshData)
			{
				colliderMesh = MeshResizeManager.ResizeMesh(colliderMeshData, targetSize, meshReference.IsResizable, pivot);
			}
			meshReference.SetMesh(mesh, colliderMesh);
		}
		else
		{
			Mesh renderingMesh = meshData?.Mesh;
			Mesh colliderMesh2 = colliderMeshData?.Mesh;
			meshReference.WasResized = false;
			meshReference.SetMesh(renderingMesh, colliderMesh2);
		}
	}
}
