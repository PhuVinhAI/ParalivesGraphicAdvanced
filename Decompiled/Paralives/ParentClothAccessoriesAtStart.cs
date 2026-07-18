using UnityEngine;

public class ParentClothAccessoriesAtStart : MonoBehaviour
{
	public Transform NewParent;

	private void Start()
	{
		base.transform.parent = NewParent;
	}
}
