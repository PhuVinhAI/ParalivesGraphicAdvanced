using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.General;

public class VirtualMaterial
{
	public bool HasAlpha;

	public MaterialGlobalIlluminationFlags GlobalIlluminationFlags;

	public Vector2 Offset;

	public Vector2 Tiling = Vector2.one;

	public Dictionary<string, float> FloatProperties { get; } = new Dictionary<string, float>();

	public Dictionary<string, Vector3> VectorProperties { get; } = new Dictionary<string, Vector3>();

	public Dictionary<string, Color> ColorProperties { get; } = new Dictionary<string, Color>();

	public Dictionary<string, Texture> TextureProperties { get; } = new Dictionary<string, Texture>();

	public Dictionary<string, bool> Keywords { get; } = new Dictionary<string, bool>();

	private HashSet<GenericMaterialProperty> _genericMaterialProperties { get; } = new HashSet<GenericMaterialProperty>();

	public void SetProperty(string property, float value, GenericMaterialProperty genericMaterialProperty = GenericMaterialProperty.Unknown)
	{
		FloatProperties[property] = value;
		if (genericMaterialProperty != GenericMaterialProperty.Unknown)
		{
			_genericMaterialProperties.Add(genericMaterialProperty);
		}
	}

	public void SetProperty(string property, Vector3 value, GenericMaterialProperty genericMaterialProperty = GenericMaterialProperty.Unknown)
	{
		VectorProperties[property] = value;
		if (genericMaterialProperty != GenericMaterialProperty.Unknown)
		{
			_genericMaterialProperties.Add(genericMaterialProperty);
		}
	}

	public void SetProperty(string property, Color value, GenericMaterialProperty genericMaterialProperty = GenericMaterialProperty.Unknown)
	{
		ColorProperties[property] = value;
		if (genericMaterialProperty != GenericMaterialProperty.Unknown)
		{
			_genericMaterialProperties.Add(genericMaterialProperty);
		}
	}

	public void SetProperty(string property, Texture value, GenericMaterialProperty genericMaterialProperty = GenericMaterialProperty.Unknown)
	{
		TextureProperties[property] = value;
		if (genericMaterialProperty != GenericMaterialProperty.Unknown && value != null)
		{
			_genericMaterialProperties.Add(genericMaterialProperty);
		}
	}

	public void EnableKeyword(string keyword)
	{
		Keywords[keyword] = true;
	}

	public void DisableKeyword(string keyword)
	{
		Keywords[keyword] = false;
	}

	public bool GenericPropertyIsSetAndValid(GenericMaterialProperty genericMaterialProperty)
	{
		switch (genericMaterialProperty)
		{
		case GenericMaterialProperty.DiffuseColor:
		case GenericMaterialProperty.DiffuseMap:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.DiffuseMap);
		case GenericMaterialProperty.SpecularColor:
		case GenericMaterialProperty.SpecularMap:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.SpecularMap);
		case GenericMaterialProperty.NormalMap:
		case GenericMaterialProperty.NormalStrength:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.NormalMap);
		case GenericMaterialProperty.AlphaValue:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.DisplacementMap);
		case GenericMaterialProperty.OcclusionMap:
		case GenericMaterialProperty.OcclusionStrength:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.OcclusionMap);
		case GenericMaterialProperty.DisplacementMap:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.DisplacementMap);
		case GenericMaterialProperty.EmissionColor:
		case GenericMaterialProperty.EmissionMap:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.EmissionMap);
		case GenericMaterialProperty.Metallic:
		case GenericMaterialProperty.Glossiness:
		case GenericMaterialProperty.MetallicMap:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.MetallicMap);
		case GenericMaterialProperty.ParallaxMap:
			return _genericMaterialProperties.Contains(GenericMaterialProperty.ParallaxMap);
		default:
			return false;
		}
	}
}
