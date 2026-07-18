using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[ExecuteInEditMode]
public class TerrainShaderGym : MonoBehaviour
{
	public MeshRenderer TerrainFootprintRenderer;

	public MeshFilter MeshFilter;

	public Material FloorMat;

	public MeshRenderer MergerQuad;

	private RenderTexture TerrainRenderTexture;

	private RenderTexture FloorTopRenderTexture;

	private RenderTexture FloorBottomRenderTexture;

	private RenderTexture MergeRenderTexture;

	public Camera TerrainCam;

	public Camera FloorCam;

	public Camera MergeCam;

	public MeshRenderer Texture1;

	public MeshRenderer Texture2;

	public MeshRenderer Texture3;

	public MeshRenderer PrecisionTest;

	public MeshRenderer PrecisionTest2;

	public MeshRenderer PrecisionTestRender;

	public MeshRenderer PrecisionTest2Render;

	public Camera PrecisionTestCam;

	private IEnumerator _chunkUpdateEnumerable;

	public List<MeshRenderer> FloorsRenderers;

	[Header("Actions")]
	public bool RegenerateTerrain;

	public bool RegenMerge;

	public bool DoPrecisionTests;

	[Header("RegenMerge")]
	public bool GenerateAboveFloorTexture;

	public bool GenerateBelowFloorTexture;

	public bool ClearMaterialAfter;

