using System;
using System.Globalization;
using System.IO;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public class AssetMeshDeformationTarget : AssetData
{
	[VisibleInInspector]
	[AssetInspector(AssetType.Mesh)]
	public ulong BaseMesh = 6594262446316657383uL;

	[VisibleInInspector]
	[SettingItemReference(typeof(CharacterModels), "Models", true)]
	public ulong CharacterModelGUID = 3806612110279834793uL;

	[VisibleInInspector]
	public int DeformationMapDimensionX = 128;

	[VisibleInInspector]
	public int DeformationMapDimensionY = 256;

	[VisibleInInspector]
	public bool AutoCrop = true;

	private Mesh _mesh;

	private int _currentReimportRequestID = -1;

	public override AssetType AssetType => AssetType.MeshDeformationTarget;

	public override AssetType[] CanConvertToAssetTypes => new AssetType[1] { AssetType.Mesh };

	public override bool IsReimportable => true;

	public override bool IsReimporting => _currentReimportRequestID > -1;

	public float DeformationMapMagnitude { get; set; }

	public int DeformationMapMinX { get; set; }

	public int DeformationMapMinY { get; set; }

	public int DeformationMapMaxX { get; set; }

	public int DeformationMapMaxY { get; set; }

	public Mesh Mesh
	{
		get
		{
			if (_mesh == null)
			{
				FBXOBJLoadingManagerBase<SourceMeshLoadingManager>.Instance.CreateRequest(this, async: false);
			}
			return _mesh;
		}
	}

	public override void Reimport()
	{
		Mesh mesh = AssetManager.Instance.GetMesh(BaseMesh);
		if (mesh == null)
		{
			Debug.LogError("Could not import asset. BaseMesh with GUID " + BaseMesh + " does not exist.");
			base.IsImportDirty = false;
		}
		else if (Mesh == null)
		{
			Debug.LogError("Could not generate deformation map for " + base.FileName + ". Deformed mesh is null.");
			base.IsImportDirty = false;
		}
		else if (mesh.vertices.Length != Mesh.vertices.Length)
		{
			Debug.LogError("Could not generate deformation map for " + base.FileName + ". Meshes need to have the same vertice count. BaseMesh: " + mesh.vertices.Length + " DeformationMesh: " + Mesh.vertices.Length);
			base.IsImportDirty = false;
		}
		else if (CheckForUVMismatch(mesh))
		{
			base.IsImportDirty = false;
		}
		else
		{
			_currentReimportRequestID = DeformationMapCreationManager.Instance.CreateRequest(mesh, Mesh, new int2(DeformationMapDimensionX, DeformationMapDimensionY), AutoCrop, CharacterModelGUID);
			DeformationMapCreationManager.Instance.SetOnCompleteCallback(_currentReimportRequestID, OnDeformationMapCreationComplete);
		}
	}

	private bool CheckForUVMismatch(Mesh baseMesh)
	{
		float maxImportUVDifferenceMagnitude = Settings.Get<DeformationSliders>().MaxImportUVDifferenceMagnitude;
		Vector2[] uv = baseMesh.uv;
		Vector2[] uv2 = Mesh.uv;
		if (uv.Length != uv2.Length)
		{
			Debug.LogError("Could not generate deformation map for " + base.FileName + ". Meshes need to have the same UV count. BaseMesh: " + baseMesh.uv.Length + " DeformationMesh: " + Mesh.uv.Length);
			return true;
		}
		for (int i = 0; i < uv.Length; i++)
		{
			if ((uv[i] - uv2[i]).magnitude > maxImportUVDifferenceMagnitude)
			{
				Debug.LogError("Could not generate deformation map for " + base.FileName + ". UV at index " + i + " does not match. BaseMesh: " + uv[i].x + " " + uv[i].y + " DeformationMesh: " + uv2[i].x + " " + uv2[i].y);
				return true;
			}
		}
		return false;
	}

	private void OnDeformationMapCreationComplete(RequestBase completedRequest)
	{
		DeformationMapCreationRequest deformationMapCreationRequest = (DeformationMapCreationRequest)completedRequest;
		Vector3[] resultingCroppedDeformationMap = deformationMapCreationRequest.ResultingCroppedDeformationMap;
		Rect deformationBounds = deformationMapCreationRequest.DeformationBounds;
		_currentReimportRequestID = -1;
		if (deformationBounds.width <= 0f || deformationBounds.height <= 0f)
		{
			Debug.LogError("Could not generate deformation map " + base.FileName + ". It might be because there is no difference between the base mesh and the deformation target.");
		}
		else
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(File.Open(base.ImportFilePath, FileMode.Create)))
			{
				Vector3[] array = resultingCroppedDeformationMap;
				for (int i = 0; i < array.Length; i++)
				{
					Vector3 vector = array[i];
					binaryWriter.Write(vector.x);
					binaryWriter.Write(vector.y);
					binaryWriter.Write(vector.z);
				}
			}
			Texture2D texture2D = new Texture2D((int)deformationBounds.width, (int)deformationBounds.height, TextureFormat.ARGB32, mipChain: false);
			float maxDeformationMagnitude = deformationMapCreationRequest.MaxDeformationMagnitude;
			for (int j = 0; (float)j < deformationBounds.height; j++)
			{
				for (int k = 0; (float)k < deformationBounds.width; k++)
				{
					Vector3 deformationDelta = resultingCroppedDeformationMap[j * (int)deformationBounds.width + k];
					Color colorFromDeformationDelta = GetColorFromDeformationDelta(deformationDelta, maxDeformationMagnitude);
					texture2D.SetPixel(k, j, colorFromDeformationDelta);
				}
			}
			texture2D.Apply();
			File.WriteAllBytes(base.ThumbnailFilePath, texture2D.EncodeToPNG());
			DeformationMapDimensionX = deformationMapCreationRequest.TextureDimensions.x;
			DeformationMapDimensionY = deformationMapCreationRequest.TextureDimensions.y;
			DeformationMapMagnitude = maxDeformationMagnitude;
			DeformationMapMinX = (int)deformationBounds.xMin;
			DeformationMapMinY = (int)deformationBounds.yMin;
			DeformationMapMaxX = (int)deformationBounds.xMax;
			DeformationMapMaxY = (int)deformationBounds.yMax;
			AssetManager.Instance.WriteMetaFile(this);
		}
		SetMesh(null);
		ReimportCompleted();
	}

	public Color GetColorFromDeformationDelta(Vector3 deformationDelta, float deformationMapMaxMagnitude)
	{
		return new Color(GetColorValue(deformationDelta.x), GetColorValue(deformationDelta.y), GetColorValue(deformationDelta.z), 1f);
		float GetColorValue(float value)
		{
			return 0.5f + 0.5f * (Mathf.Clamp(value, 0f - deformationMapMaxMagnitude, deformationMapMaxMagnitude) / deformationMapMaxMagnitude);
		}
	}

	public float3[] GetDeformationData(CharacterModel characterModel)
	{
		if (File.Exists(base.ImportFilePath))
		{
			byte[] array = File.ReadAllBytes(base.ImportFilePath);
			float3[] array2 = new float3[array.Length / 12];
			int deformationAxisRemappingX = (int)characterModel.DeformationAxisRemappingX;
			int deformationAxisRemappingY = (int)characterModel.DeformationAxisRemappingY;
			int deformationAxisRemappingZ = (int)characterModel.DeformationAxisRemappingZ;
			for (int i = 0; i < array2.Length; i++)
			{
				float x = math.sign(deformationAxisRemappingX) * BitConverter.ToSingle(array, i * 12 + (math.abs(deformationAxisRemappingX) - 1) * 4);
				float y = math.sign(deformationAxisRemappingY) * BitConverter.ToSingle(array, i * 12 + (math.abs(deformationAxisRemappingY) - 1) * 4);
				float z = math.sign(deformationAxisRemappingZ) * BitConverter.ToSingle(array, i * 12 + (math.abs(deformationAxisRemappingZ) - 1) * 4);
				array2[i] = new float3(x, y, z);
			}
			return array2;
		}
		Debug.LogError("Import file " + base.FileName + " does not exist. Asset needs reimporting.");
		return new float3[0];
	}

	public void SetMesh(Mesh mesh)
	{
		_mesh = mesh;
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (BaseMesh != 0L)
		{
			textWriter.WriteLine("BaseMesh:{0}", BaseMesh.ToString(CultureInfo.InvariantCulture));
		}
		if (DeformationMapMagnitude != 0f)
		{
			textWriter.WriteLine("DeformationMapMagnitude:{0}", DeformationMapMagnitude.ToString(CultureInfo.InvariantCulture));
		}
		if (DeformationMapDimensionX != 0)
		{
			textWriter.WriteLine("DeformationMapDimensionX:{0}", DeformationMapDimensionX);
		}
		if (DeformationMapDimensionY != 0)
		{
			textWriter.WriteLine("DeformationMapDimensionY:{0}", DeformationMapDimensionY);
		}
		textWriter.WriteLine("AutoCrop:{0}", AutoCrop);
		if (DeformationMapMinX != 0)
		{
			textWriter.WriteLine("DeformationMapMinX:{0}", DeformationMapMinX);
		}
		if (DeformationMapMinY != 0)
		{
			textWriter.WriteLine("DeformationMapMinY:{0}", DeformationMapMinY);
		}
		if (DeformationMapMaxX != 0)
		{
			textWriter.WriteLine("DeformationMapMaxX:{0}", DeformationMapMaxX);
		}
		if (DeformationMapMaxY != 0)
		{
			textWriter.WriteLine("DeformationMapMaxY:{0}", DeformationMapMaxY);
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key != null)
		{
			switch (key)
			{
			case "BaseMesh":
				BaseMesh = ulong.Parse(value.Trim());
				break;
			case "DeformationMapMagnitude":
				DeformationMapMagnitude = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
				break;
			case "DeformationMapDimensionX":
				DeformationMapDimensionX = int.Parse(value.Trim());
				break;
			case "DeformationMapDimensionY":
				DeformationMapDimensionY = int.Parse(value.Trim());
				break;
			case "AutoCrop":
				AutoCrop = bool.Parse(value.Trim());
				break;
			case "DeformationMapMinX":
				DeformationMapMinX = int.Parse(value.Trim());
				break;
			case "DeformationMapMinY":
				DeformationMapMinY = int.Parse(value.Trim());
				break;
			case "DeformationMapMaxX":
				DeformationMapMaxX = int.Parse(value.Trim());
				break;
			case "DeformationMapMaxY":
				DeformationMapMaxY = int.Parse(value.Trim());
				break;
			}
		}
	}

	public int TestReimport()
	{
		Mesh mesh = AssetManager.Instance.GetMesh(BaseMesh);
		if (mesh == null)
		{
			return 0;
		}
		if (Mesh == null)
		{
			return 1;
		}
		if (mesh.vertices.Length != Mesh.vertices.Length)
		{
			return 2;
		}
		if (CheckForUVMismatch(mesh))
		{
			return 3;
		}
		return 4;
	}
}
