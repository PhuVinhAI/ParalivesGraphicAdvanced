using System.Collections.Generic;
using System.Linq;
using TriLibCore.Extensions;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXModel : FBXObject, IModel, IObject
{
	public FBXRotationOrder RotationOrder;

	public FBXInheritType InheritType;

	public bool VisibilityInheritance;

	public readonly FBXMatrices Matrices;

	private Vector3 _localPosition;

	private Quaternion _localRotation;

	private Vector3 _localScale;

	private IModel _parent;

	public int ChildrenCount;

	public int BonesCount;

	public IList<Matrix4x4> BindPosesList;

	public IList<int> AllMaterialIndices;

	public int AllMaterialIndicesCount;

	public FBXTexture DiffuseTexture;

	public Vector3 Pivot;

	public Dictionary<FBXAnimationStack, SortedSet<FBXAnimationLayer>> Layers;

	public Dictionary<FBXAnimationLayer, SortedSet<long>> AnimatedTimes;

	private bool _visibility;

	public bool Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
		}
	}

	public Vector3 LocalPosition
	{
		get
		{
			return _localPosition;
		}
		set
		{
			_localPosition = value;
		}
	}

	public Quaternion LocalRotation
	{
		get
		{
			return _localRotation;
		}
		set
		{
			_localRotation = value;
		}
	}

	public Vector3 LocalScale
	{
		get
		{
			return _localScale;
		}
		set
		{
			_localScale = value;
		}
	}

	public bool IsBone { get; set; }

	public IGeometryGroup GeometryGroup { get; set; }

	public IModel Parent
	{
		get
		{
			return _parent;
		}
		set
		{
			FBXModel fBXModel = (FBXModel)value;
			if (fBXModel.Children == null)
			{
				fBXModel.Children = new List<IModel>(fBXModel.ChildrenCount);
			}
			fBXModel.Children.Add(this);
			_parent = fBXModel;
		}
	}

	public IList<IModel> Children { get; set; }

	public IList<IModel> Bones { get; set; }

	public Matrix4x4[] BindPoses { get; set; }

	public IList<int> MaterialIndices { get; set; }

	public Dictionary<string, object> UserProperties { get; set; }

	public virtual Matrix4x4 GetLocalMatrix()
	{
		return ModelExtensions.GetLocalMatrix(this);
	}

	public Matrix4x4 GetGlobalMatrix()
	{
		return ModelExtensions.GetGlobalMatrix(this);
	}

	public FBXModel()
	{
	}

	public FBXModel(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Model;
		Matrices = new FBXMatrices(this);
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.ModelDefinition != null)
		{
			RotationOrder = base.Document.ModelDefinition.RotationOrder;
			InheritType = base.Document.ModelDefinition.InheritType;
			Visibility = base.Document.ModelDefinition.Visibility;
		}
	}

	public void TransformMatrices(AssetLoaderContext assetLoaderContext)
	{
		Matrices.TransformMatrices(assetLoaderContext, out _localPosition, out _localRotation, out _localScale);
	}

	public override void ReleaseTemporary()
	{
		if (BindPosesList != null)
		{
			BindPoses = BindPosesList.ToArray();
		}
	}

	public bool IsGeometryCompatible(FBXModel model)
	{
		if (Matrices.GetMatrix(FBXMatrixType.GeometricTranslation) == model.Matrices.GetMatrix(FBXMatrixType.GeometricTranslation) && Matrices.GetMatrix(FBXMatrixType.GeometricRotation) == model.Matrices.GetMatrix(FBXMatrixType.GeometricRotation))
		{
			return Matrices.GetMatrix(FBXMatrixType.GeometricScaling) == model.Matrices.GetMatrix(FBXMatrixType.GeometricScaling);
		}
		return false;
	}
}
