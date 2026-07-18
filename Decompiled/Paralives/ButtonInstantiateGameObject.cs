using UnityEngine;

public class ButtonInstantiateGameObject : ButtonAction
{
	[Header("Object to instantiate")]
	public GameObject Prefab;

	public Transform Parent;

	protected override void OnButtonPressed()
	{
		InstantiateGameObject();
	}

	private void InstantiateGameObject()
	{
		Object.Instantiate(Prefab, Parent);
	}
}
