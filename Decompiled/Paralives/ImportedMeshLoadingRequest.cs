using System.Threading;
using UnityEngine;

public class ImportedMeshLoadingRequest : RequestBase
{
	public AssetMesh AssetMesh;

	public bool Async;

	public bool IsSynchronousDone { get; private set; }

	public bool IsAsynchronousStarted { get; private set; }

	public Thread Thread { get; private set; }

	public ThreadLoadMeshFile ThreadLoadMeshFile { get; private set; }

	public void StartLoading()
	{
		if (Async)
		{
			IsAsynchronousStarted = true;
			ThreadLoadMeshFile = new ThreadLoadMeshFile
			{
				FilePath = AssetMesh.ImportFilePath
			};
			Thread = new Thread(ThreadLoadMeshFile.Start);
			Thread.Start();
		}
		else
		{
			(Mesh mesh, string[] bones) meshFromFile = CustomMeshFileUtils.GetMeshFromFile(AssetManager.Instance.GetAsset(AssetMesh.GUID).ImportFilePath);
			Mesh item = meshFromFile.mesh;
			string[] item2 = meshFromFile.bones;
			item.name = AssetMesh.FileNameNoExtension;
			AssetMesh.SetMesh(item);
			AssetMesh.BoneNames = item2;
			IsSynchronousDone = true;
		}
	}

	public override void Complete()
	{
		base.Complete();
		if (IsAsynchronousStarted)
		{
			Mesh mesh = new Mesh();
			mesh.name = AssetMesh.FileNameNoExtension;
			mesh.vertices = ThreadLoadMeshFile.Vertices;
			mesh.triangles = ThreadLoadMeshFile.Triangles;
			mesh.normals = ThreadLoadMeshFile.Normals;
			mesh.uv = ThreadLoadMeshFile.UV;
			mesh.uv2 = ThreadLoadMeshFile.UV2;
			mesh.boneWeights = ThreadLoadMeshFile.BoneWeights;
			mesh.colors = ThreadLoadMeshFile.Colors;
			mesh.RecalculateTangents();
			AssetMesh.SetMesh(mesh);
			AssetMesh.BoneNames = ThreadLoadMeshFile.BoneNames;
		}
	}
}
