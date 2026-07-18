using UnityEngine;

public class Drag : MonoBehaviour
{
	private Vector3 dist;

	private Vector3 startPos;

	private float posX;

	private float posZ;

	private float posY;

	private void OnMouseDown()
	{
		startPos = base.transform.position;
		dist = Camera.main.WorldToScreenPoint(base.transform.position);
		posX = Input.mousePosition.x - dist.x;
		posY = Input.mousePosition.y - dist.y;
		posZ = Input.mousePosition.z - dist.z;
	}

	private void OnMouseDrag()
	{
		float x = Input.mousePosition.x - posX;
		float y = Input.mousePosition.y - posY;
		float z = Input.mousePosition.z - posZ;
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(x, y, z));
		base.transform.position = new Vector3(startPos.x, vector.y, startPos.z);
	}
}
