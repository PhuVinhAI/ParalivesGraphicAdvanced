using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXAnimatedMatrices : FBXMatrices
{
	private readonly Vector4[,] _tangentsAndWeights = new Vector4[14, 3];

	public Vector4 GetTangentsAndWeights(FBXMatrixType matrixType, int fieldIndex)
	{
		return _tangentsAndWeights[(int)matrixType, fieldIndex];
	}

	public void UpdateField(FBXMatrixType matrixType, int fieldIndex, float value, Vector4 tangentsAndWeights, bool includeModel = true)
	{
		UpdateField(matrixType, fieldIndex, value, includeModel);
		_tangentsAndWeights[(int)matrixType, fieldIndex] = tangentsAndWeights;
	}

	public void CopyTo(FBXAnimatedMatrices animatedMatrices)
	{
		CopyTo((FBXMatrices)animatedMatrices);
		for (int i = 0; i < _tangentsAndWeights.GetLength(0); i++)
		{
			for (int j = 0; j < _tangentsAndWeights.GetLength(1); j++)
			{
				animatedMatrices._tangentsAndWeights[i, j] = _tangentsAndWeights[i, j];
			}
		}
	}

	public override void Reset(FBXModel model)
	{
		base.Reset(model);
		for (int i = 0; i < 14; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				_tangentsAndWeights[i, j] = default(Vector4);
			}
		}
	}
}
