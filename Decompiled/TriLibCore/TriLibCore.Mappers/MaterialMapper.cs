using System;
using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Mappers;

public abstract class MaterialMapper : ScriptableObject
{
	private static readonly List<string> _registeredMappers = new List<string> { "HDRPMaterialMapper", "UniversalRPMaterialMapper", "StandardMaterialMapper" };

	private static readonly List<string> _registeredMapperNamespaces = new List<string> { "TriLibCore.HDRP.Mappers", "TriLibCore.URP.Mappers", "TriLibCore.Mappers" };

	public static Action<TextureLoadingContext> CreateTextureCallback;

	public static Action<TextureLoadingContext> LoadTextureCallback;

	public static Action<TextureLoadingContext> PostProcessTextureCallback;

	public bool ForceStandardMaterial;

	public int CheckingOrder;

	public static List<string> RegisteredMappers => _registeredMappers;

	public static List<string> RegisteredMapperNamespaces => _registeredMapperNamespaces;

	public virtual Material MaterialPreset { get; }

	public virtual Material CutoutMaterialPreset { get; }

	public virtual Material TransparentMaterialPreset { get; }

	public virtual Material TransparentComposeMaterialPreset { get; }

	[Obsolete("Specular setup is not supported anymore.")]
	public virtual Material SpecularMaterialPreset { get; }

	[Obsolete("Specular setup is not supported anymore.")]
	public virtual Material SpecularCutoutMaterialPreset { get; }

	[Obsolete("Specular setup is not supported anymore.")]
	public virtual Material SpecularTransparentMaterialPreset { get; }

	[Obsolete("Specular setup is not supported anymore.")]
	public virtual Material SpecularTransparentComposeMaterialPreset { get; }

	[Obsolete("Autodesk Interactive setup is not supported anymore.")]
	public virtual Material AutodeskMaterialPreset { get; }

	[Obsolete("Autodesk Interactive setup is not supported anymore.")]
	public virtual Material AutodeskCutoutMaterialPreset { get; }

	[Obsolete("Autodesk Interactive setup is not supported anymore.")]
	public virtual Material AutodeskTransparentMaterialPreset { get; }

	[Obsolete("Autodesk Interactive setup is not supported anymore.")]
	public virtual Material AutodeskTransparentComposeMaterialPreset { get; }

	public virtual Material LoadingMaterial => null;

	public virtual bool IsCompatible(MaterialMapperContext materialMapperContext)
	{
		return false;
	}

	public virtual void Map(MaterialMapperContext materialMapperContext)
	{
	}

	[Obsolete("Please use the LoadTextureWithCallbacks method.")]
	protected virtual Texture LoadTexture(MaterialMapperContext materialMapperContext, TextureType textureType, ITexture texture, out bool textureLoaded)
	{
		TextureLoadingContext textureLoadingContext = new TextureLoadingContext
		{
			TextureType = textureType,
			Texture = texture,
			MaterialMapperContext = materialMapperContext,
			Context = materialMapperContext.Context
		};
		if (materialMapperContext.Context.TryGetTexture(ref textureLoadingContext) && !textureLoadingContext.TextureLoaded)
		{
			LoadTextureCallback(textureLoadingContext);
		}
		Dispatcher.InvokeAsyncAndWait(PostProcessTextureCallback, textureLoadingContext);
		textureLoaded = textureLoadingContext.TextureLoaded;
		return textureLoadingContext.UnityTexture;
	}

	protected void LoadTextureWithCallbacks(MaterialMapperContext materialMapperContext, TextureType textureType, ITexture texture, params Action<TextureLoadingContext>[] onTextureProcessed)
	{
		TextureLoadingContext textureLoadingContext = new TextureLoadingContext
		{
			TextureType = textureType,
			Texture = texture,
			MaterialMapperContext = materialMapperContext,
			Context = materialMapperContext.Context
		};
		if (materialMapperContext.Context.TryGetTexture(ref textureLoadingContext) && !textureLoadingContext.TextureLoaded)
		{
			LoadTextureCallback(textureLoadingContext);
		}
		materialMapperContext.AddPostProcessingAction(PostProcessTextureCallback, textureLoadingContext);
		if (onTextureProcessed != null)
		{
			foreach (Action<TextureLoadingContext> action in onTextureProcessed)
			{
				materialMapperContext.AddPostProcessingAction(action, textureLoadingContext);
			}
		}
	}

