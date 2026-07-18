using UnityEngine;

public class SunbeamManagerItem : MonoBehaviour
{
	public MeshRenderer MeshRenderer;

	public ItemObjectSunbeam ItemObjectSunbeam { get; set; }

	public Material Material { get; private set; }

	public void Init()
	{
		Material = Object.Instantiate(MeshRenderer.material);
		MeshRenderer.material = Material;
	}
}
