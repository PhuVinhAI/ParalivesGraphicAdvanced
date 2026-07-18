using UnityEngine;

public class ThreadLoadMeshFile
{
	public string FilePath;

	public Vector3[] Vertices;

	public int[] Triangles;

	public Vector3[] Normals;

	public Vector2[] UV;

	public Vector2[] UV2;

	public BoneWeight[] BoneWeights;

	public string[] BoneNames;

	public Color[] Colors;

	public bool IsComplete { get; private set; }

	public void Start()
	{
		(Vector3[] vertices, int[] triangles, Vector3[] normals, Vector2[] uv, Vector2[] uv2, BoneWeight[] boneWeights, string[] boneNames, Color[] vertexColors) meshFieldsFromFile = CustomMeshFileUtils.GetMeshFieldsFromFile(FilePath);
		Vector3[] item = meshFieldsFromFile.vertices;
		int[] item2 = meshFieldsFromFile.triangles;
		Vector3[] item3 = meshFieldsFromFile.normals;
		Vector2[] item4 = meshFieldsFromFile.uv;
		Vector2[] item5 = meshFieldsFromFile.uv2;
		BoneWeight[] item6 = meshFieldsFromFile.boneWeights;
		string[] item7 = meshFieldsFromFile.boneNames;
		Color[] item8 = meshFieldsFromFile.Rest.Item1;
		Vertices = item;
		Triangles = item2;
		Normals = item3;
		UV = item4;
		UV2 = item5;
		BoneWeights = item6;
		BoneNames = item7;
		Colors = item8;
		IsComplete = true;
	}
}
