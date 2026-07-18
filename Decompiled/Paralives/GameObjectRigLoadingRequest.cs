using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class GameObjectRigLoadingRequest : RequestBase
{
	public AssetRig AssetData;

	public bool IsAddressable;

	public bool IsDone;

	public void LoadRig()
	{
		GameObject original = ((!IsAddressable) ? Resources.Load<GameObject>(AssetData.FilePathNoExtension) : Addressables.LoadAssetAsync<GameObject>(AssetData.FileNameNoExtension).WaitForCompletion());
		GameObject gameObject = Object.Instantiate(original, GameObjectRigLoadingManager.Instance.transform);
		Animator componentInChildren = gameObject.GetComponentInChildren<Animator>(includeInactive: true);
		if (componentInChildren != null)
		{
			AssetData.Avatar = componentInChildren.avatar;
		}
		SkinnedMeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
		List<string> list = new List<string>();
		List<Matrix4x4> list2 = new List<Matrix4x4>();
		SkinnedMeshRenderer[] array = componentsInChildren;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			for (int j = 0; j < skinnedMeshRenderer.bones.Length; j++)
			{
				string name = skinnedMeshRenderer.bones[j].name;
				if (!list.Contains(name))
				{
					list.Add(name);
					list2.Add(skinnedMeshRenderer.sharedMesh.bindposes[j]);
				}
			}
		}
		AssetData.BoneNames = list.ToArray();
		AssetData.BindPoses = list2.ToArray();
		AssetData.BoneNamesToIndex = new Dictionary<string, int>();
		for (int k = 0; k < AssetData.BoneNames.Length; k++)
		{
			AssetData.BoneNamesToIndex.Add(list[k], k);
		}
		List<Object> list3 = new List<Object>();
		list3.AddRange(gameObject.GetComponentsInChildren<Animator>(includeInactive: true));
		list3.AddRange(gameObject.GetComponentsInChildren<Animation>(includeInactive: true));
		list3.AddRange(gameObject.GetComponentsInChildren<MeshRenderer>(includeInactive: true));
		list3.AddRange(gameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true));
		list3.AddRange(gameObject.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true));
		foreach (Object item in list3)
		{
			Object.Destroy(item);
		}
		AssetData.Rig = gameObject;
		IsDone = true;
	}
}
