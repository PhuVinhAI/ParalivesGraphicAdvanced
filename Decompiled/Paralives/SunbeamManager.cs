using System.Collections.Generic;
using UnityEngine;

public class SunbeamManager : MonoBehaviour
{
	public GameObject SunbeamObject;

	private List<SunbeamManagerItem> _pooledSunbeams = new List<SunbeamManagerItem>();

	public static SunbeamManager Instance { get; private set; }

	public List<SunbeamManagerItem> ActiveSunbeams { get; set; } = new List<SunbeamManagerItem>();

	private void Awake()
	{
		Instance = this;
		SunbeamObject.SetActive(value: false);
	}

	public SunbeamManagerItem GetNewSunbeam()
	{
		SunbeamManagerItem sunbeamManagerItem = null;
		if (_pooledSunbeams.Count > 0)
		{
			sunbeamManagerItem = _pooledSunbeams[_pooledSunbeams.Count - 1];
			_pooledSunbeams.RemoveAt(_pooledSunbeams.Count - 1);
		}
		else
		{
			sunbeamManagerItem = Object.Instantiate(SunbeamObject, base.transform).GetComponent<SunbeamManagerItem>();
			sunbeamManagerItem.Init();
		}
		ActiveSunbeams.Add(sunbeamManagerItem);
		sunbeamManagerItem.gameObject.SetActive(value: true);
		return sunbeamManagerItem;
	}

	public void PutBackSunbeamObjectToPool(SunbeamManagerItem sunbeamObject)
	{
		sunbeamObject.gameObject.SetActive(value: false);
		_pooledSunbeams.Add(sunbeamObject);
		ActiveSunbeams.Remove(sunbeamObject);
	}
}
