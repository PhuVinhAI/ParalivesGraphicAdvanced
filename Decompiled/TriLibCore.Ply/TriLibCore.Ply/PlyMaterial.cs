using System;
using System.Collections.Generic;
using System.Globalization;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Ply;

public class PlyMaterial : IMaterial, IObject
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
		_properties[propertyName] = propertyValue;
	}

	public string GetGenericPropertyName(GenericMaterialProperty genericMaterialProperty)
	{
		return genericMaterialProperty switch
		{
			GenericMaterialProperty.DiffuseColor => "diffuse", 
			GenericMaterialProperty.DiffuseMap => "diffuseTex", 
			GenericMaterialProperty.SpecularColor => "specular", 
			GenericMaterialProperty.AlphaValue => "opacity", 
			_ => null, 
		};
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
		case GenericMaterialProperty.DiffuseColor:
			if (!HasProperty("diffuse_coeff"))
			{
				return genericFloatValue;
			}
			return GetFloatValue("diffuse_coeff") * genericFloatValue;
		case GenericMaterialProperty.SpecularColor:
			if (!HasProperty("specular_coeff"))
			{
				return genericFloatValue;
			}
			return GetFloatValue("specular_coeff") * genericFloatValue;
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
		if (materialProperty == GenericMaterialProperty.AlphaValue || (uint)(materialProperty - 14) <= 1u)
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
		return false;
	}
}
