using System.Reflection;
using Setting;
using Unity.Mathematics;
using UnityEngine;

public static class MaterialCreationUtils
{
	public static CodeProfiler MaterialProfiler;

	public static Material GetReferenceMaterial(ShaderType shaderType, ZoneDefinition zoneDefinition = ZoneDefinition.None, ShaderLightingMethod shaderLightingMethod = ShaderLightingMethod.Lit, bool isRenderOnTop = false, bool isTransparent = false, bool isFloor = false, bool isWall = false, bool hasPattern = false)
	{
		MaterialProfiler?.Start("GetReferenceMaterial", "GetReferenceMaterial", 12, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		Material value = null;
		MaterialReferences.MaterialDefinition key = new MaterialReferences.MaterialDefinition(shaderType, zoneDefinition, shaderLightingMethod, isRenderOnTop, isTransparent, isFloor, isWall, hasPattern);
		if (!MaterialReferences.Instance.MaterialDictionary.TryGetValue(key, out value) || value == null)
		{
			Debug.LogWarning("Material builder got given parameters that don't match any shaders - ShaderType:" + shaderType.ToString() + " ZoneDefinition:" + zoneDefinition.ToString() + " LightingMethod:" + shaderLightingMethod.ToString() + " RenderOnTop:" + isRenderOnTop + " Transparent:" + isTransparent + " IsFloor:" + isFloor + " IsWall " + isWall + " HasPattern:" + hasPattern);
			key = new MaterialReferences.MaterialDefinition();
			MaterialReferences.Instance.MaterialDictionary.TryGetValue(key, out value);
			MaterialProfiler?.StopOneLevel();
			return value;
		}
		MaterialProfiler?.StopOneLevel();
		return value;
	}

	public static void ApplyShaderParameters(ref Material material, ShaderParameters shaderParameters)
	{
		MaterialProfiler?.Start("ApplyShaderParameters", "ApplyShaderParameters", 40, "C:\\Users\\poik0\\Documents\\paralives\\paralives\\Assets\\Scripts\\MaterialCreationUtils.cs");
		FieldInfo[] fields = typeof(ShaderParameters).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!material.HasProperty(fieldInfo.Name))
			{
				continue;
			}
			if (fieldInfo.FieldType == typeof(Color) && fieldInfo.Name == "_EmissionColor")
			{
				float num = Mathf.Pow(2f, shaderParameters.EmissionColorIntensity);
				material.SetColor(fieldInfo.Name, (Color)fieldInfo.GetValue(shaderParameters) * num);
			}
			else if (fieldInfo.FieldType == typeof(Color))
			{
				material.SetColor(fieldInfo.Name, (Color)fieldInfo.GetValue(shaderParameters));
			}
			else if (fieldInfo.FieldType == typeof(float))
			{
				material.SetFloat(fieldInfo.Name, (float)fieldInfo.GetValue(shaderParameters));
			}
			else if (fieldInfo.FieldType == typeof(float2))
			{
				material.SetVector(fieldInfo.Name, (Vector2)(float2)fieldInfo.GetValue(shaderParameters));
			}
			else if (fieldInfo.FieldType == typeof(float3))
			{
				material.SetVector(fieldInfo.Name, (Vector3)(float3)fieldInfo.GetValue(shaderParameters));
			}
			else if (fieldInfo.FieldType == typeof(float4))
			{
				material.SetVector(fieldInfo.Name, (float4)fieldInfo.GetValue(shaderParameters));
			}
			else if (fieldInfo.FieldType == typeof(bool))
			{
				material.SetInt(fieldInfo.Name, ((bool)fieldInfo.GetValue(shaderParameters)) ? 1 : 0);
			}
			else if (fieldInfo.FieldType == typeof(int))
			{
				material.SetInt(fieldInfo.Name, (int)fieldInfo.GetValue(shaderParameters));
			}
			else
			{
				if (!(fieldInfo.FieldType == typeof(ulong)))
				{
					continue;
				}
				ulong assetGuid = (ulong)fieldInfo.GetValue(shaderParameters);
				foreach (CustomAttributeData customAttribute in fieldInfo.CustomAttributes)
				{
					if (!(customAttribute.AttributeType != typeof(AssetInspectorAttribute)) && (AssetType)customAttribute.ConstructorArguments[0].Value == AssetType.Texture)
					{
						material.SetTexture(fieldInfo.Name, AssetManager.Instance.GetTexture(assetGuid));
					}
				}
			}
		}
		MaterialProfiler?.StopOneLevel();
	}
}
