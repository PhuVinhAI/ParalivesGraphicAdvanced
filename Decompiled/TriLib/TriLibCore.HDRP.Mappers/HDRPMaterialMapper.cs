using System;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Mappers;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace TriLibCore.HDRP.Mappers;

[Serializable]
[CreateAssetMenu(menuName = "TriLib/Mappers/Material/HDRP Material Mapper", fileName = "HDRPMaterialMapper")]
public class HDRPMaterialMapper : MaterialMapper
{
	private bool _isCompatible;

	public override Material MaterialPreset => Resources.Load<Material>("Materials/HDRP/Standard/TriLibHDRP");

	public override Material CutoutMaterialPreset => Resources.Load<Material>("Materials/HDRP/Standard/TriLibHDRPAlphaCutout");

	public override Material TransparentMaterialPreset => Resources.Load<Material>("Materials/HDRP/Standard/TriLibHDRPAlpha");

	public override Material TransparentComposeMaterialPreset => Resources.Load<Material>("Materials/HDRP/Standard/TriLibHDRPAlpha");

	public override Material LoadingMaterial => Resources.Load<Material>("Materials/HDRP/TriLibHDRPLoading");

	public override bool IsCompatible(MaterialMapperContext materialMapperContext)
	{
		return _isCompatible;
	}

	private void Awake()
	{
		_isCompatible = TriLibSettings.GetBool("HDRPMaterialMapper");
	}

