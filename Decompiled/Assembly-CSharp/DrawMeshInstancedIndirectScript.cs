using System;
using System.Diagnostics;
using UnityEngine;

public class DrawMeshInstancedIndirectScript : MonoBehaviour
{
	public int instanceCount = 100000;

	public int groups = 100;

	public Mesh instanceMesh;

	public Material instanceMaterial;

	public Material directMaterial;

	public int subMeshIndex;

	private int cachedInstanceCount = -1;

	private int cachedSubMeshIndex = -1;

	private ComputeBuffer positionBuffer;

	private ComputeBuffer argsBuffer;

	private uint[] args = new uint[5];

	private void Start()
	{
		argsBuffer = new ComputeBuffer(1, args.Length * 4, ComputeBufferType.DrawIndirect);
		UpdateBuffers();
	}

	private void Update()
	{
		if (cachedInstanceCount != instanceCount || cachedSubMeshIndex != subMeshIndex)
		{
			UpdateBuffers();
		}
		if (Input.GetAxisRaw("Horizontal") != 0f)
		{
			instanceCount = (int)Mathf.Clamp((float)instanceCount + Input.GetAxis("Horizontal") * 40000f, 1f, 5000000f);
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		for (int i = 0; i < groups; i++)
		{
			Graphics.DrawMeshInstancedIndirect(instanceMesh, subMeshIndex, instanceMaterial, new Bounds(Vector3.zero, new Vector3(100f, 100f, 100f)), argsBuffer);
		}
		stopwatch.Stop();
		UnityEngine.Debug.Log("DrawMeshInstancedIndirect: " + stopwatch.ElapsedTicks + "ticks");
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(265f, 25f, 200f, 30f), "Instance Count: " + instanceCount);
		instanceCount = (int)GUI.HorizontalSlider(new Rect(25f, 20f, 200f, 30f), instanceCount, 1f, 5000000f);
	}

	private void UpdateBuffers()
	{
		if (instanceMesh != null)
		{
			subMeshIndex = Mathf.Clamp(subMeshIndex, 0, instanceMesh.subMeshCount - 1);
		}
		if (positionBuffer != null)
		{
			positionBuffer.Release();
		}
		positionBuffer = new ComputeBuffer(instanceCount, 16);
		Vector4[] array = new Vector4[instanceCount];
		for (int i = 0; i < instanceCount; i++)
		{
			float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
			float num = UnityEngine.Random.Range(20f, 100f);
			float y = UnityEngine.Random.Range(-2f, 2f);
			float w = UnityEngine.Random.Range(0.05f, 0.25f);
			array[i] = new Vector4(Mathf.Sin(f) * num, y, Mathf.Cos(f) * num, w);
		}
		positionBuffer.SetData(array);
		instanceMaterial.SetBuffer("positionBuffer", positionBuffer);
		if (instanceMesh != null)
		{
			args[0] = instanceMesh.GetIndexCount(subMeshIndex);
			args[1] = (uint)instanceCount;
			args[2] = instanceMesh.GetIndexStart(subMeshIndex);
			args[3] = instanceMesh.GetBaseVertex(subMeshIndex);
		}
		else
		{
			args[0] = (args[1] = (args[2] = (args[3] = 0u)));
		}
		argsBuffer.SetData(args);
		cachedInstanceCount = instanceCount;
		cachedSubMeshIndex = subMeshIndex;
	}

	private void OnDisable()
	{
		if (positionBuffer != null)
		{
			positionBuffer.Release();
		}
		positionBuffer = null;
		if (argsBuffer != null)
		{
			argsBuffer.Release();
		}
		argsBuffer = null;
	}
}
