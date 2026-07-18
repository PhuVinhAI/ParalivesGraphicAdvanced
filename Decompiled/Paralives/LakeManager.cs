using System.Collections.Generic;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class LakeManager : MonoBehaviour
{
	public Lake LakeModel;

	private List<Lake> _lakes = new List<Lake>();

	public static LakeManager Instance { get; set; }

	private void Awake()
	{
		Instance = this;
		LakeModel.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		while (LakeCreationManager.Instance.HasCompletedRequest)
		{
			LakeCreationRequest anyResults = LakeCreationManager.Instance.GetAnyResults();
			Lake lake = Object.Instantiate(LakeModel, base.transform);
			lake.gameObject.SetActive(value: true);
			lake.GetComponent<MeshFilter>().mesh = anyResults.Mesh;
			lake.GetComponent<Lake>();
			_lakes.Add(lake);
		}
	}

	public void LoadLakes()
	{
	}

	public void ModifyLakeAt(int2 startCoord, bool isRisingLake)
	{
		float heightAtHeightMapPosition = TerrainManager.Instance.GetHeightAtHeightMapPosition(startCoord.x, startCoord.y);
		float stepHeight = Settings.Get<Wall>().StepHeight;
		float targetHeight = heightAtHeightMapPosition + 1f;
		LakeCreationManager.Instance.CreateRequest(startCoord, targetHeight);
	}
}
