using System;
using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace TriLibCore.Geometries;

public class GeometryGroup<TVertexData> : IGeometryGroup<TVertexData>, IGeometryGroup, IObject, IDisposable where TVertexData : struct, IVertexData
{
	private const int BoneWeightVerticesCapacity = 4;

	private Mesh _mesh;

	private bool _hasNormals;

	private bool _hasTangents;

	private bool _hasColors;

	private bool _hasUV1;

	private bool _hasUV2;

	private bool _hasUV3;

	private bool _hasUV4;

	private bool _hasBones;

	private bool _hasInvalidNormals;

	private IList<BoneWeight1>[] _rawBoneWeights;

	public string Name { get; set; }

	public bool Used { get; set; }

	public IList<BoneWeight1>[] RawBoneWeights
	{
		get
		{
			return _rawBoneWeights;
		}
		set
		{
			_rawBoneWeights = value;
		}
	}

	public IList<BoneWeight> ProcessedBoneWeights { get; set; }

	public IList<TVertexData> VerticesData { get; private set; }

	public int VerticesDataCount => VerticesData.Count;

	public Dictionary<int, IGeometry> GeometriesData { get; private set; }

	public IList<IBlendShapeKey> BlendShapeKeys { get; set; }

	public int VerticesCount { get; set; }

	public int VerticesCapacity { get; set; }

	public int GeometriesCapacity { get; set; }

	public int BonesCapacity { get; set; }

	public IEnumerable<Vector3> VerticesStream
	{
		get
		{
			for (int i = 0; i < VerticesData.Count; i++)
			{
				yield return VerticesData[i].Position;
			}
		}
	}

	public IEnumerable<Vector3> NormalsStream
	{
		get
		{
			for (int i = 0; i < VerticesData.Count; i++)
			{
				yield return VerticesData[i].Normal;
			}
		}
	}

	public Vector3 Pivot { get; set; }

	public void TransferToBlendShape(IGeometryGroup @base, IBlendShapeKey blendShapeKey, IList<int> originalVertexIndices)
	{
		SinglyLinkedList<Vector3> singlyLinkedList = new SinglyLinkedList<Vector3>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>(VerticesData.Count);
		IEnumerable<Vector3> verticesStream = @base.VerticesStream;
		int num = 0;
		foreach (Vector3 item in verticesStream)
		{
			int key = originalVertexIndices[num];
			if (!dictionary.ContainsKey(key))
			{
				singlyLinkedList.Add(VerticesData[num].Position - item);
				dictionary.Add(key, dictionary.Count);
			}
			num++;
		}
		blendShapeKey.Vertices = singlyLinkedList;
		blendShapeKey.IndexMap = dictionary;
	}

	public void Dispose()
	{
	}

	public virtual void Setup(AssetLoaderContext assetLoaderContext, int verticesCount, int verticesCapacity, int geometriesCapacity, int bonesCapacity)
	{
		VerticesData = new SinglyLinkedList<TVertexData>();
		GeometriesData = new Dictionary<int, IGeometry>(geometriesCapacity);
		RawBoneWeights = ((bonesCapacity == 0) ? null : new IList<BoneWeight1>[verticesCount]);
		VerticesCount = verticesCount;
		VerticesCapacity = verticesCapacity;
		GeometriesCapacity = geometriesCapacity;
		BonesCapacity = bonesCapacity;
	}

	public void AddBoneWeight(int vertexIndex, BoneWeight1 boneWeight1)
	{
		if (vertexIndex >= RawBoneWeights.Length)
		{
			Array.Resize(ref _rawBoneWeights, vertexIndex * 2);
		}
		IList<BoneWeight1> list = RawBoneWeights[vertexIndex] ?? new List<BoneWeight1>(4);
		list.Add(boneWeight1);
		RawBoneWeights[vertexIndex] = list;
		_hasBones = true;
	}

	public int AddVertex(AssetLoaderContext assetLoaderContext, int vertexIndex, TVertexData vertexData)
	{
		if (vertexData.UsesBoneWeight)
		{
			vertexData.BoneWeight = ListUtils.FixIndex(vertexIndex, ProcessedBoneWeights);
		}
		if (assetLoaderContext.Options.SwapUVs)
		{
			Vector2 uV = vertexData.UV1;
			vertexData.UV1 = vertexData.UV2;
			vertexData.UV2 = uV;
		}
		_hasInvalidNormals |= Mathf.Abs(vertexData.Normal.x) > 1f || Mathf.Abs(vertexData.Normal.y) > 1f || Mathf.Abs(vertexData.Normal.z) > 1f;
		_hasNormals |= vertexData.Normal != default(Vector3);
		_hasTangents |= (Vector3)vertexData.Tangent != default(Vector3);
		_hasColors |= vertexData.Color != default(Color);
		_hasUV1 |= vertexData.UV1 != default(Vector2);
		_hasUV2 |= vertexData.UV2 != default(Vector2);
		_hasUV3 |= vertexData.UV3 != default(Vector2);
		_hasUV4 |= vertexData.UV4 != default(Vector2);
		VerticesData.Add(vertexData);
		return VerticesData.Count - 1;
	}

