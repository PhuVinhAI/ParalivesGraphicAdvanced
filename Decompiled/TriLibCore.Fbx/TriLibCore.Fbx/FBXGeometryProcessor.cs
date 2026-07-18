using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXGeometryProcessor
{
	private readonly float[] _elements;

	private readonly int _elementsCount;

	private readonly PropertyAccessorFloat _values;

	private readonly PropertyAccessorFloat _weights;

	private readonly PropertyAccessorInt _indices;

	private readonly bool _byIndexMapping;

	private readonly FBXMeshMappingType _mappingType;

	public FBXGeometryProcessor(PropertyAccessorFloat values, PropertyAccessorInt indices, PropertyAccessorFloat weights, int elementsCount, bool byIndexMapping, FBXMeshMappingType mappingType)
	{
		_values = values;
		_indices = indices;
		_weights = weights;
		_elementsCount = elementsCount;
		_elements = new float[_elementsCount];
		_byIndexMapping = byIndexMapping;
		_mappingType = mappingType;
	}

	public IList<float> GetValues(int vertexIndex, int polygonIndex, int polygonVertexIndex)
	{
		return _mappingType switch
		{
			FBXMeshMappingType.ByVertex => GetValuesByVertex(vertexIndex), 
			FBXMeshMappingType.ByPolygon => GetValuesByPolygon(polygonIndex), 
			FBXMeshMappingType.ByPolygonVertex => GetValuesByPolygonVertex(polygonVertexIndex), 
			FBXMeshMappingType.AllSame => GetValuesAllSame(), 
			_ => throw new Exception("Invalid FBX mesh layer mapping type."), 
		};
	}

	public float GetWeight(int vertexIndex, int polygonIndex, int polygonVertexIndex)
	{
		return _mappingType switch
		{
			FBXMeshMappingType.ByVertex => GetWeightByVertex(vertexIndex), 
			FBXMeshMappingType.ByPolygon => GetWeightByPolygon(polygonIndex), 
			FBXMeshMappingType.ByPolygonVertex => GetWeightByPolygonVertex(polygonVertexIndex), 
			FBXMeshMappingType.AllSame => GetWeightAllSame(), 
			_ => throw new Exception("Invalid FBX mesh layer mapping type."), 
		};
	}

	private int FixIndex(int index)
	{
		return Mathf.Clamp(index, 0, _values.Count - 1);
	}

	private int FixWeightIndex(int index)
	{
		return Mathf.Clamp(index, 0, _weights.Count - 1);
	}

	private IList<float> GetValuesByVertex(int vertexIndex)
	{
		Array.Clear(_elements, 0, _elementsCount);
		int num = vertexIndex * _elementsCount;
		for (int i = 0; i < _elementsCount; i++)
		{
			int index = num + i;
			index = FixIndex(index);
			_elements[i] = _values[index];
		}
		return _elements;
	}

	private IList<float> GetValuesAllSame()
	{
		Array.Clear(_elements, 0, _elementsCount);
		int num = 0;
		for (int i = 0; i < _elementsCount; i++)
		{
			int index = num + i;
			index = FixIndex(index);
			_elements[i] = _values[index];
		}
		return _elements;
	}

	private IList<float> GetValuesByPolygon(int polygonIndex)
	{
		Array.Clear(_elements, 0, _elementsCount);
		int num = (_byIndexMapping ? (_indices[polygonIndex] * _elementsCount) : (polygonIndex * _elementsCount));
		for (int i = 0; i < _elementsCount; i++)
		{
			if (num < 0)
			{
				_elements[i] = 0f;
				continue;
			}
			int index = num + i;
			index = FixIndex(index);
			_elements[i] = _values[index];
		}
		return _elements;
	}

	private IList<float> GetValuesByPolygonVertex(int polygonVertexIndex)
	{
		Array.Clear(_elements, 0, _elementsCount);
		int num = (_byIndexMapping ? (_indices[polygonVertexIndex] * _elementsCount) : (polygonVertexIndex * _elementsCount));
		for (int i = 0; i < _elementsCount; i++)
		{
			if (num < 0)
			{
				_elements[i] = 0f;
				continue;
			}
			int index = num + i;
			index = FixIndex(index);
			_elements[i] = _values[index];
		}
		return _elements;
	}

	private float GetWeightByVertex(int vertexIndex)
	{
		int index = vertexIndex;
		index = FixWeightIndex(index);
		return _weights[index];
	}

	private float GetWeightAllSame()
	{
		int index = 0;
		index = FixWeightIndex(index);
		return _weights[index];
	}

	private float GetWeightByPolygon(int polygonIndex)
	{
		int num = (_byIndexMapping ? _indices[polygonIndex] : polygonIndex);
		if (num < 0)
		{
			return 0f;
		}
		int index = num;
		index = FixWeightIndex(index);
		return _weights[index];
	}

	private float GetWeightByPolygonVertex(int polygonVertexIndex)
	{
		int num = (_byIndexMapping ? _indices[polygonVertexIndex] : polygonVertexIndex);
		if (num < 0)
		{
			return 0f;
		}
		int index = num;
		index = FixWeightIndex(index);
		return _weights[index];
	}
}
