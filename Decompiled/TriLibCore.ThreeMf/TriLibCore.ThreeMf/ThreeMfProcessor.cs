using System.Collections.Generic;
using System.IO;
using System.Linq;
using IxMilia.ThreeMf;
using TriLibCore.Extensions;
using TriLibCore.Geometries;
using TriLibCore.Interfaces;
using TriLibCore.ThreeMf.Reader;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.ThreeMf;

public class ThreeMfProcessor
{
	private const int GeometriesCapacity = 32;

	private const int TextureGeometriesBegin = 715827882;

	private const int ColorGeometriesBegin = 1431655764;

	private ThreeMfReader _reader;

	private ThreeMfRootModel _rootModel;

	private Dictionary<ThreeMfTexture2D, ThreeMfTexture> _allTextures;

	private Dictionary<ThreeMfBase, ThreeMfMaterial> _allMaterials;

	private Dictionary<ThreeMfTexture2D, ThreeMfMaterial> _allTextureMaterials;

	private Dictionary<ThreeMfColorGroup, IList<Color>> _allConvertedColorGroups;

	private Dictionary<ThreeMfTexture2DGroup, IList<Vector2>> _allConvertedCoordinates;

	private ThreeMfGeometry GetActiveGeometry(ThreeMfGeometryGroup geometryGroup, int finalIndex, bool isQuad)
	{
		return geometryGroup.GetGeometry<ThreeMfGeometry>(_reader.AssetLoaderContext, finalIndex, isQuad);
	}

	public IRootModel Process(ThreeMfReader reader, Stream stream)
	{
		_reader = reader;
		ThreeMfFile threeMfFile = ThreeMfFile.Load(stream);
		reader.UpdateLoadingPercentage(1f);
		ThreeMfModel[] array = new ThreeMfModel[threeMfFile.Models.Count];
		_rootModel = new ThreeMfRootModel();
		_rootModel.Name = "Root";
		_rootModel.LocalScale = Vector3.one;
		_rootModel.LocalRotation = Quaternion.identity;
		_rootModel.Visibility = true;
		_rootModel.Children = array;
		_rootModel.AllModels = _rootModel.Children;
		_rootModel.File = threeMfFile;
		_reader.ModelCount = array.Length;
		for (int i = 0; i < array.Length; i++)
		{
			IxMilia.ThreeMf.ThreeMfModel threeMfModel = threeMfFile.Models[i];
			_allMaterials = new Dictionary<ThreeMfBase, ThreeMfMaterial>();
			_allConvertedColorGroups = new Dictionary<ThreeMfColorGroup, IList<Color>>();
			_allConvertedCoordinates = new Dictionary<ThreeMfTexture2DGroup, IList<Vector2>>();
			_allTextureMaterials = new Dictionary<ThreeMfTexture2D, ThreeMfMaterial>();
			_allTextures = new Dictionary<ThreeMfTexture2D, ThreeMfTexture>();
			if (reader.AssetLoaderContext.Options.ImportMaterials)
			{
				foreach (ThreeMfBaseMaterials item in from x in threeMfModel.Resources
					where x.GetType() == typeof(ThreeMfBaseMaterials)
					select x as ThreeMfBaseMaterials)
				{
					foreach (ThreeMfBase basis in item.Bases)
					{
						ConvertMaterial(basis);
					}
				}
			}
			reader.UpdateLoadingPercentage(1f, i + 1, 5f);
			if (reader.AssetLoaderContext.Options.ImportColors)
			{
				foreach (ThreeMfColorGroup item2 in from x in threeMfModel.Resources
					where x.GetType() == typeof(ThreeMfColorGroup)
					select x as ThreeMfColorGroup)
				{
					Color[] array2 = new Color[item2.Colors.Count];
					for (int num = 0; num < array2.Length; num++)
					{
						array2[num] = ConvertColor(item2.Colors[num].Color);
					}
					_allConvertedColorGroups.Add(item2, array2);
				}
			}
			reader.UpdateLoadingPercentage(2f, i + 1, 5f);
			if (reader.AssetLoaderContext.Options.ImportTextures)
			{
				foreach (ThreeMfTexture2D item3 in from x in threeMfModel.Resources
					where x.GetType() == typeof(ThreeMfTexture2D)
					select x as ThreeMfTexture2D)
				{
					ConvertTexture(item3);
				}
			}
			reader.UpdateLoadingPercentage(3f, i + 1, 5f);
			if (reader.AssetLoaderContext.Options.ImportTextures || reader.AssetLoaderContext.Options.ImportMaterials)
			{
				foreach (ThreeMfTexture2DGroup item4 in from x in threeMfModel.Resources
					where x.GetType() == typeof(ThreeMfTexture2DGroup)
					select x as ThreeMfTexture2DGroup)
				{
					Vector2[] array3 = new Vector2[item4.Coordinates.Count];
					for (int num2 = 0; num2 < array3.Length; num2++)
					{
						array3[num2] = ConvertUV(item4.Coordinates[num2]);
					}
					_allConvertedCoordinates.Add(item4, array3);
				}
			}
			reader.UpdateLoadingPercentage(4f, i + 1, 5f);
			ThreeMfModel threeMfModel2 = new ThreeMfModel
			{
				Name = threeMfModel.Title,
				LocalScale = Vector3.one,
				Visibility = true,
				LocalRotation = Quaternion.Euler(270f, 0f, 0f)
			};
			for (int num3 = 0; num3 < threeMfModel.Items.Count; num3++)
			{
				ThreeMfModelItem threeMfModelItem = threeMfModel.Items[num3];
				if (threeMfModelItem.Object is ThreeMfObject threeMfObject)
				{
					ConvertObject(threeMfObject, threeMfModelItem.Transform, threeMfModel2);
				}
			}
			reader.UpdateLoadingPercentage(5f, i + 1, 5f);
			array[i] = threeMfModel2;
		}
		return _rootModel;
	}