	public virtual TGeometry GetGeometry<TGeometry>(AssetLoaderContext assetLoaderContext, int materialIndex, bool isQuad) where TGeometry : class, IGeometry, new()
	{
		isQuad &= assetLoaderContext.Options.KeepQuads;
		int key = (isQuad ? (1073741823 + materialIndex) : materialIndex);
		if (!GeometriesData.TryGetValue(key, out var value))
		{
			value = new TGeometry();
			value.GeometryGroup = this;
			value.IsQuad = isQuad;
			value.Index = GeometriesData.Count;
			value.OriginalIndex = value.Index;
			value.MaterialIndex = materialIndex;
			value.OriginalVertexIndices = new List<int>(VerticesCapacity);
			value.VertexDataIndices = new List<int>(VerticesCapacity);
			GeometriesData.Add(materialIndex, value);
		}
		return (TGeometry)value;
	}

	public Mesh GenerateMesh(AssetLoaderContext assetLoaderContext, Matrix4x4[] bindPoses = null)
	{
		if (VerticesData is SinglyLinkedList<TVertexData> singlyLinkedList)
		{
			singlyLinkedList.SetupFastAccess();
		}
		_mesh = new Mesh
		{
			name = Name
		};
		if (VerticesData.Count > 0)
		{
			if ((!_hasNormals || _hasInvalidNormals) && !assetLoaderContext.Options.UseUnityNativeNormalCalculator)
			{
				if (assetLoaderContext.Options.ShowLoadingWarnings)
				{
					Debug.Log("Mesh [" + Name + "] has no normals. TriLib will calculate them.");
				}
				NormalSolver.CalculateNormals(VerticesData, GeometriesData, assetLoaderContext);
			}
			if (assetLoaderContext.Options.MergeVertices)
			{
				MergeVertices(assetLoaderContext);
			}
			if (assetLoaderContext.Options.DoubleSidedMaterials)
			{
				int count = VerticesData.Count;
				for (int i = 0; i < count; i++)
				{
					TVertexData item = VerticesData[i];
					item.Normal = -item.Normal;
					VerticesData.Add(item);
				}
				int count2 = GeometriesData.Count;
				int num = 0;
				List<int> list = new List<int>(count2);
				foreach (KeyValuePair<int, IGeometry> geometriesDatum in GeometriesData)
				{
					IGeometry value = geometriesDatum.Value;
					for (int j = 0; j < value.OriginalVertexIndices.Count; j++)
					{
						int b = value.OriginalVertexIndices[j];
						num = Mathf.Max(num, b);
					}
					list.Add(geometriesDatum.Key);
				}
				num++;
				foreach (int item2 in list)
				{
					IGeometry geometry = GeometriesData[item2];
					Geometry geometry2 = new Geometry();
					geometry2.GeometryGroup = geometry.GeometryGroup;
					geometry2.IsQuad = geometry.IsQuad;
					geometry2.MaterialIndex = geometry.MaterialIndex;
					geometry2.Index = count2 + geometry.Index;
					geometry2.OriginalIndex = geometry.OriginalIndex;
					geometry2.VertexDataIndices = new List<int>(geometry.VertexDataIndices.Count);
					geometry2.OriginalVertexIndices = new List<int>(geometry.OriginalVertexIndices.Count);
					if (geometry.IsQuad)
					{
						for (int k = 0; k < geometry.VertexDataIndices.Count; k += 4)
						{
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[k + 3]);
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[k + 2]);
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[k + 1]);
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[k]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[k + 3]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[k + 2]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[k + 1]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[k]);
						}
					}
					else
					{
						for (int l = 0; l < geometry.VertexDataIndices.Count; l += 3)
						{
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[l + 2]);
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[l + 1]);
							geometry2.VertexDataIndices.Add(count + geometry.VertexDataIndices[l]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[l + 2]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[l + 1]);
							geometry2.OriginalVertexIndices.Add(num + geometry.OriginalVertexIndices[l]);
						}
					}
					GeometriesData.Add(geometry2.Index, geometry2);
				}
				if (BlendShapeKeys != null)
				{
					for (int m = 0; m < BlendShapeKeys.Count; m++)
					{
						IBlendShapeKey blendShapeKey = BlendShapeKeys[m];
						foreach (KeyValuePair<int, int> item3 in blendShapeKey.IndexMap)
						{
							blendShapeKey.IndexMap.Add(num + item3.Key, item3.Value);
						}
					}
				}
			}
			for (int n = 0; n < VerticesData.Count; n++)
			{
				TVertexData value2 = VerticesData[n];
				value2.Position += Pivot;
				VerticesData[n] = value2;
			}
			_mesh.SetVertexBufferParams(VerticesData.Count, VerticesData[0].GetLayout());
			if (VerticesData is SinglyLinkedList<TVertexData> collection)
			{
				List<TVertexData> data = new List<TVertexData>(collection);
				_mesh.SetVertexBufferData(data, 0, 0, VerticesData.Count);
			}
			else
			{
				_mesh.SetVertexBufferData((List<TVertexData>)VerticesData, 0, 0, VerticesData.Count);
			}
			int num2 = 0;
			foreach (IGeometry value3 in GeometriesData.Values)
			{
				if (value3 != null)
				{
					num2 += value3.VertexDataIndices.Count;
				}
			}
			_mesh.SetIndexBufferParams(num2, IndexFormat.UInt32);
			int num3 = 0;
			int num4 = 0;
			foreach (IGeometry value4 in GeometriesData.Values)
			{
				if (value4 != null)
				{
					SubMeshDescriptor descriptor = value4.GetDescriptor(num3);
					_mesh.subMeshCount = GeometriesData.Count;
					_mesh.SetIndexBufferData((List<int>)value4.VertexDataIndices, 0, num3, descriptor.indexCount);
					_mesh.SetSubMesh(num4++, descriptor);
					num3 += descriptor.indexCount;
				}
			}
			if (!_hasTangents || !assetLoaderContext.Options.ImportTangents)
			{
				_mesh.RecalculateTangents();
			}
			if (BlendShapeKeys != null)
			{
				for (int num5 = 0; num5 < BlendShapeKeys.Count; num5++)
				{
					ProcessBlendShapeKey(assetLoaderContext, BlendShapeKeys[num5]);
				}
			}
			_mesh.RecalculateBounds();
			_mesh.bindposes = bindPoses;
			if (!_hasBones)
			{
				_mesh.boneWeights = null;
			}
			if (!_hasUV1)
			{
				_mesh.uv = null;
			}
			if (!_hasUV2)
			{
				_mesh.uv2 = null;
			}
			if (!_hasUV3)
			{
				_mesh.uv3 = null;
			}
			if (!_hasUV4)
			{
				_mesh.uv4 = null;
			}
			if (!_hasColors)
			{
				_mesh.colors = null;
			}
			_mesh.uv5 = null;
			if (assetLoaderContext.Options.OptimizeMeshes)
			{
				_mesh.Optimize();
			}
			_mesh.UploadMeshData(!assetLoaderContext.Options.ReadEnabled);
		}
		return _mesh;
	}

	private void MergeVertices(AssetLoaderContext assetLoaderContext)
	{
		if (VerticesData == null || VerticesData.Count == 0)
		{
			return;
		}
		int count = VerticesData.Count;
		Dictionary<TVertexData, int> dictionary = new Dictionary<TVertexData, int>(8);
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>(8);
		for (int i = 0; i < VerticesData.Count; i++)
		{
			TVertexData key = VerticesData[i];
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = dictionary.Count;
				dictionary2.Add(i, value);
				dictionary.Add(key, value);
			}
			else
			{
				dictionary2.Add(i, value);
			}
		}
		foreach (KeyValuePair<int, IGeometry> geometriesDatum in GeometriesData)
		{
			for (int j = 0; j < geometriesDatum.Value.VertexDataIndices.Count; j++)
			{
				int key2 = geometriesDatum.Value.VertexDataIndices[j];
				if (dictionary2.TryGetValue(key2, out var value2))
				{
					geometriesDatum.Value.VertexDataIndices[j] = value2;
				}
			}
		}
		List<TVertexData> list = new List<TVertexData>(dictionary.Count);
		foreach (KeyValuePair<TVertexData, int> item in dictionary)
		{
			list.Add(item.Key);
		}
		VerticesData = list;
		if (assetLoaderContext.Options.ShowLoadingWarnings)
		{
			Debug.Log($"Merged vertices from mesh [{Name}]. Before: {count}. After: {VerticesData.Count}");
		}
	}

	public void ProcessBlendShapeKey(AssetLoaderContext assetLoaderContext, IBlendShapeKey blendShapeKey)
	{
		if (blendShapeKey.Vertices == null)
		{
			return;
		}
		Vector3[] array = new Vector3[VerticesData.Count];
		Vector3[] array2 = ((assetLoaderContext.Options.CalculateBlendShapeNormals || (assetLoaderContext.Options.ImportBlendShapeNormals && blendShapeKey.Normals != null)) ? new Vector3[VerticesData.Count] : null);
		Vector3[] array3 = ((assetLoaderContext.Options.CalculateBlendShapeNormals || (assetLoaderContext.Options.ImportBlendShapeNormals && blendShapeKey.Tangents != null)) ? new Vector3[VerticesData.Count] : null);
		foreach (IGeometry value2 in GeometriesData.Values)
		{
			if (value2 == null)
			{
				continue;
			}
			for (int i = 0; i < value2.OriginalVertexIndices.Count; i++)
			{
				int key = value2.OriginalVertexIndices[i];
				if (!blendShapeKey.IndexMap.TryGetValue(key, out var value))
				{
					continue;
				}
				int num = value2.VertexDataIndices[i];
				array[num] = blendShapeKey.Vertices[value];
				if (assetLoaderContext.Options.ImportBlendShapeNormals)
				{
					if (array2 != null)
					{
						array2[num] = blendShapeKey.Normals[value];
					}
					if (array3 != null)
					{
						array3[num] = blendShapeKey.Tangents[value];
					}
				}
			}
		}
		if (!assetLoaderContext.Options.ImportBlendShapeNormals && assetLoaderContext.Options.CalculateBlendShapeNormals)
		{
			Vector3[] array4 = new Vector3[VerticesData.Count];
			for (int j = 0; j < array4.Length; j++)
			{
				array4[j] = VerticesData[j].Position + array[j];
			}
			array2 = NormalSolver.CalculateNormals(array4, GeometriesData, assetLoaderContext);
			if (_hasUV1 || _hasUV2 || _hasUV3 || _hasUV4)
			{
				array3 = TangentSolver.CalculateTangents(array4, array2, GeometriesData, VerticesData, assetLoaderContext);
				for (int k = 0; k < array3.Length; k++)
				{
					array3[k] -= (Vector3)VerticesData[k].Tangent;
				}
			}
			for (int l = 0; l < array2.Length; l++)
			{
				array2[l] -= VerticesData[l].Normal;
			}
		}
		string text = blendShapeKey.Name;
		if (_mesh.GetBlendShapeIndex(text) >= 0)
		{
			text += "(0)";
		}
		_mesh.AddBlendShapeFrame(text, blendShapeKey.FrameWeight, array, array2, array3);
	}

	public void LimitBoneWeights(AssetLoaderContext assetLoaderContext)
	{
		if (!_hasBones)
		{
			return;
		}
		ProcessedBoneWeights = new BoneWeight[RawBoneWeights.Length];
		for (int i = 0; i < RawBoneWeights.Length; i++)
		{
			IList<BoneWeight1> list = RawBoneWeights[i];
			if (list == null)
			{
				continue;
			}
			List<BoneWeight1> list2 = (List<BoneWeight1>)list;
			list2.Sort((BoneWeight1 a, BoneWeight1 b) => b.weight.CompareTo(a.weight));
			int num = Mathf.Min(4, list.Count);
			float num2 = 0f;
			for (int num3 = 0; num3 < num; num3++)
			{
				num2 += list2[num3].weight;
			}
			if (Mathf.Abs(num2) >= 0f)
			{
				float num4 = 1f / num2;
				for (int num5 = 0; num5 < num; num5++)
				{
					BoneWeight1 value = list2[num5];
					value.weight *= num4;
					list2[num5] = value;
				}
			}
			BoneWeight value2 = default(BoneWeight);
			if (num >= 1)
			{
				value2.boneIndex0 = list2[0].boneIndex;
				value2.weight0 = list2[0].weight;
			}
			if (num >= 2)
			{
				value2.boneIndex1 = list2[1].boneIndex;
				value2.weight1 = list2[1].weight;
			}
			if (num >= 3)
			{
				value2.boneIndex2 = list2[2].boneIndex;
				value2.weight2 = list2[2].weight;
			}
			if (num >= 4)
			{
				value2.boneIndex3 = list2[3].boneIndex;
				value2.weight3 = list2[3].weight;
			}
			ProcessedBoneWeights[i] = value2;
		}
	}
}