	private Material InstantiateSuitableMaterial(MaterialMapperContext materialMapperContext)
	{
		if (!materialMapperContext.Context.LoadedMaterials.TryGetValue(materialMapperContext.Material, out var value))
		{
			Material material = ((materialMapperContext.Context.Options.AlphaMaterialMode == AlphaMaterialMode.None || !materialMapperContext.VirtualMaterial.HasAlpha || ForceStandardMaterial) ? MaterialPreset : ((materialMapperContext.Context.Options.AlphaMaterialMode != AlphaMaterialMode.Transparent) ? CutoutMaterialPreset : TransparentMaterialPreset));
			if (material == null)
			{
				material = new Material(Shader.Find("Standard"));
				if (materialMapperContext.Context.Options.ShowLoadingWarnings)
				{
					Debug.LogError("TriLib was unable to find a suitable material.");
				}
			}
			value = UnityEngine.Object.Instantiate(material);
			ApplyMaterialProperties(materialMapperContext, value);
			materialMapperContext.Context.LoadedMaterials.Add(materialMapperContext.Material, value);
			materialMapperContext.Context.Allocations.Add(value);
		}
		return value;
	}

	private Material InstantiateSuitableSecondPassMaterial(MaterialMapperContext materialMapperContext)
	{
		if (!materialMapperContext.Context.GeneratedMaterials.TryGetValue(materialMapperContext.Material, out var value))
		{
			Material material = TransparentComposeMaterialPreset;
			if (material == null)
			{
				material = MaterialPreset;
			}
			if (material == null)
			{
				material = new Material(Shader.Find("Standard"));
				if (materialMapperContext.Context.Options.ShowLoadingWarnings)
				{
					Debug.LogError("TriLib was unable to find a suitable material.");
				}
			}
			value = UnityEngine.Object.Instantiate(material);
			ApplyMaterialProperties(materialMapperContext, value);
			value.name += "_alpha";
			materialMapperContext.Context.GeneratedMaterials.Add(materialMapperContext.Material, value);
			materialMapperContext.Context.Allocations.Add(value);
		}
		return value;
	}

