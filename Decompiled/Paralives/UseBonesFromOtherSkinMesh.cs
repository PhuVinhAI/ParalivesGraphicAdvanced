using System.Collections.Generic;
using UnityEngine;

public class UseBonesFromOtherSkinMesh : MonoBehaviour
{
	public SkinnedMeshRenderer TargetMeshRenderer;

	public GameObject UnusedArmatureToDestroy;

	private void Start()
	{
		Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
		Transform[] bones = TargetMeshRenderer.bones;
		foreach (Transform transform in bones)
		{
			dictionary[transform.gameObject.name] = transform;
		}
		SkinnedMeshRenderer component = base.gameObject.GetComponent<SkinnedMeshRenderer>();
		Transform[] array = new Transform[component.bones.Length];
		for (int j = 0; j < component.bones.Length; j++)
		{
			GameObject gameObject = component.bones[j].gameObject;
			if (!dictionary.TryGetValue(gameObject.name, out array[j]))
			{
				Debug.Log("Unable to map bone \"" + gameObject.name + "\" to target skeleton.");
				break;
			}
		}
		component.bones = array;
		Object.Destroy(UnusedArmatureToDestroy);
	}
}
