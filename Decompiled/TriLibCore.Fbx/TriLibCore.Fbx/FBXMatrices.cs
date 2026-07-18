using System;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXMatrices
{
	private readonly Vector3[] _matrices = new Vector3[14];

	private readonly bool[,] _fieldsWithValues = new bool[14, 3];

	public FBXModel Model { get; private set; }

	public FBXMatrices()
	{
	}

	public FBXMatrices(FBXModel model)
	{
		Model = model;
	}

	public void Update(FBXMatrixType matrixType, Vector3 matrix)
	{
		_fieldsWithValues[(int)matrixType, 0] = true;
		_fieldsWithValues[(int)matrixType, 1] = true;
		_fieldsWithValues[(int)matrixType, 2] = true;
		_matrices[(int)matrixType] = matrix;
	}

	public float GetField(FBXMatrixType matrixType, int fieldIndex, bool includeModel = true)
	{
		return GetMatrix(matrixType, includeModel)[fieldIndex];
	}

	public void UpdateField(FBXMatrixType matrixType, int fieldIndex, float value, bool includeModel = true)
	{
		Vector3 matrix = GetMatrix(matrixType, includeModel);
		matrix[fieldIndex] = value;
		_matrices[(int)matrixType] = matrix;
		_fieldsWithValues[(int)matrixType, fieldIndex] = true;
	}

	public bool HasField(FBXMatrixType matrixType, int fieldIndex)
	{
		return _fieldsWithValues[(int)matrixType, fieldIndex];
	}

	public bool HasMatrix(FBXMatrixType matrixType)
	{
		for (int i = 0; i < 3; i++)
		{
			if (HasField(matrixType, i))
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 DefaultMatrixValue(FBXMatrixType matrixType)
	{
		if (matrixType == FBXMatrixType.LclScaling || matrixType == FBXMatrixType.GeometricScaling)
		{
			return Vector3.one;
		}
		return Vector3.zero;
	}

	public Vector3 GetMatrix(FBXMatrixType matrixType, bool includeModel = true)
	{
		bool flag = HasMatrix(matrixType);
		Vector3 result = _matrices[(int)matrixType];
		Vector3 result2 = DefaultMatrixValue(matrixType);
		if (includeModel)
		{
			bool flag2 = Model.Matrices.HasMatrix(matrixType);
			Vector3 vector = Model.Matrices._matrices[(int)matrixType];
			float x = ((flag && HasField(matrixType, 0)) ? result.x : ((flag2 && Model.Matrices.HasField(matrixType, 0)) ? vector.x : result2.x));
			float y = ((flag && HasField(matrixType, 1)) ? result.y : ((flag2 && Model.Matrices.HasField(matrixType, 1)) ? vector.y : result2.y));
			float z = ((flag && HasField(matrixType, 2)) ? result.z : ((flag2 && Model.Matrices.HasField(matrixType, 2)) ? vector.z : result2.z));
			return new Vector3(x, y, z);
		}
		if (!flag)
		{
			return result2;
		}
		return result;
	}

	public void TransformMatrices(AssetLoaderContext assetLoaderContext, out Vector3 localPosition, out Quaternion localRotation, out Vector3 localScale)
	{
		Vector3 lScaling;
		float[] m = ComputeMatrix(assetLoaderContext, out lScaling);
		localPosition = m.GetMatrixPosition();
		localRotation = m.GetMatrixRotation(lScaling);
		localScale = lScaling;
	}

	public float[] ComputeMatrix(AssetLoaderContext assetLoaderContext, out Vector3 lScaling)
	{
		Vector3 matrix = GetMatrix(FBXMatrixType.LclTranslation);
		float[] rhs = Model.Document.MatrixBuffer.Translate(matrix);
		Vector3 matrix2 = GetMatrix(FBXMatrixType.LclRotation);
		Vector3 matrix3 = GetMatrix(FBXMatrixType.PreRotation);
		Vector3 matrix4 = GetMatrix(FBXMatrixType.PostRotation);
		float[] rhs2 = ProcessRotationMatrix(assetLoaderContext, matrix2, Model.RotationOrder);
		float[] rhs3 = ProcessRotationMatrix(assetLoaderContext, matrix3, FBXRotationOrder.OrderXYZ);
		float[] rhs4 = Model.Document.MatrixBuffer.Invert(ProcessRotationMatrix(assetLoaderContext, matrix4, FBXRotationOrder.OrderXYZ));
		lScaling = GetMatrix(FBXMatrixType.LclScaling);
		float[] rhs5 = Model.Document.MatrixBuffer.Scale(lScaling);
		Vector3 matrix5 = GetMatrix(FBXMatrixType.ScalingOffset);
		Vector3 matrix6 = GetMatrix(FBXMatrixType.ScalingPivot);
		Vector3 matrix7 = GetMatrix(FBXMatrixType.RotationOffset);
		Vector3 matrix8 = GetMatrix(FBXMatrixType.RotationPivot);
		float[] rhs6 = Model.Document.MatrixBuffer.Translate(matrix5);
		float[] rhs7 = Model.Document.MatrixBuffer.Translate(matrix6);
		float[] rhs8 = Model.Document.MatrixBuffer.Translate(-matrix6);
		float[] rhs9 = Model.Document.MatrixBuffer.Translate(matrix7);
		float[] rhs10 = Model.Document.MatrixBuffer.Translate(matrix8);
		float[] rhs11 = Model.Document.MatrixBuffer.Translate(-matrix8);
		return Model.Document.MatrixBuffer.Identity.Multiply(rhs, Model.Document.MatrixBuffer).Multiply(rhs9, Model.Document.MatrixBuffer).Multiply(rhs10, Model.Document.MatrixBuffer)
			.Multiply(rhs3, Model.Document.MatrixBuffer)
			.Multiply(rhs2, Model.Document.MatrixBuffer)
			.Multiply(rhs4, Model.Document.MatrixBuffer)
			.Multiply(rhs11, Model.Document.MatrixBuffer)
			.Multiply(rhs6, Model.Document.MatrixBuffer)
			.Multiply(rhs7, Model.Document.MatrixBuffer)
			.Multiply(rhs5, Model.Document.MatrixBuffer)
			.Multiply(rhs8, Model.Document.MatrixBuffer);
	}

	private static Matrix4x4 ProcessMatrix4x4(Quaternion q)
	{
		if (float.IsNaN(q.x) || float.IsNaN(q.y) || float.IsNaN(q.z) || float.IsNaN(q.w))
		{
			return Matrix4x4.identity;
		}
		return Matrix4x4.Rotate(q);
	}

	public static Matrix4x4 ProcessRotationMatrix4x4(AssetLoaderContext assetLoaderContext, Vector3 matrix, FBXRotationOrder rotationOrder)
	{
		Quaternion quaternion = Quaternion.Euler(matrix.x, 0f, 0f);
		Quaternion quaternion2 = Quaternion.Euler(0f, matrix.y, 0f);
		Quaternion quaternion3 = Quaternion.Euler(0f, 0f, matrix.z);
		switch (rotationOrder)
		{
		case FBXRotationOrder.OrderXZY:
			return ProcessMatrix4x4(quaternion2 * quaternion3 * quaternion);
		case FBXRotationOrder.OrderYZX:
			return ProcessMatrix4x4(quaternion * quaternion3 * quaternion2);
		case FBXRotationOrder.OrderYXZ:
			return ProcessMatrix4x4(quaternion3 * quaternion * quaternion2);
		case FBXRotationOrder.OrderZXY:
			return ProcessMatrix4x4(quaternion2 * quaternion * quaternion3);
		case FBXRotationOrder.OrderZYX:
			return ProcessMatrix4x4(quaternion * quaternion2 * quaternion3);
		case FBXRotationOrder.OrderXYZ:
			return ProcessMatrix4x4(quaternion3 * quaternion2 * quaternion);
		default:
			if (assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning($"Matrix rotation type not supported:{rotationOrder}");
			}
			return Matrix4x4.identity;
		}
	}

	public float[] ProcessRotationMatrix(AssetLoaderContext assetLoaderContext, Vector3 matrix, FBXRotationOrder rotationOrder)
	{
		Quaternion quaternion = Quaternion.Euler(matrix.x, 0f, 0f);
		Quaternion quaternion2 = Quaternion.Euler(0f, matrix.y, 0f);
		Quaternion quaternion3 = Quaternion.Euler(0f, 0f, matrix.z);
		switch (rotationOrder)
		{
		case FBXRotationOrder.OrderXZY:
			return Model.Document.MatrixBuffer.Rotate(quaternion2 * quaternion3 * quaternion);
		case FBXRotationOrder.OrderYZX:
			return Model.Document.MatrixBuffer.Rotate(quaternion * quaternion3 * quaternion2);
		case FBXRotationOrder.OrderYXZ:
			return Model.Document.MatrixBuffer.Rotate(quaternion3 * quaternion * quaternion2);
		case FBXRotationOrder.OrderZXY:
			return Model.Document.MatrixBuffer.Rotate(quaternion2 * quaternion * quaternion3);
		case FBXRotationOrder.OrderZYX:
			return Model.Document.MatrixBuffer.Rotate(quaternion * quaternion2 * quaternion3);
		case FBXRotationOrder.OrderXYZ:
			return Model.Document.MatrixBuffer.Rotate(quaternion3 * quaternion2 * quaternion);
		default:
			if (assetLoaderContext.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning($"Matrix rotation type not supported:{rotationOrder}");
			}
			return Model.Document.MatrixBuffer.Identity;
		}
	}

	public void Load(FBXMatrices matrices)
	{
		Array.Copy(matrices._matrices, 0, _matrices, 0, 14);
	}

	public virtual void Reset(FBXModel model)
	{
		Model = model;
		for (int i = 0; i < 14; i++)
		{
			_matrices[i] = DefaultMatrixValue((FBXMatrixType)i);
			_fieldsWithValues[i, 0] = false;
			_fieldsWithValues[i, 1] = false;
			_fieldsWithValues[i, 2] = false;
		}
	}

	public void CopyTo(FBXMatrices matrices)
	{
		for (int i = 0; i < _matrices.Length; i++)
		{
			matrices._matrices[i] = _matrices[i];
		}
		for (int j = 0; j < _fieldsWithValues.GetLength(0); j++)
		{
			for (int k = 0; k < _fieldsWithValues.GetLength(1); k++)
			{
				matrices._fieldsWithValues[j, k] = _fieldsWithValues[j, k];
			}
		}
	}
}
