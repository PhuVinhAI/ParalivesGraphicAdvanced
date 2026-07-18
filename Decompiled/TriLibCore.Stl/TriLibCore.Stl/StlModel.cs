using System.Collections.Generic;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Stl;

public class StlModel : IModel, IObject
{
	public string Name { get; set; }

	public bool Used { get; set; }

	public Vector3 LocalPosition { get; set; }

	public Quaternion LocalRotation { get; set; }

	public Vector3 LocalScale { get; set; }

	public bool Visibility { get; set; }

	public IModel Parent { get; set; }

	public IList<IModel> Children { get; set; }

	public bool IsBone { get; set; }

	public IGeometryGroup GeometryGroup { get; set; }

	public IList<IModel> Bones { get; set; }

	public Matrix4x4[] BindPoses { get; set; }

	public IList<int> MaterialIndices { get; set; }

	public Dictionary<string, object> UserProperties { get; set; }

	public override string ToString()
	{
		return Name;
	}
}
