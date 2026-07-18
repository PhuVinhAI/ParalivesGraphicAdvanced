using System.Collections.Generic;
using UnityEngine.AI;

public class NavMeshSurfaceList
{
	public class LayerItem
	{
		public int Layer;

		public NavMeshSurface NavMeshSurface;

		public LayerItem(int layer, NavMeshSurface navMeshSurface)
		{
			Layer = layer;
			NavMeshSurface = navMeshSurface;
		}
	}

	private Dictionary<ulong, List<LayerItem>> _zonesPerLot = new Dictionary<ulong, List<LayerItem>>();

	public LayerItem this[ulong lotGUID, int layer]
	{
		get
		{
			if (!_zonesPerLot.TryGetValue(lotGUID, out var value))
			{
				return null;
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].Layer == layer)
				{
					return value[i];
				}
			}
			return null;
		}
	}

	public void Add(ulong lotGUID, int layer, NavMeshSurface navMeshSurface)
	{
		if (!_zonesPerLot.TryGetValue(lotGUID, out var value))
		{
			value = new List<LayerItem>();
			_zonesPerLot.Add(lotGUID, value);
		}
		value.Add(new LayerItem(layer, navMeshSurface));
	}

	public void Clear()
	{
		_zonesPerLot = new Dictionary<ulong, List<LayerItem>>();
	}

	public void Remove(ulong lotGUID, int layer, NavMeshSurface navMeshSurface)
	{
		if (!_zonesPerLot.TryGetValue(lotGUID, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].Layer == layer && value[i].NavMeshSurface == navMeshSurface)
			{
				value.RemoveAt(i);
				break;
			}
		}
	}

	public IEnumerable<LayerItem> GetLayersItemEnumerator()
	{
		foreach (List<LayerItem> value in _zonesPerLot.Values)
		{
			foreach (LayerItem item in value)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<LayerItem> GetLayersItemEnumerator(ulong lotGUID)
	{
		if (!_zonesPerLot.TryGetValue(lotGUID, out var value))
		{
			yield break;
		}
		foreach (LayerItem item in value)
		{
			yield return item;
		}
	}
}
