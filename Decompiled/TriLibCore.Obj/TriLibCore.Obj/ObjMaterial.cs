using System;
using System.Collections.Generic;
using System.Globalization;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Obj;

public class ObjMaterial : IMaterial, IObject
{
	private readonly IDictionary<string, object> _properties = new Dictionary<string, object>();

	public string Name { get; set; }

	public bool Used { get; set; }

	public bool UsesAlpha => false;

	public MaterialShadingSetup MaterialShadingSetup => MaterialShadingSetup.Default;

	public int Index { get; set; }

	public bool IsAutodeskInteractive => false;

	public bool Processing { get; set; }

	public bool Processed { get; set; }

	public bool ApplyOffsetAndScale(TextureLoadingContext textureLoadingContext)
	{
		return false;
	}

	public void AddProperty(string propertyName, object propertyValue, bool isTexture)
	{
		if (propertyValue is ITexture texture && (propertyName == "norm" || propertyName == "map_bump"))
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
			return "Kd";
		case GenericMaterialProperty.DiffuseMap:
			return "map_Kd";
		case GenericMaterialProperty.SpecularColor:
			return "Ks";
		case GenericMaterialProperty.SpecularMap:
			return "map_Ks";
		case GenericMaterialProperty.NormalMap:
			if (!HasProperty("norm"))
			{
				return "map_bump";
			}
			return "norm";
		case GenericMaterialProperty.AlphaValue:
			if (!HasProperty("d"))
			{
				return "Tr";
			}
			return "d";
		case GenericMaterialProperty.EmissionColor:
			return "Ke";
		case GenericMaterialProperty.EmissionMap:
			return "map_Ke";
		case GenericMaterialProperty.Metallic:
			return "Pm";
		case GenericMaterialProperty.Glossiness:
			return "Pr";
		case GenericMaterialProperty.ParallaxMap:
			return "map_Pr";
		case GenericMaterialProperty.MetallicMap:
			if (!HasProperty("map_Pm"))
			{
				return "map_Ns";
			}
			return "map_Pm";
		case GenericMaterialProperty.DisplacementMap:
			if (!HasProperty("map_d"))
			{
				return "map_Tr";
			}
			return "map_d";
		default:
			return null;
		}
	}

	public Color GetGenericColorValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null)
	{
		return GetGenericColorValue(genericMaterialProperty);
	}

	public float GetGenericFloatValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null)
	{
		float genericFloatValue = GetGenericFloatValue(genericMaterialProperty);
		switch (genericMaterialProperty)
		{
		case GenericMaterialProperty.Glossiness:
			return 1f - genericFloatValue;
		case GenericMaterialProperty.AlphaValue:
			if (!HasProperty("Tr"))
			{
				return genericFloatValue;
			}
			return 1f - genericFloatValue;
		default:
			return genericFloatValue;
		}
	}

	public float GetGenericFloatValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		if (HasProperty(genericPropertyName))
		{
			return GetFloatValue(genericPropertyName);
		}
		if (materialProperty == GenericMaterialProperty.AlphaValue || materialProperty == GenericMaterialProperty.Glossiness || (uint)(materialProperty - 14) <= 1u)
		{
			return 1f;
		}
		return 0f;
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
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return Convert.ToSingle(value, CultureInfo.InvariantCulture);
		}
		return 0f;
	}

	public int GetIntValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return Convert.ToInt32(value);
		}
		return 0;
	}

	public string GetStringValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return Convert.ToString(value, CultureInfo.InvariantCulture);
		}
		return null;
	}

	public Vector3 GetVector3Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return (Vector3)value;
		}
		return Vector3.zero;
	}

	public Vector4 GetVector4Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return (Vector4)value;
		}
		return Vector4.zero;
	}

	public Color GetColorValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return (Color)value;
		}
		return Color.white;
	}

	public ITexture GetTextureValue(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			return (ITexture)value;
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
			Texture unityTexture = textureLoadingContext.UnityTexture;
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Specular, out var loadedTexture);
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.GlossinessOrRoughness, out var loadedTexture2);
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Diffuse, out var loadedTexture3);
			Color genericColorValueMultiplied = GetGenericColorValueMultiplied(GenericMaterialProperty.DiffuseColor);
			Color genericColorValueMultiplied2 = GetGenericColorValueMultiplied(GenericMaterialProperty.SpecularColor);
			float shininessExponent = 0f;
			string genericPropertyName = GetGenericPropertyName(GenericMaterialProperty.Glossiness);
			float? defaultRoughness = (HasProperty(genericPropertyName) ? new float?(GetFloatValue(genericPropertyName)) : ((float?)null));
			string genericPropertyName2 = GetGenericPropertyName(GenericMaterialProperty.Metallic);
			float? defaultMetallic = (HasProperty(genericPropertyName2) ? new float?(GetFloatValue(genericPropertyName2)) : ((float?)null));
			TextureUtils.BuildMetallicTexture(textureLoadingContext, loadedTexture3, unityTexture, loadedTexture, loadedTexture2, genericColorValueMultiplied, genericColorValueMultiplied2, shininessExponent, defaultRoughness, defaultMetallic, usingRoughness: true);
			TextureUtils.ApplyTexture2D(textureLoadingContext);
			return true;
		}
		return false;
	}
}
