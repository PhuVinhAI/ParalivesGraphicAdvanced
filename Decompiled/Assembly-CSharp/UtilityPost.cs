using System.Collections.Generic;
using UnityEngine;

public class UtilityPost : MonoBehaviour
{
	public UtilityPost Next;

	public Transform[] CablePositions;

	public GameObject CableModel;

	private List<GameObject> _cables = new List<GameObject>();

	private void Start()
	{
		CableModel.SetActive(value: false);
		if (Next != null)
		{
			for (int i = 0; i < CablePositions.Length; i++)
			{
				Vector3 position = CablePositions[i].position;
				Vector3 position2 = Next.CablePositions[i].position;
				GameObject gameObject = Object.Instantiate(CableModel, base.transform);
				gameObject.gameObject.SetActive(value: true);
				gameObject.transform.position = Vector3.Lerp(position, position2, 0.5f);
				Vector3 normalized = (position2 - position).normalized;
				normalized = new Vector3(normalized.z, normalized.y, 0f - normalized.x);
				gameObject.transform.rotation = Quaternion.LookRotation(normalized);
				gameObject.transform.localScale = new Vector3(Vector3.Distance(position, position2) / gameObject.GetComponent<MeshFilter>().mesh.bounds.size.x, 1f, 1f);
				_cables.Add(gameObject);
			}
		}
	}
}
