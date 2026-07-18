using System.Collections.Generic;
using System.Linq;
using TriLibCore.General;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Extensions;

public static class ModelExtensions
{
	public static Matrix4x4 GetLocalMatrix(this IModel model)
	{
		return Matrix4x4.TRS(model.LocalPosition, model.LocalRotation, model.LocalScale);
	}

	public static Matrix4x4 GetGlobalMatrix(this IModel model)
	{
		Matrix4x4 matrix4x = model.GetLocalMatrix();
		for (IModel parent = model.Parent; parent != null; parent = parent.Parent)
		{
			matrix4x = parent.GetLocalMatrix() * matrix4x;
		}
		return matrix4x;
	}

	public static void GetBones(this IModel model, AssetLoaderContext assetLoaderContext, List<Transform> bones)
	{
		List<Transform> list = new List<Transform>();
		TryToAddBone(assetLoaderContext, list, model);
		if (list.Count > 0)
		{
			bones.AddRange(list);
		}
		else
		{
			TryToAddEmptyModel(assetLoaderContext, list, model);
		}
	}

	private static void TryToAddEmptyModel(AssetLoaderContext assetLoaderContext, List<Transform> bones, IModel emptyModel)
	{
		if (emptyModel.Parent != null && emptyModel.GeometryGroup == null)
		{
			bones.Add(assetLoaderContext.GameObjects[emptyModel].transform);
		}
		if (emptyModel.Children != null)
		{
			for (int i = 0; i < emptyModel.Children.Count; i++)
			{
				IModel emptyModel2 = emptyModel.Children[i];
				TryToAddEmptyModel(assetLoaderContext, bones, emptyModel2);
			}
		}
	}

	private static void TryToAddBone(AssetLoaderContext assetLoaderContext, List<Transform> tempBones, IModel bone)
	{
		if (bone.IsBone)
		{
			tempBones.Add(assetLoaderContext.GameObjects[bone].transform);
		}
		if (bone.Children != null)
		{
			for (int i = 0; i < bone.Children.Count; i++)
			{
				IModel bone2 = bone.Children[i];
				TryToAddBone(assetLoaderContext, tempBones, bone2);
			}
		}
	}

	public static void SortByName(this IModel model)
	{
		if (model.Children != null)
		{
			model.Children = model.Children.OrderBy((IModel x) => x.Name).ToList();
			for (int num = 0; num < model.Children.Count; num++)
			{
				model.Children[num].SortByName();
			}
		}
	}

	public static int CountChild(this IModel model)
	{
		IList<IModel> children = model.Children;
		int num;
		if (children != null)
		{
			num = children.Count;
			for (int i = 0; i < children.Count; i++)
			{
				IModel model2 = children[i];
				num += model2.CountChild();
			}
		}
		else
		{
			num = 0;
		}
		return num;
	}

	private static void CalculateLocalBounds(this IModel model, Matrix4x4 localToWorldMatrix, ref Bounds bounds, ref bool firstVertex)
	{
		localToWorldMatrix *= Matrix4x4.TRS(model.LocalPosition, model.LocalRotation, model.LocalScale);
		if (model.GeometryGroup != null)
		{
			foreach (Vector3 item in model.GeometryGroup.VerticesStream)
			{
				Vector3 vector = localToWorldMatrix.MultiplyPoint(item);
				if (firstVertex)
				{
					bounds.size = Vector3.zero;
					bounds.center = vector;
					firstVertex = false;
				}
				else
				{
					bounds.Encapsulate(vector);
				}
			}
		}
		if (model.Children != null)
		{
			for (int i = 0; i < model.Children.Count; i++)
			{
				model.Children[i].CalculateLocalBounds(localToWorldMatrix, ref bounds, ref firstVertex);
			}
		}
	}

	public static Bounds CalculateLocalBounds(this IModel model)
	{
		Bounds bounds = default(Bounds);
		bool firstVertex = true;
		model.CalculateLocalBounds(Matrix4x4.identity, ref bounds, ref firstVertex);
		return bounds;
	}

	private static void OffsetChildren(IModel model, Vector3 originalPivot)
	{
		if (model.Children != null)
		{
			for (int i = 0; i < model.Children.Count; i++)
			{
				IModel model2 = model.Children[i];
				Vector3 vector = Matrix4x4.TRS(model2.LocalPosition, model2.LocalRotation, model2.LocalScale).inverse.MultiplyPoint(-originalPivot);
				model2.LocalPosition += vector;
				OffsetChildren(model2, originalPivot);
			}
		}
	}

	private static void MovePivot(IModel model, Vector3 originalPivot)
	{
		Vector3 vector = Matrix4x4.TRS(model.LocalPosition, model.LocalRotation, model.LocalScale).inverse.MultiplyPoint(-originalPivot);
		if (model.Children != null)
		{
			for (int i = 0; i < model.Children.Count; i++)
			{
				model.Children[i].LocalPosition += vector;
			}
		}
		if (model.GeometryGroup != null)
		{
			model.GeometryGroup.Pivot = vector;
		}
		if (model.BindPoses != null)
		{
			for (int j = 0; j < model.BindPoses.Length; j++)
			{
				Matrix4x4 m = model.BindPoses[j];
				Vector3 pos = m.MultiplyPoint(vector);
				Quaternion matrixRotation = m.GetMatrixRotation();
				Vector3 matrixScale = m.GetMatrixScale();
				model.BindPoses[j] = Matrix4x4.TRS(pos, matrixRotation, matrixScale);
			}
		}
	}

	public static void MovePivot(this IModel model, PivotPosition pivotPosition)
	{
		Vector3 originalPivot;
		switch (pivotPosition)
		{
		case PivotPosition.Center:
			originalPivot = model.CalculateLocalBounds().center;
			break;
		case PivotPosition.Bottom:
		{
			Bounds bounds2 = model.CalculateLocalBounds();
			originalPivot = new Vector3(bounds2.center.x, bounds2.min.y, bounds2.center.z);
			break;
		}
		default:
		{
			Bounds bounds = model.CalculateLocalBounds();
			originalPivot = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
			break;
		}
		}
		MovePivot(model, originalPivot);
		model.LocalPosition = Vector3.zero;
	}
}
