using TriLibCore.Mappers;
using UnityEngine;

namespace TriLibCore.Samples;

public class FixMaterials : MonoBehaviour
{
	private void Start()
	{
		MaterialMapper materialMapper = null;
		for (int i = 0; i < MaterialMapper.RegisteredMappers.Count; i++)
		{
			string text = MaterialMapper.RegisteredMappers[i];
			if (TriLibSettings.GetBool(text))
			{
				try
				{
					materialMapper = ScriptableObject.CreateInstance(text) as MaterialMapper;
				}
				catch
				{
					materialMapper = null;
				}
				break;
			}
		}
		if (materialMapper == null)
		{
			return;
		}
		MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			Material[] materials = meshRenderer.materials;
			for (int k = 0; k < materials.Length; k++)
			{
				Color color = meshRenderer.sharedMaterials[k].color;
				materials[k] = Object.Instantiate(materialMapper.MaterialPreset);
				materials[k].color = color;
			}
			meshRenderer.materials = materials;
		}
		SkinnedMeshRenderer[] componentsInChildren2 = GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren2)
		{
			Material[] materials2 = skinnedMeshRenderer.materials;
			for (int m = 0; m < materials2.Length; m++)
			{
				Color color2 = skinnedMeshRenderer.sharedMaterials[m].color;
				materials2[m] = Object.Instantiate(materialMapper.MaterialPreset);
				materials2[m].color = color2;
			}
			skinnedMeshRenderer.materials = materials2;
		}
		Object.Destroy(materialMapper);
	}
}
