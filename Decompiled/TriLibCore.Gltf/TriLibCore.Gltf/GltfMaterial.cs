using System.Collections.Generic;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Gltf;

public class GltfMaterial : IMaterial, IObject
{
	private readonly IDictionary<string, object> _properties = new Dictionary<string, object>();

	public string Name { get; set; }

	public bool Used { get; set; }

	public bool UsesAlpha => false;

	public int Index { get; set; }

	public bool IsAutodeskInteractive => false;

	public bool Processing { get; set; }

	public bool Processed { get; set; }

	public MaterialShadingSetup MaterialShadingSetup => MaterialShadingSetup.Default;

	public bool UsingSpecularGlossinness
	{
		get
		{
			if (!HasProperty("PbrSpecularGlossiness.DiffuseTexture") && !HasProperty("PbrSpecularGlossiness.SpecularGlossinessTexture"))
			{
				return HasProperty("PbrSpecularGlossiness.GlossinessFactor");
			}
			return true;
		}
	}

	public bool ApplyOffsetAndScale(TextureLoadingContext textureLoadingContext)
	{
		return false;
	}

	public void AddProperty(string propertyName, object propertyValue, bool isTexture)
	{
		if (propertyValue is ITexture texture && propertyName == "NormalTexture")
		{
			texture.TextureFormat = TriLibCore.General.TextureFormat.UNorm;
		}
		_properties[propertyName] = propertyValue;
	}

	public string GetGenericPropertyName(GenericMaterialProperty genericMaterialProperty)
	{
		switch (genericMaterialProperty)
		{
		case GenericMaterialProperty.DiffuseColor:
			if (!UsingSpecularGlossinness)
			{
				return "PbrMetallicRoughness.BaseColorFactor";
			}
			return "PbrSpecularGlossiness.DiffuseFactor";
		case GenericMaterialProperty.DiffuseMap:
			if (!UsingSpecularGlossinness)
			{
				return "PbrMetallicRoughness.BaseColorTexture";
			}
			return "PbrSpecularGlossiness.DiffuseTexture";
		case GenericMaterialProperty.SpecularColor:
			if (!UsingSpecularGlossinness)
			{
				return null;
			}
			return "PbrSpecularGlossiness.SpecularFactor";
		case GenericMaterialProperty.SpecularMap:
			if (!UsingSpecularGlossinness)
			{
				return null;
			}
			return "PbrSpecularGlossiness.SpecularGlossinessTexture";
		case GenericMaterialProperty.NormalMap:
			return "NormalTexture";
		case GenericMaterialProperty.AlphaValue:
			return "Alpha";
		case GenericMaterialProperty.OcclusionMap:
			return "OcclusionTexture";
		case GenericMaterialProperty.EmissionColor:
			return "EmissiveFactor";
		case GenericMaterialProperty.EmissionMap:
			return "EmissiveTexture";
		case GenericMaterialProperty.Metallic:
			if (!UsingSpecularGlossinness)
			{
				return "PbrMetallicRoughness.MetallicFactor";
			}
			return null;
		case GenericMaterialProperty.Glossiness:
			if (!UsingSpecularGlossinness)
			{
				return "PbrMetallicRoughness.RoughnessFactor";
			}
			return "PbrSpecularGlossiness.GlossinessFactor";
		case GenericMaterialProperty.ParallaxMap:
			if (!UsingSpecularGlossinness)
			{
				return "PbrMetallicRoughness.MetallicRoughnessTexture";
			}
			return "PbrSpecularGlossiness.SpecularGlossinessTexture";
		case GenericMaterialProperty.MetallicMap:
			return "PbrMetallicRoughness.MetallicRoughnessTexture";
		default:
			return null;
		}
	}

