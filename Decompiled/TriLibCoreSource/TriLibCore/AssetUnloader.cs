using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore;

public class AssetUnloader : MonoBehaviour
{
	public List<Object> Allocations;

	[SerializeField]
	[HideInInspector]
	private int _id;

	private static int _lastId;

	private static readonly Dictionary<int, int> AssetUnloaders = new Dictionary<int, int>();

	public int Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
			Register();
		}
	}

	public static int GetNextId()
	{
		return _lastId++;
	}

	private void Register()
	{
		if (!AssetUnloaders.ContainsKey(_id))
		{
			AssetUnloaders[_id] = 0;
		}
		else
		{
			AssetUnloaders[_id]++;
		}
	}

	private void Start()
	{
		Register();
	}

	private void OnDestroy()
	{
		if (!AssetUnloaders.TryGetValue(_id, out var value))
		{
			return;
		}
		if (--value <= 0)
		{
			for (int i = 0; i < Allocations.Count; i++)
			{
				Object obj = Allocations[i];
				if (!(obj == null))
				{
					Object.Destroy(obj);
				}
			}
			AssetUnloaders.Remove(_id);
		}
		else
		{
			AssetUnloaders[_id] = value;
		}
	}
}
