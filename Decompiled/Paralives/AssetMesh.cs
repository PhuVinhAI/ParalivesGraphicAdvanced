using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class AssetMesh : AssetData
{
	private Mesh _mesh;

	private ulong _lastAlternateTextureMapUsed;

	[VisibleInInspector]
	[InspectorOrder(0)]
	public float SliceXMin;

	[VisibleInInspector]
	[InspectorOrder(1)]
	public float SliceXMax;

	[VisibleInInspector]
	[InspectorOrder(2)]
	public float SliceYMin;

	[VisibleInInspector]
	[InspectorOrder(3)]
	public float SliceYMax;

	[VisibleInInspector]
	[InspectorOrder(4)]
	public float SliceZMin;

	[VisibleInInspector]
	[InspectorOrder(5)]
	public float SliceZMax;

	[VisibleInInspector]
	[InspectorOrder(6)]
	public bool IsTiled;

	[VisibleInInspector]
	[InspectorOrder(7)]
	public bool AllowsTilingStretch;

	[VisibleInInspector]
	[InspectorOrder(8)]
	public float PaddingXMin;

	[VisibleInInspector]
	[InspectorOrder(9)]
	public float PaddingXMax;

	[VisibleInInspector]
	[InspectorOrder(10)]
	public float PaddingYMin;

	[VisibleInInspector]
	[InspectorOrder(11)]
	public float PaddingYMax;

	[VisibleInInspector]
	[InspectorOrder(12)]
	public float PaddingZMin;

	[VisibleInInspector]
	[InspectorOrder(13)]
	public float PaddingZMax;

	[VisibleInInspector]
	[InspectorOrder(14)]
	public float TileOffsetZY;

	[VisibleInInspector]
	[InspectorOrder(15)]
	public float HoleYPadding;

	[VisibleInInspector]
	[InspectorOrder(16)]
	public bool AlwaysUseSourceMesh;

	public Vector3[][] TiledVertices;

	public int[][] TiledTriangles;

	public string[] BoneNames { get; set; }

	public bool IsBoneRemapingDone { get; set; }

	public bool AsyncLoad { get; set; }

	public override AssetType AssetType => AssetType.Mesh;

	public override AssetType[] CanConvertToAssetTypes => new AssetType[1] { AssetType.MeshDeformationTarget };

	public override bool IsReimportable => true;

	public Mesh Mesh
	{
		get
		{
			if (!base.IsLoaded && !base.IsLoading)
			{
				if (AlwaysUseSourceMesh)
				{
					FBXOBJLoadingManagerBase<SourceMeshLoadingManager>.Instance.CreateRequest(this, async: false);
				}
				else
				{
					ImportedMeshLoadingManager.Instance.CreateRequest(this, AsyncLoad);
				}
				base.IsLoading = true;
			}
			return _mesh;
		}
	}

	public void SetMesh(Mesh mesh)
	{
		_mesh = mesh;
		base.IsLoaded = true;
		base.IsLoading = false;
	}

	public override void WriteMetaFileData(TextWriter textWriter)
	{
		base.WriteMetaFileData(textWriter);
		if (SliceXMin != 0f)
		{
			textWriter.WriteLine("SliceXMin:{0}", SliceXMin.ToString(CultureInfo.InvariantCulture));
		}
		if (SliceXMax != 0f)
		{
			textWriter.WriteLine("SliceXMax:{0}", SliceXMax.ToString(CultureInfo.InvariantCulture));
		}
		if (SliceYMin != 0f)
		{
			textWriter.WriteLine("SliceYMin:{0}", SliceYMin.ToString(CultureInfo.InvariantCulture));
		}
		if (SliceYMax != 0f)
		{
			textWriter.WriteLine("SliceYMax:{0}", SliceYMax.ToString(CultureInfo.InvariantCulture));
		}
		if (SliceZMin != 0f)
		{
			textWriter.WriteLine("SliceZMin:{0}", SliceZMin.ToString(CultureInfo.InvariantCulture));
		}
		if (SliceZMax != 0f)
		{
			textWriter.WriteLine("SliceZMax:{0}", SliceZMax.ToString(CultureInfo.InvariantCulture));
		}
		if (IsTiled)
		{
			textWriter.WriteLine("IsTiled:{0}", IsTiled);
		}
		if (AllowsTilingStretch)
		{
			textWriter.WriteLine("AllowsTilingStretch:{0}", AllowsTilingStretch);
		}
		if (PaddingXMin != 0f)
		{
			textWriter.WriteLine("PaddingXMin:{0}", PaddingXMin.ToString(CultureInfo.InvariantCulture));
		}
		if (PaddingXMax != 0f)
		{
			textWriter.WriteLine("PaddingXMax:{0}", PaddingXMax.ToString(CultureInfo.InvariantCulture));
		}
		if (PaddingYMin != 0f)
		{
			textWriter.WriteLine("PaddingYMin:{0}", PaddingYMin.ToString(CultureInfo.InvariantCulture));
		}
		if (PaddingYMax != 0f)
		{
			textWriter.WriteLine("PaddingYMax:{0}", PaddingYMax.ToString(CultureInfo.InvariantCulture));
		}
		if (PaddingZMin != 0f)
		{
			textWriter.WriteLine("PaddingZMin:{0}", PaddingZMin.ToString(CultureInfo.InvariantCulture));
		}
		if (PaddingZMax != 0f)
		{
			textWriter.WriteLine("PaddingZMax:{0}", PaddingZMax.ToString(CultureInfo.InvariantCulture));
		}
		if (TileOffsetZY != 0f)
		{
			textWriter.WriteLine("TileOffsetZY:{0}", TileOffsetZY.ToString(CultureInfo.InvariantCulture));
		}
		if (HoleYPadding != 0f)
		{
			textWriter.WriteLine("HoleYPadding:{0}", HoleYPadding.ToString(CultureInfo.InvariantCulture));
		}
		if (AlwaysUseSourceMesh)
		{
			textWriter.WriteLine("AlwaysUseSourceMesh:{0}", AlwaysUseSourceMesh);
		}
	}

	public override void ReadMetaFileLine(string key, string value)
	{
		base.ReadMetaFileLine(key, value);
		if (key == "SliceXMin")
		{
			SliceXMin = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "SliceXMax")
		{
			SliceXMax = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "SliceYMin")
		{
			SliceYMin = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "SliceYMax")
		{
			SliceYMax = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "SliceZMin")
		{
			SliceZMin = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "SliceZMax")
		{
			SliceZMax = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "IsTiled")
		{
			IsTiled = bool.Parse(value.Trim());
		}
		if (key == "AllowsTilingStretch")
		{
			AllowsTilingStretch = bool.Parse(value.Trim());
		}
		if (key == "PaddingXMin")
		{
			PaddingXMin = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "PaddingXMax")
		{
			PaddingXMax = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "PaddingYMin")
		{
			PaddingYMin = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "PaddingYMax")
		{
			PaddingYMax = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "PaddingZMin")
		{
			PaddingZMin = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "PaddingZMax")
		{
			PaddingZMax = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "TileOffsetZY")
		{
			TileOffsetZY = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "HoleYPadding")
		{
			HoleYPadding = float.Parse(value.Trim(), CultureInfo.InvariantCulture);
		}
		if (key == "AlwaysUseSourceMesh")
		{
			AlwaysUseSourceMesh = bool.Parse(value.Trim());
		}
	}

	public override void Reimport()
	{
		if (base.AddressableCatalogGUID != 0L)
		{
			GameObject gameObject = Object.Instantiate(Addressables.LoadAssetAsync<GameObject>(base.FileNameNoExtension).WaitForCompletion());
			SkinnedMeshRenderer componentInChildren = gameObject.GetComponentInChildren<SkinnedMeshRenderer>();
			Mesh sharedMesh = componentInChildren.sharedMesh;
			string[] array = new string[componentInChildren.bones.Length];
			for (int i = 0; i < componentInChildren.bones.Length; i++)
			{
				array[i] = componentInChildren.bones[i].name;
			}
			BoneNames = array;
			SetMesh(sharedMesh);
			Object.Destroy(gameObject);
			CustomMeshFileUtils.WriteCustomMeshFile(base.ImportFilePath, sharedMesh, BoneNames);
			ReimportCompleted();
		}
		else
		{
			FBXOBJLoadingManagerBase<SourceMeshLoadingManager>.Instance.CreateRequest(this, async: false);
			Mesh mesh = Mesh;
			CustomMeshFileUtils.WriteCustomMeshFile(base.ImportFilePath, mesh, BoneNames);
			ReimportCompleted();
		}
	}

	public override void TriggerLoadProcess()
	{
		_ = Mesh;
	}

	public override void Unload()
	{
		base.Unload();
		if (_mesh != null)
		{
			Object.Destroy(_mesh);
			_mesh = null;
		}
	}

	public void RemapVertexColors(ulong alternateDeformationTextureMapGUID)
	{
		if (_lastAlternateTextureMapUsed == alternateDeformationTextureMapGUID)
		{
			return;
		}
		AssetTextureMap assetOfType = AssetManager.Instance.GetAssetOfType<AssetTextureMap>(alternateDeformationTextureMapGUID);
		Color[] textureMap = assetOfType.GetTextureMap();
		int textureMapMinX = assetOfType.TextureMapMinX;
		int textureMapMaxX = assetOfType.TextureMapMaxX;
		int textureMapMinY = assetOfType.TextureMapMinY;
		int textureMapMaxY = assetOfType.TextureMapMaxY;
		_lastAlternateTextureMapUsed = alternateDeformationTextureMapGUID;
		Vector2[] uv = _mesh.uv2;
		Color[] array = new Color[uv.Length];
		for (int i = 0; i < uv.Length; i++)
		{
			Vector2 vector = uv[i];
			int num = (int)(vector.x * 1024f);
			int num2 = (int)(vector.y * 2048f);
			Color color = Color.black;
			if (num >= textureMapMinX && num2 >= textureMapMinY && num < textureMapMaxX && num2 < textureMapMaxY)
			{
				int num3 = num - textureMapMinX;
				int num4 = num2 - textureMapMinY;
				color = textureMap[num4 * (textureMapMaxX - textureMapMinX) + num3];
			}
			array[i] = color;
		}
		_mesh.SetColors(array);
	}
}
