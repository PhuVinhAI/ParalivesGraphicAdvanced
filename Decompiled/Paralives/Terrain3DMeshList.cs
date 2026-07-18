using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Terrain3DMeshList
{
	public struct StartEndIndex
	{
		public int AllMatrixStartIndex;

		public int AllMatrixEndIndex;

		public int2 Position;
	}

	public Mesh Mesh;

	public Terrain3DMeshVisualRenderDistance RenderDistance;

	public List<Matrix4x4[]> RenderingTransforms = new List<Matrix4x4[]>();

	public MaterialPropertyBlock MaterialPropertyBlock = new MaterialPropertyBlock();

	public int RenderingTransformsArrayCount;

	public StartEndIndex[] DistanceOcclusionPositions;

	public int NextDistanceOcclusionPositionIndex;

	public List<Matrix4x4> AllMatrix = new List<Matrix4x4>();

	public Matrix4x4[] AllMatrixArray;
}
