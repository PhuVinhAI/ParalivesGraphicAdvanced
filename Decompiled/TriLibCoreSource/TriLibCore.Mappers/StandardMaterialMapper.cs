using System;
using TriLibCore.General;
using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore.Mappers;

[Serializable]
[CreateAssetMenu(menuName = "TriLib/Mappers/Material/Standard Material Mapper", fileName = "StandardMaterialMapper")]
public class StandardMaterialMapper : MaterialMapper
{
	private bool _isCompatible;

	public override Material MaterialPreset => Resources.Load<Material>("Materials/Standard/Standard/TriLibStandard");

	public override Material CutoutMaterialPreset => Resources.Load<Material>("Materials/Standard/Standard/TriLibStandardAlphaCutout");

	public override Material TransparentComposeMaterialPreset => Resources.Load<Material>("Materials/Standard/Standard/TriLibStandardAlphaCompose");

	public override Material TransparentMaterialPreset => Resources.Load<Material>("Materials/Standard/Standard/TriLibStandardAlpha");

	public override Material LoadingMaterial => Resources.Load<Material>("Materials/Standard/TriLibStandardLoading");

	public override bool IsCompatible(MaterialMapperContext materialMapperContext)
	{
		return _isCompatible;
	}

	private void Awake()
	{
		_isCompatible = TriLibSettings.GetBool("StandardMaterialMapper");
	}

	public override void Map(MaterialMapperContext materialMapperContext)
	{
		materialMapperContext.VirtualMaterial = new VirtualMaterial();
		CheckTransparencyMapTexture(materialMapperContext);
		CheckSpecularMapTexture(materialMapperContext);
		CheckDiffuseMapTexture(materialMapperContext);
		CheckDiffuseColor(materialMapperContext);
		CheckNormalMapTexture(materialMapperContext);
		CheckEmissionMapTexture(materialMapperContext);
		CheckEmissionColor(materialMapperContext);
		CheckOcclusionMapTexture(materialMapperContext);
		CheckGlossinessMapTexture(materialMapperContext);
		CheckGlossinessValue(materialMapperContext);
		CheckMetallicGlossMapTexture(materialMapperContext);
		CheckMetallicValue(materialMapperContext);
		materialMapperContext.AddPostProcessingAction(base.BuildMaterial, materialMapperContext);
	}

