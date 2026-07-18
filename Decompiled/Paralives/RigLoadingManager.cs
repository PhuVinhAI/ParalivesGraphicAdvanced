using System.Collections.Generic;
using TriLibCore;
using UnityEngine;

public class RigLoadingManager : FBXOBJLoadingManagerBase<RigLoadingManager>
{
	private Dictionary<ulong, GameObject> _rigs = new Dictionary<ulong, GameObject>();

	public override void SetAssetLoaderOptions(AssetLoaderOptions assetLoaderOptions, FBXOBJLoadRequest request)
	{
		base.SetAssetLoaderOptions(assetLoaderOptions, request);
	}

	protected override void Complete(FBXOBJLoadRequest request)
	{
		if (!(request.AssetData is AssetRig))
		{
			return;
		}
		AssetRig assetRig = request.AssetData as AssetRig;
		GameObject rootGameObject = request.RootGameObject;
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
		List<string> list = new List<string>();
		List<Matrix4x4> list2 = new List<Matrix4x4>();
		SkinnedMeshRenderer[] array = componentsInChildren;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			for (int j = 0; j < skinnedMeshRenderer.bones.Length; j++)
			{
				string item = skinnedMeshRenderer.bones[j].name;
				if (!list.Contains(item))
				{
					list.Add(item);
					list2.Add(skinnedMeshRenderer.sharedMesh.bindposes[j]);
				}
			}
		}
		assetRig.BoneNames = list.ToArray();
		assetRig.BindPoses = list2.ToArray();
		assetRig.BoneNamesToIndex = new Dictionary<string, int>();
		for (int k = 0; k < assetRig.BoneNames.Length; k++)
		{
			assetRig.BoneNamesToIndex.Add(list[k], k);
		}
		UnloadAllAssetsOnModel(request);
		DestroyAllComponentsInRigHierarchy(rootGameObject);
		assetRig.Rig = rootGameObject;
		DestroyRig(assetRig.GUID);
		_rigs[assetRig.GUID] = rootGameObject;
	}

	private void UnloadAllAssetsOnModel(FBXOBJLoadRequest request)
	{
		Object.Destroy(request.GetAssetUnloader());
	}

	private void DestroyAllComponentsInRigHierarchy(GameObject rootGameObject)
	{
		List<Object> list = new List<Object>();
		list.AddRange(rootGameObject.GetComponentsInChildren<Animator>(includeInactive: true));
		list.AddRange(rootGameObject.GetComponentsInChildren<Animation>(includeInactive: true));
		list.AddRange(rootGameObject.GetComponentsInChildren<MeshRenderer>(includeInactive: true));
		list.AddRange(rootGameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true));
		list.AddRange(rootGameObject.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true));
		foreach (Object item in list)
		{
			Object.Destroy(item);
		}
	}

	public void DestroyRig(ulong assetRigGUID)
	{
		if (_rigs.ContainsKey(assetRigGUID))
		{
			Object.Destroy(_rigs[assetRigGUID]);
			_rigs.Remove(assetRigGUID);
		}
	}
}