	private static void ApplyMaterialProperties(MaterialMapperContext materialMapperContext, Material finalMaterial)
	{
		finalMaterial.name = materialMapperContext.Material.Name;
		foreach (KeyValuePair<string, float> floatProperty in materialMapperContext.VirtualMaterial.FloatProperties)
		{
			finalMaterial.SetFloat(floatProperty.Key, floatProperty.Value);
		}
		foreach (KeyValuePair<string, Vector3> vectorProperty in materialMapperContext.VirtualMaterial.VectorProperties)
		{
			finalMaterial.SetVector(vectorProperty.Key, vectorProperty.Value);
		}
		foreach (KeyValuePair<string, Color> colorProperty in materialMapperContext.VirtualMaterial.ColorProperties)
		{
			finalMaterial.SetVector(colorProperty.Key, colorProperty.Value);
		}
		foreach (KeyValuePair<string, Texture> textureProperty in materialMapperContext.VirtualMaterial.TextureProperties)
		{
			if (materialMapperContext.Context.Options.SetUnusedTexturePropertiesToNull || !(textureProperty.Value == null))
			{
				finalMaterial.SetTexture(textureProperty.Key, textureProperty.Value);
			}
		}
		if (!materialMapperContext.Context.Options.UseMaterialKeywords)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> keyword in materialMapperContext.VirtualMaterial.Keywords)
		{
			if (keyword.Value)
			{
				finalMaterial.EnableKeyword(keyword.Key);
			}
			else
			{
				finalMaterial.DisableKeyword(keyword.Key);
			}
		}
		finalMaterial.globalIlluminationFlags = materialMapperContext.VirtualMaterial.GlobalIlluminationFlags;
	}

	public void ApplyMaterialToRenderer(MaterialRendererContext materialRendererContext)
	{
		MaterialMapperContext materialMapperContext = materialRendererContext.MaterialMapperContext;
		Material[] sharedMaterials = materialRendererContext.Renderer.sharedMaterials;
		sharedMaterials[materialRendererContext.GeometryIndex] = materialMapperContext.UnityMaterial;
		materialRendererContext.Renderer.sharedMaterials = sharedMaterials;
		if (materialMapperContext.Context.Options.AlphaMaterialMode != AlphaMaterialMode.CutoutAndTransparent || !materialMapperContext.VirtualMaterial.HasAlpha || ForceStandardMaterial)
		{
			return;
		}
		MeshFilter componentInChildren = materialRendererContext.Renderer.GetComponentInChildren<MeshFilter>();
		SkinnedMeshRenderer componentInChildren2 = materialRendererContext.Renderer.GetComponentInChildren<SkinnedMeshRenderer>();
		Mesh mesh = ((componentInChildren != null) ? componentInChildren.sharedMesh : componentInChildren2?.sharedMesh);
		if (mesh != null)
		{
			List<Material> list = new List<Material>();
			materialRendererContext.Renderer.GetSharedMaterials(list);
			int[] triangles = mesh.GetTriangles(materialRendererContext.GeometryIndex);
			Material material = InstantiateSuitableSecondPassMaterial(materialMapperContext);
			if (!(material == null))
			{
				materialMapperContext.AlphaMaterial = material;
				mesh.subMeshCount++;
				mesh.SetTriangles(triangles, mesh.subMeshCount - 1);
				list.Add(material);
				materialRendererContext.Renderer.materials = list.ToArray();
			}
		}
	}

	protected void BuildMaterial(MaterialMapperContext materialMapperContext)
	{
		if (materialMapperContext.VirtualMaterial != null)
		{
			string diffuseColorName = GetDiffuseColorName(materialMapperContext);
			if (materialMapperContext.VirtualMaterial.GenericPropertyIsSetAndValid(GenericMaterialProperty.DiffuseColor) && diffuseColorName != null)
			{
				materialMapperContext.VirtualMaterial.SetProperty(diffuseColorName, Color.white);
			}
			string emissionColorName = GetEmissionColorName(materialMapperContext);
			if (materialMapperContext.VirtualMaterial.GenericPropertyIsSetAndValid(GenericMaterialProperty.EmissionColor) && emissionColorName != null)
			{
				materialMapperContext.VirtualMaterial.SetProperty(emissionColorName, Color.white);
			}
			string glossinessOrRoughnessName = GetGlossinessOrRoughnessName(materialMapperContext);
			if (materialMapperContext.VirtualMaterial.GenericPropertyIsSetAndValid(GenericMaterialProperty.Glossiness) && glossinessOrRoughnessName != null)
			{
				materialMapperContext.VirtualMaterial.SetProperty(glossinessOrRoughnessName, 1f);
			}
			string metallicName = GetMetallicName(materialMapperContext);
			if (materialMapperContext.VirtualMaterial.GenericPropertyIsSetAndValid(GenericMaterialProperty.Metallic) && metallicName != null)
			{
				materialMapperContext.VirtualMaterial.SetProperty(metallicName, 1f);
			}
			materialMapperContext.UnityMaterial = InstantiateSuitableMaterial(materialMapperContext);
			materialMapperContext.UnityMaterial.SetTextureOffset(GetDiffuseTextureName(materialMapperContext), materialMapperContext.VirtualMaterial.Offset);
			materialMapperContext.UnityMaterial.SetTextureScale(GetDiffuseTextureName(materialMapperContext), materialMapperContext.VirtualMaterial.Tiling);
		}
	}

	protected static void CheckTextureOffsetAndScaling(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.TextureLoaded && textureLoadingContext.Texture != null && textureLoadingContext.MaterialMapperContext.Context.Options.ApplyTexturesOffsetAndScaling && !textureLoadingContext.MaterialMapperContext.Material.ApplyOffsetAndScale(textureLoadingContext))
		{
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.Tiling = textureLoadingContext.Texture.Tiling;
			textureLoadingContext.MaterialMapperContext.VirtualMaterial.Offset = textureLoadingContext.Texture.Offset;
		}
	}

	[Obsolete("Please use the new method (with a single parameter).")]
	protected static void CheckTextureOffsetAndScaling(MaterialMapperContext materialMapperContext, ITexture texture, bool textureLoaded)
	{
		if (textureLoaded && texture != null && materialMapperContext.Context.Options.ApplyTexturesOffsetAndScaling)
		{
			materialMapperContext.VirtualMaterial.Tiling = texture.Tiling;
			materialMapperContext.VirtualMaterial.Offset = texture.Offset;
		}
	}

	public virtual string GetDiffuseTextureName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}

	public virtual string GetDiffuseColorName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}

	public virtual string GetEmissionColorName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}

	public virtual string GetGlossinessOrRoughnessName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}

	public virtual string GetMetallicName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}

	public virtual string GetGlossinessOrRoughnessTextureName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}

	public virtual string GetMetallicTextureName(MaterialMapperContext materialMapperContext)
	{
		return null;
	}
}