	private void ConvertTexture(ThreeMfTexture2D originalTexture)
	{
		ThreeMfTexture threeMfTexture = new ThreeMfTexture();
		threeMfTexture.Name = originalTexture.Id.ToString();
		threeMfTexture.Data = originalTexture.TextureBytes;
		threeMfTexture.WrapModeU = ((originalTexture.TileStyleU == ThreeMfTileStyle.Clamp) ? TextureWrapMode.Clamp : TextureWrapMode.Repeat);
		threeMfTexture.WrapModeV = ((originalTexture.TileStyleV == ThreeMfTileStyle.Clamp) ? TextureWrapMode.Clamp : TextureWrapMode.Repeat);
		_allTextures.Add(originalTexture, threeMfTexture);
		_rootModel.AllTextures.Add(threeMfTexture);
	}

	private void ConvertObject(ThreeMfObject threeMfObject, ThreeMfMatrix transform, ThreeMfModel parentModel)
	{
		ThreeMfModel parentModel2 = ConvertModel(threeMfObject, transform, parentModel);
		if (threeMfObject.Components == null)
		{
			return;
		}
		for (int i = 0; i < threeMfObject.Components.Count; i++)
		{
			ThreeMfComponent threeMfComponent = threeMfObject.Components[i];
			if (threeMfComponent.Object is ThreeMfObject threeMfObject2)
			{
				ConvertObject(threeMfObject2, threeMfComponent.Transform, parentModel2);
			}
		}
	}

	private void ConvertMaterial(ThreeMfBase originalBase)
	{
		ThreeMfMaterial threeMfMaterial = new ThreeMfMaterial();
		threeMfMaterial.Name = originalBase.Name;
		threeMfMaterial.Index = _allMaterials.Count;
		Color color = ConvertColor(originalBase.Color);
		threeMfMaterial.AddProperty("displayColor", color, isTexture: false);
		_allMaterials.Add(originalBase, threeMfMaterial);
		_rootModel.AllMaterials.Add(threeMfMaterial);
	}

	private static float ConvertSingle(double value)
	{
		return (float)(ThreeMfReader.ThreeMfConversionPrecision.HasValue ? (value * ThreeMfReader.ThreeMfConversionPrecision.Value) : value);
	}

	private static Matrix4x4 ConvertMatrix(ThreeMfMatrix transform)
	{
		return new Matrix4x4
		{
			m00 = ConvertSingle(transform.M00),
			m01 = ConvertSingle(transform.M10),
			m02 = ConvertSingle(transform.M20),
			m03 = ConvertSingle(transform.M30),
			m10 = ConvertSingle(transform.M01),
			m11 = ConvertSingle(transform.M11),
			m12 = ConvertSingle(transform.M21),
			m13 = ConvertSingle(transform.M31),
			m20 = ConvertSingle(transform.M02),
			m21 = ConvertSingle(transform.M12),
			m22 = ConvertSingle(transform.M22),
			m23 = ConvertSingle(transform.M32),
			m30 = 0f,
			m31 = 0f,
			m32 = 0f,
			m33 = 1f
		};
	}

