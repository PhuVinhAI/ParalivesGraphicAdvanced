using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

public static class CustomMeshFileUtils
{
	public static void WriteCustomMeshFile(string filePath, Mesh mesh, string[] boneNames = null)
	{
		using BinaryWriter binaryWriter = new BinaryWriter(File.Open(filePath, FileMode.Create));
		binaryWriter.Write(mesh.vertices.Length);
		Vector3[] vertices = mesh.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 vector = vertices[i];
			binaryWriter.Write(vector.x);
			binaryWriter.Write(vector.y);
			binaryWriter.Write(vector.z);
		}
		binaryWriter.Write(mesh.triangles.Length);
		int[] triangles = mesh.triangles;
		foreach (int value in triangles)
		{
			binaryWriter.Write(value);
		}
		binaryWriter.Write(mesh.normals.Length);
		vertices = mesh.normals;
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector3 vector2 = vertices[i];
			binaryWriter.Write(vector2.x);
			binaryWriter.Write(vector2.y);
			binaryWriter.Write(vector2.z);
		}
		binaryWriter.Write(mesh.uv.Length);
		Vector2[] uv = mesh.uv;
		for (int i = 0; i < uv.Length; i++)
		{
			Vector2 vector3 = uv[i];
			binaryWriter.Write(vector3.x);
			binaryWriter.Write(vector3.y);
		}
		binaryWriter.Write(mesh.uv2.Length);
		uv = mesh.uv2;
		for (int i = 0; i < uv.Length; i++)
		{
			Vector2 vector4 = uv[i];
			binaryWriter.Write(vector4.x);
			binaryWriter.Write(vector4.y);
		}
		binaryWriter.Write(mesh.colors.Length);
		Color[] colors = mesh.colors;
		for (int i = 0; i < colors.Length; i++)
		{
			Color color = colors[i];
			binaryWriter.Write(color.r);
			binaryWriter.Write(color.g);
			binaryWriter.Write(color.b);
		}
		binaryWriter.Write(mesh.boneWeights.Length);
		BoneWeight[] boneWeights = mesh.boneWeights;
		for (int i = 0; i < boneWeights.Length; i++)
		{
			BoneWeight boneWeight = boneWeights[i];
			binaryWriter.Write(boneWeight.boneIndex0);
			binaryWriter.Write(boneWeight.boneIndex1);
			binaryWriter.Write(boneWeight.boneIndex2);
			binaryWriter.Write(boneWeight.boneIndex3);
			binaryWriter.Write(boneWeight.weight0);
			binaryWriter.Write(boneWeight.weight1);
			binaryWriter.Write(boneWeight.weight2);
			binaryWriter.Write(boneWeight.weight3);
		}
		if (boneNames != null)
		{
			binaryWriter.Write(boneNames.Length);
			binaryWriter.Write(Encoding.UTF8.GetBytes(string.Join("\n", boneNames)));
		}
		else
		{
			binaryWriter.Write(0);
		}
	}

	public static (Vector3[] vertices, int[] triangles, Vector3[] normals, Vector2[] uv, Vector2[] uv2, BoneWeight[] boneWeights, string[] boneNames, Color[] vertexColors) GetMeshFieldsFromFile(string filePath)
	{
		byte[] array = File.ReadAllBytes(filePath);
		int num = 0;
		int num2 = BitConverter.ToInt32(array, num);
		num += 4;
		Vector3[] array2 = new Vector3[num2];
		for (int i = 0; i < num2; i++)
		{
			array2[i] = new Vector3(BitConverter.ToSingle(array, num + i * 12), BitConverter.ToSingle(array, num + i * 12 + 4), BitConverter.ToSingle(array, num + i * 12 + 8));
		}
		num += num2 * 12;
		int num3 = BitConverter.ToInt32(array, num);
		num += 4;
		int[] array3 = new int[num3];
		for (int j = 0; j < num3; j++)
		{
			array3[j] = BitConverter.ToInt32(array, num + j * 4);
		}
		num += num3 * 4;
		int num4 = BitConverter.ToInt32(array, num);
		num += 4;
		Vector3[] array4 = new Vector3[num4];
		for (int k = 0; k < num4; k++)
		{
			array4[k] = new Vector3(BitConverter.ToSingle(array, num + k * 12), BitConverter.ToSingle(array, num + k * 12 + 4), BitConverter.ToSingle(array, num + k * 12 + 8));
		}
		num += num4 * 12;
		int num5 = BitConverter.ToInt32(array, num);
		num += 4;
		Vector2[] array5 = new Vector2[num5];
		for (int l = 0; l < num5; l++)
		{
			array5[l] = new Vector2(BitConverter.ToSingle(array, num + l * 8), BitConverter.ToSingle(array, num + l * 8 + 4));
		}
		num += num5 * 8;
		int num6 = BitConverter.ToInt32(array, num);
		num += 4;
		Vector2[] array6 = new Vector2[num6];
		for (int m = 0; m < num6; m++)
		{
			array6[m] = new Vector2(BitConverter.ToSingle(array, num + m * 8), BitConverter.ToSingle(array, num + m * 8 + 4));
		}
		num += num6 * 8;
		int num7 = BitConverter.ToInt32(array, num);
		num += 4;
		Color[] array7 = new Color[num7];
		for (int n = 0; n < num7; n++)
		{
			array7[n] = new Color(BitConverter.ToSingle(array, num + n * 12), BitConverter.ToSingle(array, num + n * 12 + 4), BitConverter.ToSingle(array, num + n * 12 + 8));
		}
		num += num7 * 12;
		int num8 = BitConverter.ToInt32(array, num);
		num += 4;
		BoneWeight[] array8 = new BoneWeight[num8];
		for (int num9 = 0; num9 < num8; num9++)
		{
			array8[num9] = new BoneWeight
			{
				boneIndex0 = BitConverter.ToInt32(array, num + num9 * 32),
				boneIndex1 = BitConverter.ToInt32(array, num + num9 * 32 + 4),
				boneIndex2 = BitConverter.ToInt32(array, num + num9 * 32 + 8),
				boneIndex3 = BitConverter.ToInt32(array, num + num9 * 32 + 12),
				weight0 = BitConverter.ToSingle(array, num + num9 * 32 + 16),
				weight1 = BitConverter.ToSingle(array, num + num9 * 32 + 20),
				weight2 = BitConverter.ToSingle(array, num + num9 * 32 + 24),
				weight3 = BitConverter.ToSingle(array, num + num9 * 32 + 28)
			};
		}
		num += num8 * 32;
		int num10 = BitConverter.ToInt32(array, num);
		num += 4;
		string[] item = new string[num10];
		if (num10 > 0)
		{
			item = Encoding.UTF8.GetString(array, num, array.Length - num).Split('\n');
		}
		return (vertices: array2, triangles: array3, normals: array4, uv: array5, uv2: array6, boneWeights: array8, boneNames: item, vertexColors: array7);
	}

	public static (Mesh mesh, string[] bones) GetMeshFromFile(string filePath)
	{
		Mesh obj = new Mesh
		{
			indexFormat = IndexFormat.UInt32
		};
		(Vector3[], int[], Vector3[], Vector2[], Vector2[], BoneWeight[], string[], Color[]) meshFieldsFromFile = GetMeshFieldsFromFile(filePath);
		obj.vertices = meshFieldsFromFile.Item1;
		obj.triangles = meshFieldsFromFile.Item2;
		obj.normals = meshFieldsFromFile.Item3;
		obj.uv = meshFieldsFromFile.Item4;
		obj.uv2 = meshFieldsFromFile.Item5;
		obj.boneWeights = meshFieldsFromFile.Item6;
		obj.colors = meshFieldsFromFile.Rest.Item1;
		obj.RecalculateTangents();
		string[] item = meshFieldsFromFile.Item7;
		return (mesh: obj, bones: item);
	}

	public static string ExportAllWallsMeshesToOBJ(Mesh mesh)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		Quaternion identity = Quaternion.identity;
		int num = 0;
		if (!mesh)
		{
			return "####Error####";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("#Mesh\n#-------\n");
		Vector3[] vertices = mesh.vertices;
		foreach (Vector3 position in vertices)
		{
			Vector3 vector = gameObject.transform.TransformPoint(position);
			num++;
			stringBuilder.Append($"v {vector.x} {vector.y} {0f - vector.z}\n");
		}
		stringBuilder.Append("\n");
		vertices = mesh.normals;
		foreach (Vector3 vector2 in vertices)
		{
			Vector3 vector3 = identity * vector2;
			stringBuilder.Append($"vn {0f - vector3.x} {0f - vector3.y} {vector3.z}\n");
		}
		stringBuilder.Append("\n");
		Vector2[] uv = mesh.uv;
		for (int i = 0; i < uv.Length; i++)
		{
			Vector2 vector4 = uv[i];
			stringBuilder.Append($"vt {vector4.x} {vector4.y}\n");
		}
		stringBuilder.Append("\n");
		int[] triangles = mesh.GetTriangles(0);
		for (int j = 0; j < triangles.Length; j += 3)
		{
			stringBuilder.Append(string.Format("f {0}/{0}/{0} {1}/{1}/{1} {2}/{2}/{2}\n", triangles[j] + 1, triangles[j + 1] + 1, triangles[j + 2] + 1));
		}
		string text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "/AllWallsMesh.obj";
		using (StreamWriter streamWriter = new StreamWriter(text))
		{
			streamWriter.Write(stringBuilder.ToString());
		}
		UnityEngine.Object.Destroy(gameObject);
		return "Success! Wrote mesh at " + text;
	}
}
