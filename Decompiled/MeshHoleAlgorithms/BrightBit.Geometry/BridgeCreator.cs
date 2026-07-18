using BrightBit.Collections;
using UnityEngine;

namespace BrightBit.Geometry;

public class BridgeCreator
{
	private MinHeap<ExtendedEdge> possibleBridges = new MinHeap<ExtendedEdge>(new EdgeLengthComparer());

	public Polygon Simplify(Polygon polygon)
	{
		Polygon polygon2 = new Polygon();
		foreach (SimpleClosedPath item in polygon.Exteriors())
		{
			polygon2.Add(Simplify(item, polygon2));
		}
		return polygon2;
	}

	private SimpleClosedPath Simplify(SimpleClosedPath exterior, Polygon newPolygon)
	{
		SimpleClosedPath result = new SimpleClosedPath(newPolygon);
		foreach (SimpleClosedPath item in exterior.Holes())
		{
			UpdatePossibleBridges(exterior, item);
			while (!possibleBridges.IsEmpty())
			{
				ExtendedEdge bridge = possibleBridges.ExtractFirst();
				IsBridgeValid(exterior, bridge);
			}
		}
		return result;
	}

	private bool IsBridgeValid(SimpleClosedPath exterior, ExtendedEdge bridge)
	{
		foreach (Edge item in exterior.AllEdges())
		{
			if (bridge.GetIntersectionsWith(item).Count > 0 && !item.HasEqualEndpoint(bridge))
			{
				return false;
			}
		}
		return true;
	}

	private void UpdatePossibleBridges(SimpleClosedPath exterior, SimpleClosedPath mainHole)
	{
		possibleBridges.Clear();
		foreach (Vector2 item in mainHole.Points())
		{
			foreach (SimpleClosedPath item2 in exterior.Holes())
			{
				if (item2 == mainHole)
				{
					continue;
				}
				foreach (Vector2 item3 in item2.Points())
				{
					possibleBridges.Add(new ExtendedEdge(item, item3));
				}
			}
			foreach (Vector2 item4 in exterior.Points())
			{
				possibleBridges.Add(new ExtendedEdge(item, item4));
			}
		}
	}
}