	private ThreeMfModel ConvertModel(ThreeMfObject originalObject, ThreeMfMatrix transform, ThreeMfModel parentModel)
	{
		ThreeMfGeometryGroup threeMfGeometryGroup;
		if (_reader.AssetLoaderContext.Options.ImportMeshes && originalObject.Mesh != null && originalObject.Mesh.Triangles.Count > 0)
		{
			int count = originalObject.Mesh.Triangles.Count;
			threeMfGeometryGroup = new ThreeMfGeometryGroup();
			threeMfGeometryGroup.Setup(_reader.AssetLoaderContext, count * 3, count * 3, 32, 0);
			_rootModel.AllGeometryGroups.Add(threeMfGeometryGroup);
			for (int i = 0; i < originalObject.Mesh.Triangles.Count; i++)
			{
				ThreeMfTriangle threeMfTriangle = originalObject.Mesh.Triangles[i];
				ThreeMfBase threeMfBase = null;
				ThreeMfTexture2D threeMfTexture2D = null;
				int num = 0;
				Vector2 uv = Vector2.zero;
				Vector2 uv2 = Vector2.zero;
				Vector2 uv3 = Vector2.zero;
				Color color = Color.white;
				Color color2 = Color.white;
				Color color3 = Color.white;
				if (threeMfTriangle.PropertyResource != null)
				{
					if (_reader.AssetLoaderContext.Options.ImportMaterials && threeMfTriangle.PropertyResource is ThreeMfBaseMaterials threeMfBaseMaterials)
					{
						num = threeMfTriangle.V1PropertyIndex.GetValueOrDefault();
						threeMfBase = threeMfBaseMaterials.Bases[num];
					}
					else if (_reader.AssetLoaderContext.Options.ImportMaterials && _reader.AssetLoaderContext.Options.ImportTextures && threeMfTriangle.PropertyResource is ThreeMfTexture2DGroup threeMfTexture2DGroup)
					{
						threeMfTexture2D = threeMfTexture2DGroup.Texture;
						int valueOrDefault = threeMfTriangle.V1PropertyIndex.GetValueOrDefault();
						int valueOrDefault2 = threeMfTriangle.V2PropertyIndex.GetValueOrDefault();
						int valueOrDefault3 = threeMfTriangle.V3PropertyIndex.GetValueOrDefault();
						IList<Vector2> list = _allConvertedCoordinates[threeMfTexture2DGroup];
						uv = list[valueOrDefault];
						uv2 = list[valueOrDefault2];
						uv3 = list[valueOrDefault3];
						num = 715827882 + threeMfTexture2D.Id;
					}
					else if (_reader.AssetLoaderContext.Options.ImportColors && threeMfTriangle.PropertyResource is ThreeMfColorGroup key)
					{
						int valueOrDefault4 = threeMfTriangle.V1PropertyIndex.GetValueOrDefault();
						IList<Color> list2 = _allConvertedColorGroups[key];
						color = list2[valueOrDefault4];
						if (threeMfTriangle.V2PropertyIndex.HasValue)
						{
							int value = threeMfTriangle.V2PropertyIndex.Value;
							color2 = list2[value];
						}
						else
						{
							color2 = color;
						}
						if (threeMfTriangle.V3PropertyIndex.HasValue)
						{
							int value2 = threeMfTriangle.V3PropertyIndex.Value;
							color3 = list2[value2];
						}
						else
						{
							color3 = color;
						}
						num = 1431655764;
					}
				}
				Vector3 position = ConvertVertex(threeMfTriangle.V1) * _reader.AssetLoaderContext.Options.ScaleFactor;
				Vector3 position2 = ConvertVertex(threeMfTriangle.V2) * _reader.AssetLoaderContext.Options.ScaleFactor;
				Vector3 position3 = ConvertVertex(threeMfTriangle.V3) * _reader.AssetLoaderContext.Options.ScaleFactor;
				ThreeMfGeometry activeGeometry = GetActiveGeometry(threeMfGeometryGroup, num, isQuad: false);
				activeGeometry.ThreeMfBase = threeMfBase;
				activeGeometry.ThreeMfTexture2D = threeMfTexture2D;
				activeGeometry.AddVertex(_reader.AssetLoaderContext, threeMfGeometryGroup.VerticesData.Count, new PositionNormalColorUV1VertexData(position3, default(Vector3), default(Vector4), color3, uv3, i));
				activeGeometry.AddVertex(_reader.AssetLoaderContext, threeMfGeometryGroup.VerticesData.Count, new PositionNormalColorUV1VertexData(position2, default(Vector3), default(Vector4), color2, uv2, i));
				activeGeometry.AddVertex(_reader.AssetLoaderContext, threeMfGeometryGroup.VerticesData.Count, new PositionNormalColorUV1VertexData(position, default(Vector3), default(Vector4), color, uv, i));
			}
		}
		else
		{
			threeMfGeometryGroup = null;
		}
		ThreeMfModel threeMfModel = new ThreeMfModel();
		threeMfModel.Name = originalObject.Name ?? originalObject.PartNumber ?? originalObject.Id.ToString();
		threeMfModel.Visibility = true;
		Matrix4x4 value3 = ConvertMatrix(transform);
		value3 = RightHandToLeftHandConverter.ConvertMatrix(value3);
		threeMfModel.LocalPosition = value3.GetMatrixPosition() * _reader.AssetLoaderContext.Options.ScaleFactor;
		threeMfModel.LocalRotation = value3.GetMatrixRotation();
		threeMfModel.LocalScale = value3.GetMatrixScale();
		threeMfModel.Parent = parentModel;
		if (threeMfGeometryGroup != null)
		{
			int[] array = new int[threeMfGeometryGroup.GeometriesData.Count];
			foreach (ThreeMfGeometry value5 in threeMfGeometryGroup.GeometriesData.Values)
			{
				int index = value5.Index;
				if (value5.ThreeMfBase != null)
				{
					array[index] = _allMaterials[value5.ThreeMfBase].Index;
				}
				else if (value5.ThreeMfTexture2D != null)
				{
					if (!_allTextureMaterials.TryGetValue(value5.ThreeMfTexture2D, out var value4))
					{
						value4 = ConvertTextureMaterial(value5);
					}
					array[index] = value4.Index;
				}
				else
				{
					array[index] = -1;
				}
				value5.Index = index;
			}
			threeMfModel.GeometryGroup = threeMfGeometryGroup;
			threeMfModel.MaterialIndices = array;
		}
		parentModel.Children.Add(threeMfModel);
		return threeMfModel;
	}

