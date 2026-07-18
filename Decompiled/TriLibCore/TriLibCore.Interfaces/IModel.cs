using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Interfaces;

public interface IModel : IObject
{
	Vector3 LocalPosition { get; set; }

	Quaternion LocalRotation { get; set; }

	Vector3 LocalScale { get; set; }

	bool Visibility { get; set; }

	IModel Parent { get; set; }

	IList<IModel> Children { get; set; }

	IList<IModel> Bones { get; set; }

	bool IsBone { get; set; }

	IGeometryGroup GeometryGroup { get; set; }

	Matrix4x4[] BindPoses { get; set; }

	IList<int> MaterialIndices { get; set; }

	Dictionary<string, object> UserProperties { get; set; }
}
