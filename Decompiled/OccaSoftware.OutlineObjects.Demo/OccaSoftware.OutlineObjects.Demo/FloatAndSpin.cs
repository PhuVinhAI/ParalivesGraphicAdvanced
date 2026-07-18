using UnityEngine;

namespace OccaSoftware.OutlineObjects.Demo;

[AddComponentMenu("OccaSoftware/Outline Objects/Demo/")]
public class FloatAndSpin : MonoBehaviour
{
	private Vector3 startPos;

	[SerializeField]
	private float rotSpeed = 30f;

	private void Start()
	{
		startPos = base.transform.position;
	}

	private void Update()
	{
		float num = (Mathf.PerlinNoise(base.transform.position.x, Time.time * 0.1f) - 0.5f) * 2f;
		base.transform.position = new Vector3(base.transform.position.x, startPos.y + num, base.transform.position.z);
		num *= rotSpeed * Time.deltaTime;
		base.transform.Rotate(new Vector3(num, num * 0.5f, num * 1.3f));
	}
}
