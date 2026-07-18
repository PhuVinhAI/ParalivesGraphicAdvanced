using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sebastian.Geometry;

[Serializable]
public class Shape
{
	public List<Vector3> points = new List<Vector3>();

	public override string ToString()
	{
		string text = "";
		foreach (Vector3 point in points)
		{
			string text2 = text;
			Vector3 vector = point;
			text = text2 + vector.ToString();
		}
		return text;
	}
}