	public override void Map(MaterialMapperContext materialMapperContext)
	{
		materialMapperContext.VirtualMaterial = new HDRPVirtualMaterial();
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
		materialMapperContext.AddPostProcessingAction(BuildHDRPMask, materialMapperContext);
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
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_BaseColorMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.DiffuseMap);
	}

	private void CheckGlossinessValue(MaterialMapperContext materialMapperContext)
	{
		float genericFloatValueMultiplied = materialMapperContext.Material.GetGenericFloatValueMultiplied(GenericMaterialProperty.Glossiness, materialMapperContext);
		materialMapperContext.VirtualMaterial.SetProperty("_Smoothness", genericFloatValueMultiplied);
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
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_EmissiveColorMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.EmissionMap);
		if ((bool)textureLoadingContext.UnityTexture)
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_EMISSIVE_COLOR_MAP");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_EmissiveIntensity", 1f);
		}
		else
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_EMISSIVE_COLOR_MAP");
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
		textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_NormalMap", textureLoadingContext.UnityTexture, GenericMaterialProperty.NormalMap);
		if (textureLoadingContext.UnityTexture != null)
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_NORMALMAP");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.EnableKeyword("_NORMALMAP_TANGENT_SPACE");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.SetProperty("_NormalScale", 1f);
		}
		else
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_NORMALMAP");
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.DisableKeyword("_NORMALMAP_TANGENT_SPACE");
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
		((HDRPVirtualMaterial)textureLoadingContext.MaterialMapperContext.VirtualMaterial).OcclusionTexture = textureLoadingContext.UnityTexture;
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
		((HDRPVirtualMaterial)textureLoadingContext.MaterialMapperContext.VirtualMaterial).MetallicTexture = textureLoadingContext.UnityTexture;
	}

	private void CheckEmissionColor(MaterialMapperContext materialMapperContext)
	{
		Color genericColorValueMultiplied = materialMapperContext.Material.GetGenericColorValueMultiplied(GenericMaterialProperty.EmissionColor, materialMapperContext);
		materialMapperContext.VirtualMaterial.SetProperty("_EmissiveColor", materialMapperContext.Context.Options.LoadTexturesAsSRGB ? genericColorValueMultiplied.gamma : genericColorValueMultiplied);
		materialMapperContext.VirtualMaterial.SetProperty("_EmissiveColorLDR", materialMapperContext.Context.Options.LoadTexturesAsSRGB ? genericColorValueMultiplied.gamma : genericColorValueMultiplied);
		if (genericColorValueMultiplied != Color.black)
		{
			materialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
			materialMapperContext.VirtualMaterial.SetProperty("_EmissiveIntensity", 1f);
		}
		else
		{
			materialMapperContext.VirtualMaterial.GlobalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
		}
	}

	private void CheckDiffuseColor(MaterialMapperContext materialMapperContext)
	{
		Color genericColorValueMultiplied = materialMapperContext.Material.GetGenericColorValueMultiplied(GenericMaterialProperty.DiffuseColor, materialMapperContext);
		genericColorValueMultiplied.a *= materialMapperContext.Material.GetGenericFloatValueMultiplied(GenericMaterialProperty.AlphaValue);
		materialMapperContext.VirtualMaterial.HasAlpha |= genericColorValueMultiplied.a < 1f;
		materialMapperContext.VirtualMaterial.SetProperty("_BaseColor", materialMapperContext.Context.Options.LoadTexturesAsSRGB ? genericColorValueMultiplied.gamma : genericColorValueMultiplied);
		materialMapperContext.VirtualMaterial.SetProperty("_Color", materialMapperContext.Context.Options.LoadTexturesAsSRGB ? genericColorValueMultiplied.gamma : genericColorValueMultiplied);
	}

	private void BuildHDRPMask(MaterialMapperContext materialMapperContext)
	{
		if (materialMapperContext.UnityMaterial == null)
		{
			return;
		}
		HDRPVirtualMaterial hDRPVirtualMaterial = (HDRPVirtualMaterial)materialMapperContext.VirtualMaterial;
		Texture texture = hDRPVirtualMaterial.MetallicTexture ?? hDRPVirtualMaterial.OcclusionTexture ?? hDRPVirtualMaterial.DetailMaskTexture;
		if (texture == null)
		{
			if (materialMapperContext.Context.Options.UseMaterialKeywords)
			{
				materialMapperContext.UnityMaterial.DisableKeyword("_MASKMAP");
			}
			return;
		}
		GraphicsFormat format = GraphicsFormat.R8G8B8A8_UNorm;
		RenderTexture renderTexture = new RenderTexture(texture.width, texture.height, 0, format);
		renderTexture.name = (string.IsNullOrWhiteSpace(texture.name) ? "Unnamed" : texture.name) + "_Mask";
		renderTexture.useMipMap = false;
		renderTexture.autoGenerateMips = false;
		Material material = new Material(Shader.Find("Hidden/TriLib/BuildHDRPMask"));
		if (hDRPVirtualMaterial.MetallicTexture != null)
		{
			material.SetTexture("_MetallicTex", hDRPVirtualMaterial.MetallicTexture);
		}
		if (hDRPVirtualMaterial.OcclusionTexture != null)
		{
			material.SetTexture("_OcclusionTex", hDRPVirtualMaterial.OcclusionTexture);
		}
		if (hDRPVirtualMaterial.DetailMaskTexture != null)
		{
			material.SetTexture("_DetailMaskTex", hDRPVirtualMaterial.DetailMaskTexture);
		}
		Graphics.Blit(null, renderTexture, material);
		if (renderTexture.useMipMap)
		{
			renderTexture.GenerateMips();
		}
		if (materialMapperContext.Context.Options.UseMaterialKeywords)
		{
			materialMapperContext.UnityMaterial.EnableKeyword("_MASKMAP");
		}
		materialMapperContext.UnityMaterial.SetTexture("_MaskMap", renderTexture);
		materialMapperContext.VirtualMaterial.TextureProperties.Add("_MaskMap", renderTexture);
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(material);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(material);
		}
	}

	public override string GetDiffuseTextureName(MaterialMapperContext materialMapperContext)
	{
		return "_BaseColorMap";
	}

	public override string GetGlossinessOrRoughnessTextureName(MaterialMapperContext materialMapperContext)
	{
		return "_MetallicGlossMap";
	}

	public override string GetDiffuseColorName(MaterialMapperContext materialMapperContext)
	{
		return "_BaseColor";
	}

	public override string GetEmissionColorName(MaterialMapperContext materialMapperContext)
	{
		return "_EmissionColor";
	}

	public override string GetGlossinessOrRoughnessName(MaterialMapperContext materialMapperContext)
	{
		return "_Smoothness";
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
