using TriLibCore;
using UnityEngine;

public class SourceMeshLoadingManager : FBXOBJLoadingManagerBase<SourceMeshLoadingManager>
{
	protected override void Complete(FBXOBJLoadRequest request)
	{
		Mesh mesh = null;
		AssetUnloader assetUnloader = request.GetAssetUnloader();
		for (int i = 0; i < assetUnloader.Allocations.Count; i++)
		{
			Object obj = assetUnloader.Allocations[i];
			if (obj is Mesh)
			{
				mesh = (Mesh)obj;
				assetUnloader.Allocations.RemoveAt(i);
				i--;
				break;
			}
		}
		if (request.AssetData is AssetMesh)
		{
			AssetMesh assetMesh = request.AssetData as AssetMesh;
			if (mesh != null && mesh.boneWeights.Length != 0)
			{
				SkinnedMeshRenderer[] componentsInChildren = request.RootGameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
				{
					if (skinnedMeshRenderer.sharedMesh == mesh)
					{
						string[] array = new string[skinnedMeshRenderer.bones.Length];
						for (int k = 0; k < skinnedMeshRenderer.bones.Length; k++)
						{
							array[k] = skinnedMeshRenderer.bones[k].name;
						}
						assetMesh.BoneNames = array;
					}
				}
			}
			assetMesh.SetMesh(mesh);
		}
		else if (request.AssetData is AssetMeshDeformationTarget)
		{
			(request.AssetData as AssetMeshDeformationTarget).SetMesh(mesh);
		}
		Object.Destroy(request.RootGameObject);
		request.RootGameObject = null;
	}
}
