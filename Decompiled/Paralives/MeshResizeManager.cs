using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class MeshResizeManager
{
	private static Mesh _originalMesh;

	private static Vector3 _targetSize;

	private static Vector3 _sliceMin;

	private static Vector3 _sliceMax;

	private static Vector3 _tileOffsetZ;

	private static bool _isTiled;

	private static bool _tileStretch;

	private static Vector3 _pivot = Vector3.one;

	private static Vector3 _scaleMin = default(Vector3);

	private static Vector3 _scaleMax = default(Vector3);

	private static Vector3 _scale = default(Vector3);

	private static Vector3 _modelMinimum = default(Vector3);

	private static Vector3 _modelMaximum = default(Vector3);

	private static Vector3 _originalSize;

	private static Vector3 _originalCenterPos;

	private static Vector3[] _originalVertices;

	private static Vector3[] _modifiedVertices;

	private static Vector3[] _originalNormals;

	private static Vector2[] _originalUV1;

	private static Vector2[] _originalUV2;

	private static Color[] _originalVertexColors;

	private static Vector3[] _boundsRelativePositions;

	private static int[][] _subMeshTriangles;

	private static Vector3[] _slices = new Vector3[27]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 0f, -1f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, -1f, 0f),
		new Vector3(0f, -1f, -1f),
		new Vector3(0f, -1f, 1f),
		new Vector3(0f, 1f, 0f),
		new Vector3(0f, 1f, -1f),
		new Vector3(0f, 1f, 1f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(-1f, 0f, -1f),
		new Vector3(-1f, 0f, 1f),
		new Vector3(-1f, -1f, 0f),
		new Vector3(-1f, -1f, -1f),
		new Vector3(-1f, -1f, 1f),
		new Vector3(-1f, 1f, 0f),
		new Vector3(-1f, 1f, -1f),
		new Vector3(-1f, 1f, 1f),
		new Vector3(1f, 0f, 0f),
		new Vector3(1f, 0f, -1f),
		new Vector3(1f, 0f, 1f),
		new Vector3(1f, -1f, 0f),
		new Vector3(1f, -1f, -1f),
		new Vector3(1f, -1f, 1f),
		new Vector3(1f, 1f, 0f),
		new Vector3(1f, 1f, -1f),
		new Vector3(1f, 1f, 1f)
	};

	private static int[] _submeshOffsetX = new int[3] { 9, 0, 18 };

	private static int[] _submeshOffsetY = new int[3] { 3, 0, 6 };

	private static int[] _submeshOffsetZ = new int[3] { 1, 0, 2 };

	private static Vector3 _tileStretchOffsetMin = Vector3.one * float.PositiveInfinity;

	private static Vector3 _tileStretchOffsetMax = Vector3.one * float.NegativeInfinity;

	private static int[][] _originalMeshTriangles;

	private static AssetMesh _meshDataReference;

	public static Mesh ResizeMesh(AssetMesh meshData, float3 targetSize, bool3 axesResizable, Vector3 pivot, Mesh baseMesh = null)
	{
		_meshDataReference = meshData;
		if (meshData == null || meshData.Mesh == null)
		{
			return null;
		}
		_originalMesh = meshData.Mesh;
		_targetSize = targetSize;
		_isTiled = meshData.IsTiled;
		_tileStretch = meshData.AllowsTilingStretch;
		_sliceMin = new Vector3(meshData.SliceXMin, meshData.SliceYMin, meshData.SliceZMin);
		_sliceMax = new Vector3(meshData.SliceXMax, meshData.SliceYMax, meshData.SliceZMax);
		_tileOffsetZ = new Vector3(0f, meshData.TileOffsetZY, 0f);
		SetupMeshData();
		_pivot = pivot;
		if (!axesResizable.x)
		{
			_targetSize.x = _originalSize.x;
		}
		if (!axesResizable.y)
		{
			_targetSize.y = _originalSize.y;
		}
		if (!axesResizable.z)
		{
			_targetSize.z = _originalSize.z;
		}
		SetupSlices();
		SetupVertices();
		CalculatePartSizes();
		return ProcessMesh(baseMesh);
	}

	private static void SetupMeshData()
	{
		_originalSize = _originalMesh.bounds.size;
		if (_originalSize.x == 0f)
		{
			_originalSize.x = 1.1920929E-07f;
		}
		if (_originalSize.y == 0f)
		{
			_originalSize.y = 1.1920929E-07f;
		}
		if (_originalSize.z == 0f)
		{
			_originalSize.z = 1.1920929E-07f;
		}
		_originalCenterPos = _originalMesh.bounds.center;
		_originalVertices = _originalMesh.vertices;
		_originalNormals = _originalMesh.normals;
		_originalUV1 = _originalMesh.uv;
		_originalUV2 = _originalMesh.uv2;
		_originalVertexColors = _originalMesh.colors;
		_originalMeshTriangles = new int[_originalMesh.subMeshCount][];
		for (int i = 0; i < _originalMesh.subMeshCount; i++)
		{
			_originalMeshTriangles[i] = _originalMesh.GetTriangles(i);
		}
		_boundsRelativePositions = new Vector3[_originalVertices.Length];
		for (int j = 0; j < _boundsRelativePositions.Length; j++)
		{
			Vector3 vector = _originalVertices[j];
			_boundsRelativePositions[j] = new Vector3(0.5f + (vector.x - _originalCenterPos.x) / _originalSize.x, 0.5f + (vector.y - _originalCenterPos.y) / _originalSize.y, 0.5f + (vector.z - _originalCenterPos.z) / _originalSize.z);
		}
		_modelMinimum = -_originalSize / 2f + _originalCenterPos;
		_modelMaximum = _originalSize / 2f + _originalCenterPos;
	}

	private static Mesh ProcessMesh(Mesh baseMesh)
	{
		if (_meshDataReference.TiledTriangles == null)
		{
			_meshDataReference.TiledTriangles = new int[27][];
		}
		if (_meshDataReference.TiledVertices == null)
		{
			_meshDataReference.TiledVertices = new Vector3[27][];
		}
		CalculateStretchedOffsets();
		int[][] array = new int[27][];
		Vector3[][] array2 = new Vector3[27][];
		int num = 0;
		for (int i = 0; i < 27; i++)
		{
			if (_subMeshTriangles[i].Length != 0)
			{
				int num2 = i;
				Vector3[][] array3 = array2;
				int num3 = i;
				(int[], Vector3[]) tuple = TileMesh(_subMeshTriangles[i], _slices[i], calculating: false, i);
				array[num2] = tuple.Item1;
				array3[num3] = tuple.Item2;
				num += array[i].Length;
			}
		}
		int[] array4 = new int[num];
		Vector3[] array5 = new Vector3[num];
		Vector2[] array6 = new Vector2[num];
		Vector2[] array7 = new Vector2[num];
		Vector3[] array8 = new Vector3[num];
		Color[] array9 = new Color[num];
		int num4 = 0;
		for (int j = 0; j < 27; j++)
		{
			if (_subMeshTriangles[j].Length == 0)
			{
				continue;
			}
			for (int k = 0; k < array[j].Length; k++)
			{
				int num5 = array[j][k];
				Vector3 vector = array2[j][num5];
				if (_originalSize.y <= 0.0001f)
				{
					vector.y += 0.0001f;
				}
				array5[num4] = vector;
				if (_originalUV1.Length != 0)
				{
					if (num5 >= _originalUV1.Length)
					{
						num5 %= _originalUV1.Length;
					}
					array6[num4] = _originalUV1[num5];
				}
				if (_originalUV2.Length != 0)
				{
					if (num5 >= _originalUV2.Length)
					{
						num5 %= _originalUV2.Length;
					}
					array7[num4] = _originalUV2[num5];
				}
				if (_originalNormals.Length != 0)
				{
					if (num5 >= _originalNormals.Length)
					{
						num5 %= _originalNormals.Length;
					}
					array8[num4] = _originalNormals[num5];
				}
				if (_originalVertexColors.Length != 0)
				{
					if (num5 >= _originalVertexColors.Length)
					{
						num5 %= _originalVertexColors.Length;
					}
					array9[num4] = _originalVertexColors[num5];
				}
				array4[num4] = num4;
				num4++;
			}
		}
		IndexFormat indexFormat = IndexFormat.UInt16;
		if (array4.Length >= 65535)
		{
			indexFormat = IndexFormat.UInt32;
		}
		Mesh mesh = baseMesh;
		if (mesh == null)
		{
			mesh = new Mesh();
		}
		else if (mesh.vertices.Length != array5.Length)
		{
			Object.Destroy(mesh);
			mesh = new Mesh();
		}
		mesh.indexFormat = indexFormat;
		mesh.vertices = array5;
		mesh.triangles = array4;
		mesh.uv = array6;
		mesh.uv2 = array7;
		mesh.normals = array8;
		mesh.colors = array9;
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();
		return mesh;
	}

	private static void CalculateStretchedOffsets()
	{
		_tileStretchOffsetMin = Vector3.one * float.PositiveInfinity;
		_tileStretchOffsetMax = Vector3.one * float.NegativeInfinity;
		for (int i = 0; i < 27; i++)
		{
			if (_subMeshTriangles[i].Length == 0 || (_slices[i].x != 0f && _slices[i].y != 0f && _slices[i].z != 0f))
			{
				continue;
			}
			(int[], Vector3[]) tuple = TileMesh(_subMeshTriangles[i], _slices[i], calculating: true, i);
			int[] item = tuple.Item1;
			Vector3[] item2 = tuple.Item2;
			foreach (int num in item)
			{
				Vector3 vector = item2[num];
				if (_slices[i].x == 0f && vector.x < _tileStretchOffsetMin.x)
				{
					_tileStretchOffsetMin.x = vector.x;
				}
				if (_slices[i].x == 0f && vector.x > _tileStretchOffsetMax.x)
				{
					_tileStretchOffsetMax.x = vector.x;
				}
				if (_slices[i].y == 0f && vector.y < _tileStretchOffsetMin.y)
				{
					_tileStretchOffsetMin.y = vector.y;
				}
				if (_slices[i].y == 0f && vector.y > _tileStretchOffsetMax.y)
				{
					_tileStretchOffsetMax.y = vector.y;
				}
				if (_slices[i].z == 0f && vector.z < _tileStretchOffsetMin.z)
				{
					_tileStretchOffsetMin.z = vector.z;
				}
				if (_slices[i].z == 0f && vector.z > _tileStretchOffsetMax.z)
				{
					_tileStretchOffsetMax.z = vector.z;
				}
			}
		}
	}

	private static void SetupVertices()
	{
		_modifiedVertices = new Vector3[_originalVertices.Length];
		for (int i = 0; i < _modifiedVertices.Length; i++)
		{
			_modifiedVertices[i].x = _originalVertices[i].x + _originalCenterPos.x;
			_modifiedVertices[i].y = _originalVertices[i].y + _originalCenterPos.y;
			_modifiedVertices[i].z = _originalVertices[i].z + _originalCenterPos.z;
		}
	}

	private static void SetupSlices()
	{
		int[] array = new int[27];
		_subMeshTriangles = new int[27][];
		int[] array2 = _originalMeshTriangles[0];
		int[] array3 = new int[array2.Length];
		for (int i = 0; i < array2.Length - 2; i += 3)
		{
			Vector3 vector = _originalVertices[array2[i]];
			Vector3 vector2 = _originalVertices[array2[i + 1]];
			Vector3 vector3 = _originalVertices[array2[i + 2]];
			float num = ((vector.x > vector2.x) ? ((vector.x > vector3.x) ? vector.x : vector3.x) : ((vector2.x > vector3.x) ? vector2.x : vector3.x));
			float num2 = ((vector.y > vector2.y) ? ((vector.y > vector3.y) ? vector.y : vector3.y) : ((vector2.y > vector3.y) ? vector2.y : vector3.y));
			float num3 = ((vector.z > vector2.z) ? ((vector.z > vector3.z) ? vector.z : vector3.z) : ((vector2.z > vector3.z) ? vector2.z : vector3.z));
			float num4 = ((vector.x < vector2.x) ? ((vector.x < vector3.x) ? vector.x : vector3.x) : ((vector2.x < vector3.x) ? vector2.x : vector3.x));
			float num5 = ((vector.y < vector2.y) ? ((vector.y < vector3.y) ? vector.y : vector3.y) : ((vector2.y < vector3.y) ? vector2.y : vector3.y));
			float num6 = ((vector.z < vector2.z) ? ((vector.z < vector3.z) ? vector.z : vector3.z) : ((vector2.z < vector3.z) ? vector2.z : vector3.z));
			int num7 = ((num - _modelMinimum.x < _sliceMin.x) ? (-1) : ((_modelMaximum.x - num4 < _sliceMax.x) ? 1 : 0));
			int num8 = ((num2 - _modelMinimum.y < _sliceMin.y) ? (-1) : ((_modelMaximum.y - num5 < _sliceMax.y) ? 1 : 0));
			int num9 = ((num3 - _modelMinimum.z < _sliceMin.z) ? (-1) : ((_modelMaximum.z - num6 < _sliceMax.z) ? 1 : 0));
			int num10 = _submeshOffsetX[num7 + 1] + _submeshOffsetY[num8 + 1] + _submeshOffsetZ[num9 + 1];
			array[num10] += 3;
			array3[i] = num10;
			array3[i + 1] = num10;
			array3[i + 2] = num10;
		}
		int[] array4 = new int[27];
		for (int j = 0; j < 27; j++)
		{
			_subMeshTriangles[j] = new int[array[j]];
		}
		for (int k = 0; k < array2.Length; k++)
		{
			int num11 = array3[k];
			_subMeshTriangles[num11][array4[num11]] = array2[k];
			array4[num11]++;
		}
	}

	private static void CalculatePartSizes()
	{
		_scaleMax = Vector3.zero;
		_scaleMin = Vector3.zero;
		_scale = _originalSize;
		for (int i = 0; i < 27; i++)
		{
			if (_subMeshTriangles[i].Length == 0)
			{
				continue;
			}
			Vector3 vector = Vector3.one * float.PositiveInfinity;
			Vector3 vector2 = Vector3.one * float.NegativeInfinity;
			for (int j = 0; j < _subMeshTriangles[i].Length; j++)
			{
				Vector3 vector3 = _modifiedVertices[_subMeshTriangles[i][j]];
				if (vector3.x < vector.x)
				{
					vector.x = vector3.x;
				}
				if (vector3.x > vector2.x)
				{
					vector2.x = vector3.x;
				}
				if (vector3.y < vector.y)
				{
					vector.y = vector3.y;
				}
				if (vector3.y > vector2.y)
				{
					vector2.y = vector3.y;
				}
				if (vector3.z < vector.z)
				{
					vector.z = vector3.z;
				}
				if (vector3.z > vector2.z)
				{
					vector2.z = vector3.z;
				}
			}
			float num = vector2.x - vector.x;
			float num2 = vector2.y - vector.y;
			float num3 = vector2.z - vector.z;
			if (_slices[i].x == 1f && num > _scaleMax.x)
			{
				_scaleMax.x = num;
			}
			if (_slices[i].x == -1f && num > _scaleMin.x)
			{
				_scaleMin.x = num;
			}
			if (_slices[i].y == 1f && num2 > _scaleMax.y)
			{
				_scaleMax.y = num2;
			}
			if (_slices[i].y == -1f && num2 > _scaleMin.y)
			{
				_scaleMin.y = num2;
			}
			if (_slices[i].z == 1f && num3 > _scaleMax.z)
			{
				_scaleMax.z = num3;
			}
			if (_slices[i].z == -1f && num3 > _scaleMin.z)
			{
				_scaleMin.z = num3;
			}
		}
		_scale = _scale - _scaleMax - _scaleMin;
	}

	private static (int[], Vector3[]) TileMesh(int[] triangles, Vector3 slice, bool calculating, int sliceIndex)
	{
		Vector3[] modifiedVertices = _modifiedVertices;
		Vector3 vector = _targetSize - _scaleMin - _scaleMax;
		int3 int5 = new int3(Mathf.Max(1, Mathf.FloorToInt(vector.x / _scale.x)), Mathf.Max(1, Mathf.FloorToInt(vector.y / _scale.y)), Mathf.Max(1, Mathf.FloorToInt(vector.z / _scale.z)));
		if (!_isTiled)
		{
			int5 = new int3(1, 1, 1);
		}
		Vector3 vector2 = new Vector3(_scale.x * (float)int5.x, _scale.y * (float)int5.y, _scale.z * (float)int5.z);
		Vector3 vector3 = -(_scaleMin + vector2 + _scaleMax) + _originalSize;
		vector3.x *= _pivot.x;
		vector3.y *= _pivot.y;
		vector3.z *= _pivot.z;
		vector3 -= _originalCenterPos;
		int3 int6 = int5;
		if (slice.x != 0f)
		{
			int5.x = 1;
		}
		if (slice.y != 0f)
		{
			int5.y = 1;
		}
		if (slice.z != 0f)
		{
			int5.z = 1;
		}
		int num = triangles.Length;
		int num2 = int5.x * int5.y * int5.z;
		if (_meshDataReference.TiledVertices[sliceIndex] == null || _meshDataReference.TiledVertices[sliceIndex].Length != modifiedVertices.Length * num2)
		{
			_meshDataReference.TiledVertices[sliceIndex] = new Vector3[modifiedVertices.Length * num2];
		}
		if (_meshDataReference.TiledTriangles[sliceIndex] == null || _meshDataReference.TiledTriangles[sliceIndex].Length != num * num2)
		{
			_meshDataReference.TiledTriangles[sliceIndex] = new int[num * num2];
		}
		int num3 = 0;
		int num4 = 0;
		Vector3 vector4 = new Vector3(vector.x / vector2.x, vector.y / vector2.y, vector.z / vector2.z);
		Vector3 one = Vector3.one;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < num2; i++)
		{
			int num5 = i / (int5.x * int5.y);
			int num6 = (i - num5 * int5.x * int5.y) / int5.x;
			int num7 = (i - num5 * int5.x * int5.y) % int5.x;
			for (int j = 0; j < num; j++)
			{
				_meshDataReference.TiledTriangles[sliceIndex][num3] = triangles[j] + num4;
				num3++;
			}
			int num8 = num7;
			int num9 = num6;
			int num10 = num5;
			if (slice.x == 1f)
			{
				num8 = int6.x - 1;
			}
			else if (slice.x == -1f)
			{
				num8 = 0;
			}
			if (slice.y == 1f)
			{
				num9 = int6.y - 1;
			}
			else if (slice.y == -1f)
			{
				num9 = 0;
			}
			if (slice.z == 1f)
			{
				num10 = int6.z - 1;
			}
			else if (slice.z == -1f)
			{
				num10 = 0;
			}
			int num11 = (num2 - i - 1) / (int5.x * int5.y);
			zero.x = (float)num11 * _tileOffsetZ.x;
			zero.y = (float)num11 * _tileOffsetZ.y;
			zero.z = (float)num11 * _tileOffsetZ.z;
			for (int k = 0; k < modifiedVertices.Length; k++)
			{
				_meshDataReference.TiledVertices[sliceIndex][num4].x = modifiedVertices[k].x + (float)num8 * _scale.x + zero.x;
				_meshDataReference.TiledVertices[sliceIndex][num4].y = modifiedVertices[k].y + (float)num9 * _scale.y + zero.y;
				_meshDataReference.TiledVertices[sliceIndex][num4].z = modifiedVertices[k].z + (float)num10 * _scale.z + zero.z;
				Vector3 vector5 = one;
				if (_tileStretch || !_isTiled)
				{
					vector5 = vector4;
					float num12 = _tileStretchOffsetMax.x - (_modelMaximum.x - modifiedVertices[k].x) + _scaleMax.x - _originalCenterPos.x;
					float num13 = _tileStretchOffsetMin.x + (modifiedVertices[k].x - _modelMinimum.x) - _scaleMin.x - _originalCenterPos.x;
					float num14 = _tileStretchOffsetMax.y - (_modelMaximum.y - modifiedVertices[k].y) + _scaleMax.y - _originalCenterPos.y;
					float num15 = _tileStretchOffsetMin.y + (modifiedVertices[k].y - _modelMinimum.y) - _scaleMin.y - _originalCenterPos.y;
					float num16 = _tileStretchOffsetMax.z - (_modelMaximum.z - modifiedVertices[k].z) + _scaleMax.z - _originalCenterPos.z;
					float num17 = _tileStretchOffsetMin.z + (modifiedVertices[k].z - _modelMinimum.z) - _scaleMin.z - _originalCenterPos.z;
					float x = ((slice.x == 0f) ? (_meshDataReference.TiledVertices[sliceIndex][num4].x * vector5.x) : ((slice.x == 1f) ? num12 : num13));
					float x2 = ((slice.x == 0f) ? vector5.x : 0f);
					float y = ((slice.y == 0f) ? (_meshDataReference.TiledVertices[sliceIndex][num4].y * vector5.y) : ((slice.y == 1f) ? num14 : num15));
					float y2 = ((slice.y == 0f) ? vector5.y : 0f);
					float z = ((slice.z == 0f) ? (_meshDataReference.TiledVertices[sliceIndex][num4].z * vector5.z) : ((slice.z == 1f) ? num16 : num17));
					float z2 = ((slice.z == 0f) ? vector5.z : 0f);
					_meshDataReference.TiledVertices[sliceIndex][num4].x = x;
					vector5.x = x2;
					_meshDataReference.TiledVertices[sliceIndex][num4].y = y;
					vector5.y = y2;
					_meshDataReference.TiledVertices[sliceIndex][num4].z = z;
					vector5.z = z2;
				}
				_meshDataReference.TiledVertices[sliceIndex][num4].x += vector3.x * vector5.x;
				_meshDataReference.TiledVertices[sliceIndex][num4].y += vector3.y * vector5.y;
				_meshDataReference.TiledVertices[sliceIndex][num4].z += vector3.z * vector5.z;
				if (!calculating)
				{
					_meshDataReference.TiledVertices[sliceIndex][num4].x -= (_tileStretchOffsetMax.x + _scaleMax.x) * _pivot.x + (_tileStretchOffsetMin.x - _scaleMin.x) * (1f - _pivot.x);
					_meshDataReference.TiledVertices[sliceIndex][num4].y -= (_tileStretchOffsetMax.y + _scaleMax.y) * _pivot.y + (_tileStretchOffsetMin.y - _scaleMin.y) * (1f - _pivot.y);
					_meshDataReference.TiledVertices[sliceIndex][num4].z -= (_tileStretchOffsetMax.z + _scaleMax.z) * _pivot.z + (_tileStretchOffsetMin.z - _scaleMin.z) * (1f - _pivot.z);
				}
				num4++;
			}
		}
		return (_meshDataReference.TiledTriangles[sliceIndex], _meshDataReference.TiledVertices[sliceIndex]);
	}
}
