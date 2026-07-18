using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXBlendShapeChannels
{
	public const int MaxChannels = 512;

	private readonly float[] _matrices = new float[512];

	private readonly bool[] _fieldsWithValues = new bool[512];

	private readonly Vector4[] _tangentsAndWeights = new Vector4[512];

	private int _currentFieldIndex;

	public Dictionary<string, int> FieldIndices { get; } = new Dictionary<string, int>(512);

	public int GetChannelIndex(string channelName)
	{
		if (!FieldIndices.TryGetValue(channelName, out var value))
		{
			value = _currentFieldIndex++;
			FieldIndices.Add(channelName, value);
		}
		return value;
	}

	public Vector4 GetTangentsAndWeights(int channelIndex)
	{
		return _tangentsAndWeights[channelIndex];
	}

	public void Update(int channelIndex, float matrix, Vector4 tangentsAndWeights)
	{
		_fieldsWithValues[channelIndex] = true;
		_matrices[channelIndex] = matrix;
		_tangentsAndWeights[channelIndex] = tangentsAndWeights;
	}

	public bool HasMatrix(int channelIndex)
	{
		return _fieldsWithValues[channelIndex];
	}

	public float GetMatrix(int channelIndex)
	{
		bool num = HasMatrix(channelIndex);
		float result = _matrices[channelIndex];
		if (!num)
		{
			return 0f;
		}
		return result;
	}

	public void Load(FBXBlendShapeChannels matrices)
	{
		Array.Copy(matrices._matrices, 0, _matrices, 0, 14);
	}

	public void Reset()
	{
		for (int i = 0; i < 512; i++)
		{
			_matrices[i] = 0f;
			_fieldsWithValues[i] = false;
			_tangentsAndWeights[i] = default(Vector4);
		}
		FieldIndices.Clear();
		_currentFieldIndex = 0;
	}
}