	public float GetGenericFloatValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null)
	{
		float genericFloatValue = GetGenericFloatValue(genericMaterialProperty);
		if (genericMaterialProperty == GenericMaterialProperty.Glossiness)
		{
			if (!UsingSpecularGlossinness)
			{
				return 1f - genericFloatValue;
			}
			return genericFloatValue;
		}
		return genericFloatValue;
	}

	public Color GetGenericColorValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null)
	{
		return GetGenericColorValue(genericMaterialProperty);
	}

	public float GetGenericFloatValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		if (HasProperty(genericPropertyName))
		{
			return GetFloatValue(genericPropertyName);
		}
		switch (materialProperty)
		{
		case GenericMaterialProperty.AlphaValue:
		case GenericMaterialProperty.OcclusionStrength:
		case GenericMaterialProperty.NormalStrength:
			return 1f;
		case GenericMaterialProperty.Metallic:
		case GenericMaterialProperty.Glossiness:
			if (!UsingSpecularGlossinness)
			{
				return 0f;
			}
			return 1f;
		default:
			return 0f;
		}
	}

	public int GetGenericIntValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		return GetIntValue(genericPropertyName);
	}

	public string GetGenericStringValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		return GetStringValue(genericPropertyName);
	}

	public Vector3 GetGenericVector3Value(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		return GetVector3Value(genericPropertyName);
	}

	public Vector4 GetGenericVector4Value(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		return GetVector4Value(genericPropertyName);
	}

	public Color GetGenericColorValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		if (HasProperty(genericPropertyName))
		{
			return GetColorValue(genericPropertyName);
		}
		if (materialProperty != GenericMaterialProperty.EmissionColor)
		{
			return Color.white;
		}
		return Color.black;
	}

	public ITexture GetGenericTextureValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		return GetTextureValue(genericPropertyName);
	}

	public float GetFloatValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value) && value is float)
		{
			return (float)value;
		}
		return 0f;
	}

	public int GetIntValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value) && value is int)
		{
			return (int)value;
		}
		return 0;
	}

	public string GetStringValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value) && value is string result)
		{
			return result;
		}
		return null;
	}

	public Vector3 GetVector3Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value) && value is Vector3)
		{
			return (Vector3)value;
		}
		return Vector3.zero;
	}

	public Vector4 GetVector4Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value) && value is Vector4)
		{
			return (Vector4)value;
		}
		return Vector4.zero;
	}

	public Color GetColorValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			if (value is Color)
			{
				return (Color)value;
			}
			if (value is Vector3 vector)
			{
				return new Color(vector.x, vector.y, vector.z);
			}
			if (value is Vector4 vector2)
			{
				return vector2;
			}
		}
		return Color.white;
	}

	public ITexture GetTextureValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value) && value is ITexture result)
		{
			return result;
		}
		return null;
	}

	public bool HasProperty(string propertyName)
	{
		if (propertyName == null)
		{
			return false;
		}
		return _properties.ContainsKey(propertyName);
	}

	public bool PostProcessTexture(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.TextureType == TextureType.Metalness)
		{
			Texture metallicTexture;
			if (UsingSpecularGlossinness)
			{
				metallicTexture = null;
			}
			else
			{
				TextureUtils.ExtractChannelData(2, textureLoadingContext, reassign: false, "metallic");
				metallicTexture = textureLoadingContext.UnityTexture;
			}
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Specular, out var loadedTexture);
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.GlossinessOrRoughness, out var loadedTexture2);
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Diffuse, out var loadedTexture3);
			Color genericColorValueMultiplied = GetGenericColorValueMultiplied(GenericMaterialProperty.DiffuseColor);
			Color genericColorValueMultiplied2 = GetGenericColorValueMultiplied(GenericMaterialProperty.SpecularColor);
			float shininessExponent = 1f;
			string genericPropertyName = GetGenericPropertyName(GenericMaterialProperty.Glossiness);
			float? defaultRoughness = (HasProperty(genericPropertyName) ? new float?(GetFloatValue(genericPropertyName)) : ((float?)null));
			string genericPropertyName2 = GetGenericPropertyName(GenericMaterialProperty.Metallic);
			float? defaultMetallic = (HasProperty(genericPropertyName2) ? new float?(GetFloatValue(genericPropertyName2)) : ((float?)null));
			TextureUtils.BuildMetallicTexture(textureLoadingContext, loadedTexture3, metallicTexture, loadedTexture, loadedTexture2, genericColorValueMultiplied, genericColorValueMultiplied2, shininessExponent, defaultRoughness, defaultMetallic, !UsingSpecularGlossinness, mixTextureChannelsWithColors: true);
			TextureUtils.ApplyTexture2D(textureLoadingContext);
			return true;
		}
		if (textureLoadingContext.OriginalUnityTexture != null)
		{
			switch (textureLoadingContext.TextureType)
			{
			case TextureType.Diffuse:
				if (UsingSpecularGlossinness)
				{
					Texture unityTexture = textureLoadingContext.UnityTexture;
					textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Specular, out var loadedTexture4);
					if (unityTexture != null && loadedTexture4 != null)
					{
						TextureUtils.SpecularDiffuseToAlbedo(textureLoadingContext, unityTexture, loadedTexture4);
						TextureUtils.ApplyTexture2D(textureLoadingContext);
						return true;
					}
				}
				break;
			case TextureType.GlossinessOrRoughness:
				if (UsingSpecularGlossinness)
				{
					TextureUtils.ExtractChannelData(3, textureLoadingContext, reassign: false, "glossiness");
				}
				else
				{
					TextureUtils.ExtractChannelData(1, textureLoadingContext, reassign: false, "roughness");
				}
				TextureUtils.ApplyTexture2D(textureLoadingContext);
				return true;
			case TextureType.Occlusion:
				TextureUtils.ExtractChannelData(0, textureLoadingContext, reassign: false, "occlusion");
				TextureUtils.ApplyTexture2D(textureLoadingContext);
				return true;
			}
		}
		return false;
	}
}
