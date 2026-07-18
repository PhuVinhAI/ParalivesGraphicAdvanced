using System.Collections.Generic;
using System.Linq;
using TriLibCore.Extensions;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXMaterial : FBXObject, IMaterial, IObject
{
	public int MultiLayer;

	public string ShadingModel;

	public FBXImplementation Implementation;

	private Dictionary<string, object> _properties;

	private const string StingRayDiffuseMapPropertyName = "color_map";

	private const string StingRayNormalMapPropertyName = "normal_map";

	private const string StingRayOcclusionMapPropertyName = "ao_map";

	private const string StingRayEmissionMapPropertyName = "emissive_map";

	private const string StingRayMetallicMapPropertyName = "metallic_map";

	private const string StingRayDiffuseColorPropertyName = "base_color";

	private const string StingRayEmissionColorPropertyName = "emissive";

	private const string StingRayMetallicPropertyName = "metallic";

	private const string StingRayRoughnessPropertyName = "roughness";

	private const string StingRayRoughnessMapPropertyName = "roughness_map";

	private const string DefaultDiffuseColor = "DiffuseColor";

	private const string DefaultDiffuseFactor = "DiffuseFactor";

	private const string DefaultSpecularColor = "SpecularColor";

	private const string DefaultSpecularFactor = "SpecularFactor";

	private const string DefaultShininessExponent = "ShininessExponent";

	private const string DefaultShininess = "Shininess";

	private const string DefaultOpacity = "Opacity";

	private const string DefaultTransparencyFactor = "TransparencyFactor";

	private const string DefaultEmissiveColor = "EmissiveColor";

	private const string DefaultEmissiveFactor = "EmissiveFactor";

	private const string DefaultNormalMap = "NormalMap";

	private const string DefaultBump = "Bump";

	private const string DefaultReflectionFactor = "ReflectionFactor";

	private const string DefaultTransparentColor = "TransparentColor";

	private const string ArnoldBaseColor = "base_color";

	private const string ArnoldRoughness = "roughness";

	private const string ArnoldMetalness = "metalness";

	private const string ArnoldTransColor = "trans_color";

	private const string ArnoldEmitColor = "emit_color";

	private const string ArnoldBump = "bump";

	private const string ArnoldReflColor = "refl_color";

	private const string ArnoldTransparency = "transparency";

	private const string ArnoldBaseColorMap = "base_color_map";

	private const string ArnoldRoughnessMap = "roughness_map";

	private const string ArnoldMetalnessMap = "metalness_map";

	private const string ArnoldTransColorMap = "trans_color_map";

	private const string ArnoldEmitColorMap = "emit_color_map";

	private const string ArnoldBumpMap = "bump_map";

	private const string ArnoldReflColorMap = "refl_color_map";

	private static readonly string[] NormalMapPropertyNames = new string[5] { "NormalMap", "Bump", "normal_map", "bump_map", "norm_map" };

	public bool UsingRoughness
	{
		get
		{
			if (!Is3DsMaxArnoldStandardSurfaceMaterial && !IsStingRayMaterial && !IsPhongMaterial)
			{
				if (Is3DsMaxMetalRough)
				{
					return GetIntValue("useGlossiness") == 2;
				}
				return false;
			}
			return true;
		}
	}

	public MaterialShadingSetup MaterialShadingSetup => MaterialShadingSetup.Default;

	public int Index { get; set; }

	public bool IsPhongMaterial
	{
		get
		{
			if (!(ShadingModel == "Phong") && !(ShadingModel == "phong") && !(ShadingModel == "Lambert"))
			{
				return ShadingModel == "lambert";
			}
			return true;
		}
	}

	private bool IsStingRayMaterial
	{
		get
		{
			if (Implementation != null)
			{
				return Implementation.RenderAPI == "SFX_PBS_SHADER";
			}
			return false;
		}
	}

	private bool Is3DsMaxPhysicalMaterial
	{
		get
		{
			int intValue = GetIntValue("ClassIDa");
			int intValue2 = GetIntValue("ClassIDb");
			if (intValue == 1030429932)
			{
				return intValue2 == -559038463;
			}
			return false;
		}
	}

	private bool Is3DsMaxMetalRough
	{
		get
		{
			int intValue = GetIntValue("ClassIDa");
			int intValue2 = GetIntValue("ClassIDb");
			if (intValue == -804315648)
			{
				return intValue2 == -1099438848;
			}
			return false;
		}
	}

	private bool Is3DsMaxSpecGloss
	{
		get
		{
			int intValue = GetIntValue("ClassIDa");
			int intValue2 = GetIntValue("ClassIDb");
			if (intValue == -804315648)
			{
				return intValue2 == 31173939;
			}
			return false;
		}
	}

	private bool IsMayaArnoldStandardSurfaceMaterial
	{
		get
		{
			if (GetIntValue("TypeId") != 1138001)
			{
				if (Implementation != null)
				{
					return Implementation.RenderAPI == "ARNOLD_SHADER_ID";
				}
				return false;
			}
			return true;
		}
	}

	private bool Is3DsMaxArnoldStandardSurfaceMaterial
	{
		get
		{
			int intValue = GetIntValue("ClassIDa");
			int intValue2 = GetIntValue("ClassIDb");
			if (intValue == 2121471519)
			{
				return intValue2 == 1660373836;
			}
			return false;
		}
	}

	public bool IsAutodeskInteractive
	{
		get
		{
			if (!IsStingRayMaterial && !Is3DsMaxPhysicalMaterial && !IsMayaArnoldStandardSurfaceMaterial && !Is3DsMaxArnoldStandardSurfaceMaterial && !Is3DsMaxMetalRough)
			{
				return Is3DsMaxSpecGloss;
			}
			return true;
		}
	}

	public bool IsUnknownOrPhongMaterial => !IsAutodeskInteractive;

	public bool Processing { get; set; }

	public bool Processed { get; set; }

	public bool UsesAlpha => GetGenericPropertyName(GenericMaterialProperty.DisplacementMap) != null;

	public FBXMaterial(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Material;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.MaterialDefinition != null)
		{
			MultiLayer = base.Document.MaterialDefinition.MultiLayer;
			ShadingModel = base.Document.MaterialDefinition.ShadingModel;
		}
	}

	public void CreateLists(int size)
	{
		_properties = new Dictionary<string, object>(size + (base.Document.MaterialDefinition?._properties.Count ?? 0));
		if (base.Document.MaterialDefinition == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> property in base.Document.MaterialDefinition._properties)
		{
			_properties.Add(property.Key, property.Value);
		}
	}

	public void AddProperty(string propertyName, object propertyValue, bool isTexture)
	{
		if (propertyValue is ITexture texture && NormalMapPropertyNames.Contains(propertyName))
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
			if (IsStingRayMaterial)
			{
				return "base_color";
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return "base_color";
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return "base_color";
			}
			return "DiffuseColor";
		case GenericMaterialProperty.DiffuseMap:
			if (IsStingRayMaterial)
			{
				return FindStingRayProperty("color_map", "use_color_map");
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "base_color_map");
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "base_color_map");
			}
			return FindBestProperty(true, "DiffuseColor");
		case GenericMaterialProperty.SpecularColor:
			if (IsStingRayMaterial)
			{
				return null;
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "refl_color");
			}
			if (Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "Specular");
			}
			return "SpecularColor";
		case GenericMaterialProperty.SpecularMap:
			if (IsStingRayMaterial)
			{
				return null;
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "refl_color_map");
			}
			if (Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "specular_map");
			}
			return FindBestProperty(true, "SpecularColor");
		case GenericMaterialProperty.NormalMap:
			if (IsStingRayMaterial)
			{
				return FindStingRayProperty("normal_map", "use_normal_map");
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "bump_map");
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "norm_map");
			}
			return FindBestProperty(true, "NormalMap", "Bump");
		case GenericMaterialProperty.AlphaValue:
			if (IsStingRayMaterial)
			{
				return null;
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(false, "transparency", "trans_color");
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return null;
			}
			return FindBestProperty(false, "Opacity", "TransparencyFactor");
		case GenericMaterialProperty.OcclusionMap:
			if (IsStingRayMaterial)
			{
				return FindStingRayProperty("ao_map", "use_ao_map");
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return null;
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "ao_map");
			}
			return null;
		case GenericMaterialProperty.EmissionColor:
			if (IsStingRayMaterial)
			{
				return "emissive";
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return "emit_color";
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return "emit_color";
			}
			return FindBestProperty(false, "EmissiveColor");
		case GenericMaterialProperty.EmissionMap:
			if (IsStingRayMaterial)
			{
				return FindStingRayProperty("emissive_map", "use_emissive_map");
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "emit_color_map");
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "emit_color_map");
			}
			return FindBestProperty(true, "EmissiveColor");
		case GenericMaterialProperty.Metallic:
			if (IsStingRayMaterial)
			{
				return "metallic";
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return "metalness";
			}
			if (Is3DsMaxMetalRough)
			{
				return "metalness";
			}
			return null;
		case GenericMaterialProperty.MetallicMap:
			if (IsStingRayMaterial)
			{
				return FindStingRayProperty("metallic_map", "use_metallic_map");
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "metalness_map");
			}
			if (Is3DsMaxMetalRough)
			{
				return FindBestProperty(true, "metalness_map");
			}
			return FindBestProperty(true, "ReflectionFactor");
		case GenericMaterialProperty.Glossiness:
			if (IsStingRayMaterial)
			{
				return "roughness";
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return "roughness";
			}
			if (Is3DsMaxMetalRough)
			{
				return "roughness";
			}
			if (Is3DsMaxSpecGloss)
			{
				return "glossiness";
			}
			return null;
		case GenericMaterialProperty.ParallaxMap:
			if (IsStingRayMaterial)
			{
				return FindStingRayProperty("roughness_map", "use_roughness_map");
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "roughness_map");
			}
			if (Is3DsMaxMetalRough)
			{
				return FindBestProperty(true, "roughness_map");
			}
			if (Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "glossiness_map");
			}
			return FindBestProperty(true, "ShininessExponent", "Shininess");
		case GenericMaterialProperty.DisplacementMap:
			if (IsStingRayMaterial)
			{
				return null;
			}
			if (Is3DsMaxArnoldStandardSurfaceMaterial)
			{
				return FindBestProperty(true, "trans_color_map");
			}
			if (Is3DsMaxMetalRough || Is3DsMaxSpecGloss)
			{
				return FindBestProperty(true, "opacity_map");
			}
			return FindBestProperty(true, "TransparentColor");
		default:
			return null;
		}
	}

	private string FindStingRayProperty(string mapName, params string[] useName)
	{
		bool flag = false;
		foreach (string propertyName in useName)
		{
			if (GetIntValue(propertyName) > 0)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return null;
		}
		string text = "TEX_" + mapName + "Tex";
		if (_properties.ContainsKey(text))
		{
			return text;
		}
		return null;
	}

	private string FindBestProperty(bool isTexture, params string[] properties)
	{
		for (int i = 0; i < properties.Length; i++)
		{
			string text = properties[i];
			if (isTexture)
			{
				text += "Tex";
			}
			if (HasProperty(text))
			{
				return text;
			}
		}
		return null;
	}

	private float FindBestMultiplier(string baseProperty, params string[] properties)
	{
		if (HasProperty(baseProperty))
		{
			foreach (string propertyName in properties)
			{
				if (HasProperty(propertyName))
				{
					return GetFloatValue(propertyName);
				}
			}
		}
		return 1f;
	}

	public Color GetGenericColorValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null)
	{
		Color genericColorValue = GetGenericColorValue(genericMaterialProperty);
		if (genericMaterialProperty == GenericMaterialProperty.DiffuseColor)
		{
			if (IsStingRayMaterial && FindStingRayProperty("color_map", "use_color_map") != null)
			{
				return Color.white;
			}
			if (IsPhongMaterial)
			{
				genericColorValue = FindBestMultiplier("DiffuseColor", "DiffuseFactor") * genericColorValue;
				genericColorValue.a = 1f;
				return genericColorValue;
			}
		}
		if (genericMaterialProperty == GenericMaterialProperty.EmissionColor)
		{
			if (IsStingRayMaterial && FindStingRayProperty("emissive_map", "use_emissive_map") != null)
			{
				return Color.white;
			}
			if (IsPhongMaterial)
			{
				return GetFloatValue("EmissiveFactor") * genericColorValue;
			}
		}
		if (genericMaterialProperty == GenericMaterialProperty.SpecularColor && IsPhongMaterial)
		{
			return FindBestMultiplier("SpecularColor", "SpecularFactor") * genericColorValue;
		}
		return genericColorValue;
	}

	public float GetGenericFloatValueMultiplied(GenericMaterialProperty genericMaterialProperty, MaterialMapperContext materialMapperContext = null)
	{
		float genericFloatValue = GetGenericFloatValue(genericMaterialProperty);
		if (IsUnknownOrPhongMaterial && genericMaterialProperty == GenericMaterialProperty.AlphaValue)
		{
			switch (GetGenericPropertyName(genericMaterialProperty))
			{
			case "Opacity":
				return Mathf.Clamp01(genericFloatValue);
			case "TransparencyFactor":
				return 1f - Mathf.Clamp01(genericFloatValue);
			case "TransparentColor":
			{
				Color colorValue = GetColorValue("TransparentColor");
				return 1f - (colorValue.r + colorValue.g + colorValue.b) / 3f;
			}
			}
		}
		if (Is3DsMaxArnoldStandardSurfaceMaterial && genericMaterialProperty == GenericMaterialProperty.AlphaValue)
		{
			string genericPropertyName = GetGenericPropertyName(genericMaterialProperty);
			if (genericPropertyName == "transparency")
			{
				return 1f - Mathf.Clamp01(genericFloatValue);
			}
			if (genericPropertyName == "trans_color")
			{
				Color colorValue2 = GetColorValue("trans_color");
				return 1f - (colorValue2.r + colorValue2.g + colorValue2.b) / 3f;
			}
		}
		return genericFloatValue;
	}

	public float GetGenericFloatValue(GenericMaterialProperty materialProperty)
	{
		string genericPropertyName = GetGenericPropertyName(materialProperty);
		if (HasProperty(genericPropertyName))
		{
			return GetFloatValue(genericPropertyName);
		}
		if (materialProperty != GenericMaterialProperty.AlphaValue)
		{
			if (materialProperty != GenericMaterialProperty.Glossiness)
			{
				if ((uint)(materialProperty - 14) <= 1u)
				{
					goto IL_0037;
				}
			}
			else if (UsingRoughness)
			{
				goto IL_0037;
			}
			return 0f;
		}
		goto IL_0037;
		IL_0037:
		return 1f;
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
		if (materialProperty == GenericMaterialProperty.EmissionColor)
		{
			return Color.black;
		}
		return Color.white;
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
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			if (value is int)
			{
				return (int)value;
			}
			if (value is float num)
			{
				return (int)num;
			}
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

	public Vector2 GetVector2Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			if (value is Vector2)
			{
				return (Vector2)value;
			}
			if (value is Vector3 vector)
			{
				return vector;
			}
			if (value is Vector4 vector2)
			{
				return (Vector3)vector2;
			}
		}
		return Vector2.zero;
	}

	public Vector3 GetVector3Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			if (value is Vector3)
			{
				return (Vector3)value;
			}
			if (value is Vector2 vector)
			{
				return vector;
			}
			if (value is Vector4 vector2)
			{
				return vector2;
			}
		}
		return Vector3.zero;
	}

	public Vector4 GetVector4Value(string propertyName)
	{
		if (_properties.TryGetValueSafe(propertyName, out var value))
		{
			if (value is Vector4)
			{
				return (Vector4)value;
			}
			if (value is Vector3 vector)
			{
				return vector;
			}
			if (value is Vector2 vector2)
			{
				return vector2;
			}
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
		if (_properties == null || propertyName == null)
		{
			return false;
		}
		return _properties.ContainsKey(propertyName);
	}

	public bool PostProcessTexture(TextureLoadingContext textureLoadingContext)
	{
		switch (textureLoadingContext.TextureType)
		{
		case TextureType.Metalness:
		{
			Texture unityTexture2 = textureLoadingContext.UnityTexture;
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Specular, out var loadedTexture2);
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.GlossinessOrRoughness, out var loadedTexture3);
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Diffuse, out var loadedTexture4);
			Color genericColorValueMultiplied = GetGenericColorValueMultiplied(GenericMaterialProperty.DiffuseColor);
			Color genericColorValueMultiplied2 = GetGenericColorValueMultiplied(GenericMaterialProperty.SpecularColor);
			float floatValue = GetFloatValue("ShininessExponent");
			string genericPropertyName = GetGenericPropertyName(GenericMaterialProperty.Glossiness);
			float? defaultRoughness = (HasProperty(genericPropertyName) ? new float?(GetFloatValue(genericPropertyName)) : ((float?)null));
			string genericPropertyName2 = GetGenericPropertyName(GenericMaterialProperty.Metallic);
			float? defaultMetallic = (HasProperty(genericPropertyName2) ? new float?(GetFloatValue(genericPropertyName2)) : ((float?)null));
			TextureUtils.BuildMetallicTexture(textureLoadingContext, loadedTexture4, unityTexture2, loadedTexture2, loadedTexture3, genericColorValueMultiplied, genericColorValueMultiplied2, floatValue, defaultRoughness, defaultMetallic, UsingRoughness);
			TextureUtils.ApplyTexture2D(textureLoadingContext);
			return true;
		}
		case TextureType.Diffuse:
		{
			Texture unityTexture = textureLoadingContext.UnityTexture;
			textureLoadingContext.Context.TryGetMaterialTexture(textureLoadingContext.MaterialMapperContext.Material, TextureType.Transparency, out var loadedTexture);
			if (loadedTexture != null && unityTexture != loadedTexture)
			{
				TextureUtils.ApplyTransparency(textureLoadingContext, unityTexture, loadedTexture);
				TextureUtils.ApplyTexture2D(textureLoadingContext);
				return true;
			}
			return false;
		}
		default:
			return false;
		}
	}

	public bool ApplyOffsetAndScale(TextureLoadingContext textureLoadingContext)
	{
		bool result = false;
		if (HasProperty("uv_offset"))
		{
			Vector2 vector2Value = GetVector2Value("uv_offset");
			vector2Value.y = 0f - vector2Value.y;
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.Offset = vector2Value;
			result = true;
		}
		if (HasProperty("uv_scale"))
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.Tiling = GetVector2Value("uv_scale");
			result = true;
		}
		return result;
	}
}