	private ThreeMfMaterial ConvertTextureMaterial(ThreeMfGeometry geometry)
	{
		ThreeMfMaterial threeMfMaterial = new ThreeMfMaterial();
		threeMfMaterial.Name = geometry.ThreeMfTexture2D.Id.ToString();
		threeMfMaterial.Index = _rootModel.AllMaterials.Count;
		threeMfMaterial.AddProperty("diffuseTex", _allTextures[geometry.ThreeMfTexture2D], isTexture: true);
		_allTextureMaterials.Add(geometry.ThreeMfTexture2D, threeMfMaterial);
		_rootModel.AllMaterials.Add(threeMfMaterial);
		return threeMfMaterial;
	}

	private static Color ConvertColor(ThreeMfsRGBColor threeMfColor)
	{
		return new Color((float)(int)threeMfColor.R / 255f, (float)(int)threeMfColor.G / 255f, (float)(int)threeMfColor.B / 255f, (float)(int)threeMfColor.A / 255f);
	}

	private static Vector3 ConvertVertex(ThreeMfVertex threeMfVertex)
	{
		return RightHandToLeftHandConverter.ConvertVector(new Vector3(ConvertSingle(threeMfVertex.X), ConvertSingle(threeMfVertex.Y), ConvertSingle(threeMfVertex.Z)));
	}

	private static Vector2 ConvertUV(ThreeMfTexture2DCoordinate threeMfTexture2DCoordinate)
	{
		return new Vector2(ConvertSingle(threeMfTexture2DCoordinate.U), ConvertSingle(threeMfTexture2DCoordinate.V));
	}
}