	private void OnEnable()
	{
		TerrainRenderTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.RFloat)
		{
			anisoLevel = 0,
			filterMode = FilterMode.Bilinear,
			wrapMode = TextureWrapMode.Clamp
		};
		TerrainCam.targetTexture = TerrainRenderTexture;
		FloorTopRenderTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.RFloat);
		FloorBottomRenderTexture = new RenderTexture(256, 256, 0, RenderTextureFormat.RFloat);
		Texture1.sharedMaterial = new Material(Texture1.sharedMaterial);
		Texture2.sharedMaterial = new Material(Texture2.sharedMaterial);
		Texture3.sharedMaterial = new Material(Texture3.sharedMaterial);
	}

	private void Update()
	{
		if (RegenerateTerrain)
		{
			GenerateRandomTerrain(40);
		}
		if (DoPrecisionTests)
		{
			DoPrecisionTests = false;
			DoPrecisionTest(16, 1, TextureFormat.RHalf, 0.0001f, PrecisionTest, RenderTextureFormat.RHalf, PrecisionTestRender);
			DoPrecisionTest(16, 1, TextureFormat.RGBAFloat, 0.0001f, PrecisionTest2, RenderTextureFormat.ARGBFloat, PrecisionTest2Render);
		}
		if (_chunkUpdateEnumerable == null && RegenMerge)
		{
			_chunkUpdateEnumerable = UpdateRenderTexture();
		}
		if (_chunkUpdateEnumerable != null && !_chunkUpdateEnumerable.MoveNext())
		{
			_chunkUpdateEnumerable = null;
		}
	}

	private void DoPrecisionTest(int w, int h, TextureFormat textureFormat, float step, MeshRenderer targetMeshRenderer, RenderTextureFormat renderTextureFormat, MeshRenderer targetRenderMeshRenderer)
	{
		Texture2D texture2D = new Texture2D(w, h, textureFormat, mipChain: false);
		Color[] array = new Color[w * h];
		for (int i = 0; i < w; i++)
		{
			for (int j = 0; j < h; j++)
			{
				array[i + j * w] = new Color(step * (float)i, 0f, 0f, 1f);
			}
		}
		targetMeshRenderer.sharedMaterial = new Material(targetMeshRenderer.sharedMaterial);
		texture2D.SetPixels(array);
		texture2D.filterMode = FilterMode.Point;
		texture2D.Apply();
		targetMeshRenderer.sharedMaterial.SetTexture("_MainTex", texture2D);
		Color[] pixels = texture2D.GetPixels();
		Debug.Log($"{textureFormat} Texture : " + string.Join(", ", pixels.Select((Color x) => x.r.ToString("0.000000")).ToArray()));
		RenderTexture renderTexture = new RenderTexture(w, w, 0, renderTextureFormat)
		{
			filterMode = FilterMode.Point
		};
		Vector3 position = targetMeshRenderer.transform.position;
		PrecisionTestCam.targetTexture = renderTexture;
		PrecisionTestCam.transform.position = new Vector3(position.x, 10f, position.z);
		PrecisionTestCam.Render();
		PrecisionTestCam.targetTexture = null;
		Color[] array2 = new Color[w * w];
		RenderTexture.active = renderTexture;
		Rect source = new Rect(0f, 0f, w, w);
		Texture2D texture2D2 = new Texture2D(w, w, textureFormat, mipChain: false, linear: true);
		texture2D2.filterMode = FilterMode.Point;
		texture2D2.ReadPixels(source, 0, 0);
		texture2D2.Apply();
		array2 = texture2D2.GetPixels();
		targetRenderMeshRenderer.sharedMaterial = new Material(targetRenderMeshRenderer.sharedMaterial);
		targetRenderMeshRenderer.sharedMaterial.SetTexture("_MainTex", renderTexture);
		Debug.Log($"{renderTextureFormat} RenderTexture : " + string.Join(", ", (from x in array2.Take(w)
			select x.r.ToString("0.000000")).ToArray()));
		renderTexture.DiscardContents();
	}

	public IEnumerator UpdateRenderTexture()
	{
		RegenMerge = false;
		Debug.Log("Clearing RenderTextures");
		FloorTopRenderTexture.DiscardContents();
		FloorBottomRenderTexture.DiscardContents();
		Texture1.sharedMaterial.SetTexture("_MainTex", null);
		Texture2.sharedMaterial.SetTexture("_MainTex", null);
		Texture3.sharedMaterial.SetTexture("_MainTex", null);
		MergerQuad.sharedMaterial.SetTexture("_terrainHeightMapAndTallGrassGroupMaskTexture", null);
		MergerQuad.sharedMaterial.SetTexture("_buildingHeightMapFromBottomTexture", null);
		MergerQuad.sharedMaterial.SetTexture("_buildingHeightMapFromTopTexture", null);
		Debug.Log("Terain");
		TerrainCam.Render();
		Texture1.sharedMaterial.SetTexture("_MainTex", TerrainRenderTexture);
		FloorMat.SetTexture("_HeightMapTex", TerrainRenderTexture);
		FloorMat.SetVector("_TerrainHoleMaskRemap", new Vector4(0f, 1f, 0f, 1f));
		PrintFirstLine(TerrainRenderTexture, TextureFormat.RFloat, "Terrain");
		List<(MeshRenderer, Material[])> list = new List<(MeshRenderer, Material[])>();
		foreach (MeshRenderer floorsRenderer in FloorsRenderers)
		{
			list.Add((floorsRenderer, floorsRenderer.sharedMaterials));
			floorsRenderer.sharedMaterials = new Material[1] { FloorMat };
		}
		if (GenerateAboveFloorTexture)
		{
			FloorCam.transform.localPosition = new Vector3(0f, 16f, 0f);
			FloorCam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
			FloorCam.targetTexture = FloorTopRenderTexture;
			FloorMat.SetInt("_AboveGround", 1);
			FloorCam.Render();
			Texture2.sharedMaterial.SetTexture("_MainTex", FloorTopRenderTexture);
			PrintFirstLine(FloorTopRenderTexture, TextureFormat.RFloat, "Floors top");
		}
		if (GenerateBelowFloorTexture)
		{
			FloorCam.transform.localPosition = new Vector3(0f, 0f, 0f);
			FloorCam.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
			Matrix4x4 projectionMatrix = FloorCam.projectionMatrix;
			Matrix4x4 projectionMatrix2 = projectionMatrix * Matrix4x4.Scale(new Vector3(1f, -1f, 1f));
			FloorCam.projectionMatrix = projectionMatrix2;
			FloorCam.targetTexture = FloorBottomRenderTexture;
			FloorMat.SetInt("_AboveGround", 0);
			FloorCam.Render();
			FloorCam.projectionMatrix = projectionMatrix;
			Texture3.sharedMaterial.SetTexture("_MainTex", FloorBottomRenderTexture);
			PrintFirstLine(FloorBottomRenderTexture, TextureFormat.RFloat, "Floors bottom");
		}
		if (ClearMaterialAfter)
		{
			foreach (var item3 in list)
			{
				MeshRenderer item = item3.Item1;
				Material[] item2 = item3.Item2;
				item.sharedMaterials = item2;
			}
		}
		yield return null;
	}

	private void PrintFirstLine(RenderTexture renderTexture, TextureFormat textureFormat, string name)
	{
		Texture2D texture2D = new Texture2D(renderTexture.width, renderTexture.height, textureFormat, mipChain: false, linear: true);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, renderTexture.width, renderTexture.height), 0, 0);
		RenderTexture.active = active;
		texture2D.Apply();
		Color[] pixels = texture2D.GetPixels();
		Debug.Log(name + " : " + string.Join(", ", (from x in pixels.Take(renderTexture.width)
			select x.r.ToString("0.000000")).ToArray()));
	}

	private static void PrintToDisk(Texture2D texture)
	{
		byte[] bytes = texture.EncodeToPNG();
		File.WriteAllBytes(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/TerrainFootprintTexture" + texture.name + ".png", bytes);
	}

	private void GenerateRandomTerrain(int size)
	{
		RegenerateTerrain = false;
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				list.Add(new Vector3(i, 0.0001f * (float)i, j));
				list2.Add(new Vector2(i / size, j / size));
			}
		}
		for (int k = 0; k < size - 1; k++)
		{
			for (int l = 0; l < size - 1; l++)
			{
				list3.Add(k + 1 + l * size);
				list3.Add(k + (l + 1) * size);
				list3.Add(k + l * size);
				list3.Add(k + 1 + (l + 1) * size);
				list3.Add(k + (l + 1) * size);
				list3.Add(k + 1 + l * size);
			}
		}
		Mesh mesh = new Mesh
		{
			name = "TerrainChunk",
			vertices = list.ToArray(),
			uv = list2.ToArray(),
			triangles = list3.ToArray()
		};
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		MeshFilter.mesh = mesh;
	}
}