	private void CheckDiffuseMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.DiffuseMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.Diffuse, textureValue, MaterialMapper.CheckTextureOffsetAndScaling, ApplyDiffuseMapTexture);
	}

	private void ApplyDiffuseMapTexture(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.Context.AddUsedTexture(textureLoadingContext.UnityTexture);
		}
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_MainTex", textureLoadingContext.UnityTexture, GenericMaterialProperty.DiffuseMap);
	}

	private void CheckGlossinessValue(MaterialMapperContext materialMapperContext)
	{
		float genericFloatValueMultiplied = materialMapperContext.Material.GetGenericFloatValueMultiplied(GenericMaterialProperty.Glossiness, materialMapperContext);
		materialMapperContext.VirtualMaterial.SetProperty("_Glossiness", genericFloatValueMultiplied);
		materialMapperContext.VirtualMaterial.SetProperty("_GlossMapScale", genericFloatValueMultiplied);
	}

	private void CheckMetallicValue(MaterialMapperContext materialMapperContext)
	{
		float genericFloatValueMultiplied = materialMapperContext.Material.GetGenericFloatValueMultiplied(GenericMaterialProperty.Metallic, materialMapperContext);
		materialMapperContext.VirtualMaterial.SetProperty("_Metallic", genericFloatValueMultiplied);
	}

	private void CheckEmissionMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.EmissionMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.Emission, textureValue, MaterialMapper.CheckTextureOffsetAndScaling, ApplyEmissionMapTexture);
	}

	private void ApplyEmissionMapTexture(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.Context.AddUsedTexture(textureLoadingContext.UnityTexture);
		}
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_EmissionMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.EmissionMap);
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_EMISSION");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
		}
		else
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_EMISSION");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
		}
	}

	private void CheckNormalMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.NormalMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.NormalMap, textureValue, MaterialMapper.CheckTextureOffsetAndScaling, ApplyNormalMapTexture);
	}

	private void ApplyNormalMapTexture(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.Context.AddUsedTexture(textureLoadingContext.UnityTexture);
		}
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_BumpMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.NormalMap);
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_NORMALMAP");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_NormalScale", 1f);
		}
		else
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_NORMALMAP");
		}
	}

	private void CheckTransparencyMapTexture(MaterialMapperContext materialMapperContext)
	{
		materialMapperContext.VirtualMaterial.HasAlpha |= materialMapperContext.Material.UsesAlpha;
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.DisplacementMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.Transparency, textureValue, MaterialMapper.CheckTextureOffsetAndScaling);
	}

	private void CheckSpecularMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.SpecularMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.Specular, textureValue, MaterialMapper.CheckTextureOffsetAndScaling);
	}

	private void CheckOcclusionMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.OcclusionMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.Occlusion, textureValue, MaterialMapper.CheckTextureOffsetAndScaling, ApplyOcclusionMapTexture);
	}

	private void ApplyOcclusionMapTexture(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.Texture != null)
		{
			textureLoadingContext.Context.AddUsedTexture(textureLoadingContext.UnityTexture);
		}
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_OcclusionMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.OcclusionMap);
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_OCCLUSIONMAP");
		}
		else
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_OCCLUSIONMAP");
		}
	}

	private void CheckGlossinessMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.ParallaxMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.GlossinessOrRoughness, textureValue, MaterialMapper.CheckTextureOffsetAndScaling);
	}

	private void CheckMetallicGlossMapTexture(MaterialMapperContext materialMapperContext)
	{
		string genericPropertyName = materialMapperContext.Material.GetGenericPropertyName(GenericMaterialProperty.MetallicMap);
		ITexture textureValue = materialMapperContext.Material.GetTextureValue(genericPropertyName);
		LoadTextureWithCallbacks(materialMapperContext, TextureType.Metalness, textureValue, MaterialMapper.CheckTextureOffsetAndScaling, ApplyMetallicGlossMapTexture);
	}

	private void ApplyMetallicGlossMapTexture(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.Context.AddUsedTexture(textureLoadingContext.UnityTexture);
		}
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_MetallicGlossMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.MetallicMap);
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_METALLICGLOSSMAP");
		}
		else
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_METALLICGLOSSMAP");
		}
	}

	private void CheckEmissionColor(MaterialMapperContext materialMapperContext)
	{
		Color genericColorValueMultiplied = materialMapperContext.Material.GetGenericColorValueMultiplied(GenericMaterialProperty.EmissionColor, materialMapperContext);
		materialMapperContext.VirtualMaterial.SetProperty("_EmissionColor", materialMapperContext.Context.Options.LoadTexturesAsSRGB ? genericColorValueMultiplied.gamma : genericColorValueMultiplied);
		if (genericColorValueMultiplied != Color.black)
		{
			materialMapperContext.VirtualMaterial.EnableKeyword("_EMISSION");
			materialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
			materialMapperContext.VirtualMaterial.SetProperty("_EmissiveIntensity", 1f);
		}
		else
		{
			materialMapperContext.VirtualMaterial.DisableKeyword("_EMISSION");
			materialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
		}
	}

	private void CheckDiffuseColor(MaterialMapperContext materialMapperContext)
	{
		Color genericColorValueMultiplied = materialMapperContext.Material.GetGenericColorValueMultiplied(GenericMaterialProperty.DiffuseColor, materialMapperContext);
		genericColorValueMultiplied.a *= materialMapperContext.Material.GetGenericFloatValueMultiplied(GenericMaterialProperty.AlphaValue);
		materialMapperContext.VirtualMaterial.HasAlpha |= genericColorValueMultiplied.a < 1f;
		materialMapperContext.VirtualMaterial.SetProperty("_Color", materialMapperContext.Context.Options.LoadTexturesAsSRGB ? genericColorValueMultiplied.gamma : genericColorValueMultiplied);
	}

	public override string GetDiffuseTextureName(MaterialMapperContext materialMapperContext)
	{
		return "_MainTex";
	}

	public override string GetGlossinessOrRoughnessTextureName(MaterialMapperContext materialMapperContext)
	{
		return "_MetallicGlossMap";
	}

	public override string GetDiffuseColorName(MaterialMapperContext materialMapperContext)
	{
		return "_Color";
	}

	public override string GetEmissionColorName(MaterialMapperContext materialMapperContext)
	{
		return "_EmissionColor";
	}

	public override string GetGlossinessOrRoughnessName(MaterialMapperContext materialMapperContext)
	{
		return "_GlossMapScale";
	}

	public override string GetMetallicName(MaterialMapperContext materialMapperContext)
	{
		return "_Metallic";
	}

	public override string GetMetallicTextureName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}
}
