using TriLibCore.Extensions;
using TriLibCore.General;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace TriLibCore.Utils;

public static class TextureUtils
{
	private static bool IsPOT(int value)
	{
		return Mathf.CeilToInt(Mathf.Log(value, 2f)) == Mathf.FloorToInt(Mathf.Log(value, 2f));
	}

	private static bool IsPOT(TextureLoadingContext textureLoadingContext)
	{
		if (textureLoadingContext.Width == 0 || textureLoadingContext.Height == 0)
		{
			return false;
		}
		if (IsPOT(textureLoadingContext.Width))
		{
			return IsPOT(textureLoadingContext.Height);
		}
		return false;
	}

	public static int GetNextPOT(int value)
	{
		if (value < 2)
		{
			return 1;
		}
		return (int)Mathf.Pow(2f, (int)Mathf.Log(value - 1, 2f) + 1);
	}

	private static GraphicsFormat GetTextureFormat(UnityEngine.TextureFormat textureFormat, bool sRGB)
	{
		return SystemInfo.GetCompatibleFormat(GraphicsFormatUtility.GetGraphicsFormat(textureFormat, sRGB), FormatUsage.Sample);
	}

	private static TextureCreationFlags GetTextureCreationFlags(TextureLoadingContext textureLoadingContext, bool forceMipMap = false)
	{
		TextureCreationFlags textureCreationFlags = TextureCreationFlags.None;
		if (textureLoadingContext.Context.Options.GenerateMipmaps && (textureLoadingContext.Context.Options.TextureCompressionQuality == TextureCompressionQuality.NoCompression || (!textureLoadingContext.Context.Options.ForcePowerOfTwoTextures && IsPOT(textureLoadingContext)) || forceMipMap))
		{
			textureCreationFlags |= TextureCreationFlags.MipChain;
		}
		return textureCreationFlags;
	}

	private static RenderTextureFormat GetRenderTextureFormat(UnityEngine.TextureFormat textureFormat, bool sRGB)
	{
		return GraphicsFormatUtility.GetRenderTextureFormat(GraphicsFormatUtility.GetGraphicsFormat(textureFormat, sRGB));
	}

	public static void CreateTexture2D(TextureLoadingContext textureLoadingContext)
	{
		GraphicsFormat textureFormat = GetTextureFormat((textureLoadingContext.CreationBytesPerPixel == 8) ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Texture.TextureFormat != TriLibCore.General.TextureFormat.UNorm && textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
		TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
		if (textureLoadingContext.Context.Options.ShowLoadingWarnings)
		{
			Debug.Log($"Creating texture with {textureLoadingContext.Width}x{textureLoadingContext.Height} ({textureFormat}). Flags: {textureCreationFlags}");
		}
		Texture2D texture2D = new Texture2D(textureLoadingContext.Width, textureLoadingContext.Height, textureFormat, textureCreationFlags);
		texture2D.wrapModeU = textureLoadingContext.Texture.WrapModeU;
		texture2D.wrapModeV = textureLoadingContext.Texture.WrapModeV;
		textureLoadingContext.Context.Allocations.Add(texture2D);
		Texture originalUnityTexture = (textureLoadingContext.UnityTexture = texture2D);
		textureLoadingContext.OriginalUnityTexture = originalUnityTexture;
		Texture originalUnityTexture2 = textureLoadingContext.OriginalUnityTexture;
		string name = (textureLoadingContext.UnityTexture.name = textureLoadingContext.Texture.Name);
		originalUnityTexture2.name = name;
		if (textureLoadingContext.CreationBytesPerPixel == 8)
		{
			textureLoadingContext.Data16 = ((Texture2D)textureLoadingContext.UnityTexture).GetRawTextureData<ushort>();
		}
		else
		{
			textureLoadingContext.Data = ((Texture2D)textureLoadingContext.UnityTexture).GetRawTextureData<byte>();
		}
		textureLoadingContext.TextureCreated = true;
	}

	public static void LoadTexture2D(TextureLoadingContext textureLoadingContext)
	{
		GraphicsFormat textureFormat = GetTextureFormat((textureLoadingContext.Context.Options.TextureCompressionQuality != TextureCompressionQuality.NoCompression) ? UnityEngine.TextureFormat.DXT5 : (textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32), textureLoadingContext.Texture.TextureFormat != TriLibCore.General.TextureFormat.UNorm && textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
		TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
		Texture2D texture2D = new Texture2D(textureLoadingContext.Width, textureLoadingContext.Height, textureFormat, textureCreationFlags);
		if (texture2D.LoadImage((textureLoadingContext.Stream != null) ? textureLoadingContext.Stream.ReadBytes() : ((textureLoadingContext.Texture.ResolvedFilename != null) ? FileUtils.LoadFileData(textureLoadingContext.Texture.ResolvedFilename) : textureLoadingContext.Texture.Data), markNonReadable: false))
		{
			texture2D.wrapModeU = textureLoadingContext.Texture.WrapModeU;
			texture2D.wrapModeV = textureLoadingContext.Texture.WrapModeV;
			texture2D.name = textureLoadingContext.Texture.Name;
			textureLoadingContext.Width = texture2D.width;
			textureLoadingContext.Height = texture2D.height;
			textureLoadingContext.Context.Allocations.Add(texture2D);
			Texture unityTexture = (textureLoadingContext.OriginalUnityTexture = texture2D);
			textureLoadingContext.UnityTexture = unityTexture;
			textureLoadingContext.TextureLoaded = true;
			textureLoadingContext.TextureCreated = true;
		}
		else if (Application.isPlaying)
		{
			Object.Destroy(texture2D);
		}
		else
		{
			Object.DestroyImmediate(texture2D);
		}
	}

	public static void FixNPOTTexture(TextureLoadingContext textureLoadingContext)
	{
		if (!(textureLoadingContext.UnityTexture == null) && ((!IsPOT(textureLoadingContext) && (textureLoadingContext.Context.Options.GenerateMipmaps || textureLoadingContext.Context.Options.TextureCompressionQuality != TextureCompressionQuality.NoCompression)) || textureLoadingContext.Context.Options.ForcePowerOfTwoTextures))
		{
			int num = Mathf.Max(GetNextPOT(textureLoadingContext.Width), GetNextPOT(textureLoadingContext.Height));
			Texture2D texture2D = (Texture2D)textureLoadingContext.UnityTexture;
			if (texture2D.isReadable)
			{
				texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			}
			if (textureLoadingContext.Context.Options.ShowLoadingWarnings)
			{
				Debug.LogWarning(string.Format("Texture [{0}] is non power-of-two ({1}x{2}). Rescaling it to ({3}x{4})", texture2D.name ?? "No-Name", texture2D.width, texture2D.height, num, num));
			}
			int textureFormat = (textureLoadingContext.Data16.IsCreated ? 17 : 4);
			RenderTextureFormat renderTextureFormat = GetRenderTextureFormat((UnityEngine.TextureFormat)textureFormat, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
			RenderTexture temporary = RenderTexture.GetTemporary(num, num, 0, renderTextureFormat);
			GraphicsFormat textureFormat2 = GetTextureFormat((UnityEngine.TextureFormat)textureFormat, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
			TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext, forceMipMap: true);
			Texture2D texture2D2 = new Texture2D(num, num, textureFormat2, textureCreationFlags);
			texture2D2.name = textureLoadingContext.Texture.Name;
			Graphics.Blit(texture2D, temporary);
			CopyTextureCPU(temporary, texture2D2, updateMipMaps: true, makeNoLongerReadable: false);
			temporary.Release();
			textureLoadingContext.Context.Allocations.Remove(texture2D);
			textureLoadingContext.Context.Allocations.Add(texture2D2);
			if (Application.isPlaying)
			{
				Object.Destroy(texture2D);
			}
			else
			{
				Object.DestroyImmediate(texture2D);
			}
			if (textureLoadingContext.Data.IsCreated)
			{
				textureLoadingContext.Data = texture2D2.GetRawTextureData<byte>();
			}
			else
			{
				textureLoadingContext.Data16 = texture2D2.GetRawTextureData<ushort>();
			}
			textureLoadingContext.UnityTexture = texture2D2;
			textureLoadingContext.OriginalUnityTexture = texture2D2;
			ApplyTexture2D(textureLoadingContext);
		}
	}

	public static void ApplyTexture2D(TextureLoadingContext textureLoadingContext)
	{
		Texture2D texture2D = (Texture2D)textureLoadingContext.UnityTexture;
		if (!(texture2D == null) && texture2D.isReadable)
		{
			texture2D.Apply(textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			if (texture2D.width >= 4 && texture2D.height >= 4 && textureLoadingContext.Context.Options.TextureCompressionQuality != TextureCompressionQuality.NoCompression)
			{
				texture2D.Compress(textureLoadingContext.Context.Options.TextureCompressionQuality == TextureCompressionQuality.Best);
			}
			texture2D.Apply(textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: true);
		}
	}

	public static void CopyTextureCPU(RenderTexture from, Texture2D to, bool updateMipMaps, bool makeNoLongerReadable)
	{
		RenderTexture.active = from;
		to.ReadPixels(new Rect(0f, 0f, from.width, from.height), 0, 0);
		to.Apply(updateMipMaps, makeNoLongerReadable);
		RenderTexture.active = null;
	}

	public static void FixNormalMap(TextureLoadingContext textureLoadingContext, bool reassign = false)
	{
		if (!(textureLoadingContext.UnityTexture == null) && textureLoadingContext.Texture.TextureFormat == TriLibCore.General.TextureFormat.UNorm && textureLoadingContext.Context.Options.FixNormalMaps)
		{
			Material material = new Material(Shader.Find("Hidden/TriLib/FixNormalMap"));
			RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, sRGB: false);
			RenderTexture temporary = RenderTexture.GetTemporary(textureLoadingContext.UnityTexture.width, textureLoadingContext.UnityTexture.height, 0, renderTextureFormat, RenderTextureReadWrite.Linear);
			temporary.useMipMap = false;
			temporary.autoGenerateMips = false;
			material.SetTexture("_MainTex", textureLoadingContext.UnityTexture);
			Graphics.Blit(textureLoadingContext.UnityTexture, temporary, material);
			if (temporary.useMipMap)
			{
				temporary.GenerateMips();
			}
			if (reassign)
			{
				CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			}
			else
			{
				TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
				Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
				textureLoadingContext.Context.Allocations.Add(texture2D);
				CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
				textureLoadingContext.UnityTexture = texture2D;
			}
			Graphics.SetRenderTarget(null);
			temporary.Release();
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material);
			}
		}
	}

	public static void BuildMetallicTexture(TextureLoadingContext textureLoadingContext, Texture diffuseTexture, Texture metallicTexture, Texture specularTexture, Texture glossinessTexture, Color defaultDiffuse, Color defaultSpecular, float shininessExponent, float? defaultRoughness, float? defaultMetallic, bool usingRoughness = false, bool mixTextureChannelsWithColors = false, bool reassign = false)
	{
		Material material = new Material(Shader.Find("Hidden/TriLib/BuildMetallicTexture"));
		material.SetTexture("_DiffuseTexture", diffuseTexture);
		material.SetTexture("_MetallicTexture", metallicTexture);
		material.SetTexture("_SpecularTexture", specularTexture);
		material.SetTexture("_GlossinessTexture", glossinessTexture);
		material.SetColor("_DefaultDiffuse", defaultDiffuse);
		material.SetColor("_DefaultSpecular", defaultSpecular);
		material.SetFloat("_DefaultRoughness", defaultRoughness.GetValueOrDefault());
		material.SetFloat("_DefaultMetallic", defaultMetallic.GetValueOrDefault());
		material.SetFloat("_ShininessExponent", shininessExponent);
		material.SetInt("_HasDiffuseTexture", (diffuseTexture != null) ? 1 : 0);
		material.SetInt("_HasMetallicTexture", (metallicTexture != null) ? 1 : 0);
		material.SetInt("_HasSpecularTexture", (specularTexture != null) ? 1 : 0);
		material.SetInt("_HasGlossinessTexture", (glossinessTexture != null) ? 1 : 0);
		material.SetInt("_HasDefaultRoughness", defaultRoughness.HasValue ? 1 : 0);
		material.SetInt("_HasDefaultMetallic", defaultMetallic.HasValue ? 1 : 0);
		material.SetInt("_UsingRoughness", usingRoughness ? 1 : 0);
		material.SetInt("_MixTextureChannelsWithColors", mixTextureChannelsWithColors ? 1 : 0);
		int width = specularTexture?.width ?? glossinessTexture?.width ?? 2;
		int height = specularTexture?.height ?? glossinessTexture?.height ?? 2;
		RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat, (!textureLoadingContext.Context.Options.LoadTexturesAsSRGB) ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
		temporary.useMipMap = false;
		temporary.autoGenerateMips = false;
		material.SetTexture(null, textureLoadingContext.OriginalUnityTexture);
		Graphics.Blit(null, temporary, material);
		textureLoadingContext.Width = width;
		textureLoadingContext.Height = height;
		if (temporary.useMipMap)
		{
			temporary.GenerateMips();
		}
		if (reassign && textureLoadingContext.UnityTexture != null)
		{
			CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
		}
		else
		{
			TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
			Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
			textureLoadingContext.Context.Allocations.Add(texture2D);
			CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			textureLoadingContext.UnityTexture = texture2D;
		}
		textureLoadingContext.UnityTexture.name = (string.IsNullOrWhiteSpace(textureLoadingContext.UnityTexture.name) ? textureLoadingContext.MaterialMapperContext.Material.Name : textureLoadingContext.UnityTexture.name) + "_metallicSmoothness";
		Graphics.SetRenderTarget(null);
		temporary.Release();
		if (Application.isPlaying)
		{
			Object.Destroy(material);
		}
		else
		{
			Object.DestroyImmediate(material);
		}
	}

	public static void ApplyTransparency(TextureLoadingContext textureLoadingContext, Texture diffuseTexture, Texture transparencyTexture, bool reassign = false)
	{
		Material material = new Material(Shader.Find("Hidden/TriLib/ApplyTransparency"));
		material.SetTexture("_DiffuseTexture", diffuseTexture);
		material.SetTexture("_TransparencyTexture", transparencyTexture);
		material.SetInt("_HasDiffuseTexture", (diffuseTexture != null) ? 1 : 0);
		material.SetInt("_HasTransparencyTexture", (transparencyTexture != null) ? 1 : 0);
		int width = diffuseTexture?.width ?? transparencyTexture?.width ?? 2;
		int height = diffuseTexture?.height ?? transparencyTexture?.height ?? 2;
		RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, renderTextureFormat, (!textureLoadingContext.Context.Options.LoadTexturesAsSRGB) ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
		temporary.useMipMap = false;
		temporary.autoGenerateMips = false;
		material.SetTexture(null, textureLoadingContext.OriginalUnityTexture);
		Graphics.Blit(null, temporary, material);
		if (temporary.useMipMap)
		{
			temporary.GenerateMips();
		}
		if (reassign && textureLoadingContext.UnityTexture != null)
		{
			CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
		}
		else
		{
			TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
			Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
			textureLoadingContext.Context.Allocations.Add(texture2D);
			CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			textureLoadingContext.UnityTexture = texture2D;
		}
		textureLoadingContext.UnityTexture.name = (string.IsNullOrWhiteSpace(textureLoadingContext.UnityTexture.name) ? "Unnamed" : textureLoadingContext.UnityTexture.name) + "_transparent";
		Graphics.SetRenderTarget(null);
		temporary.Release();
		if (Application.isPlaying)
		{
			Object.Destroy(material);
		}
		else
		{
			Object.DestroyImmediate(material);
		}
	}

	public static void SpecularDiffuseToAlbedo(TextureLoadingContext textureLoadingContext, Texture diffuseTexture, Texture specularTexture, bool reassign = false)
	{
		if (!(textureLoadingContext.OriginalUnityTexture == null) && !(textureLoadingContext.UnityTexture == null))
		{
			Material material = new Material(Shader.Find("Hidden/TriLib/SpecularDiffuseToAlbedo"));
			material.SetTexture("_DiffuseTexture", diffuseTexture);
			material.SetTexture("_SpecularTexture", specularTexture);
			RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
			RenderTexture temporary = RenderTexture.GetTemporary(diffuseTexture.width, diffuseTexture.height, 0, renderTextureFormat, (!textureLoadingContext.Context.Options.LoadTexturesAsSRGB) ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
			temporary.useMipMap = false;
			temporary.autoGenerateMips = false;
			material.SetTexture("_MainTex", textureLoadingContext.OriginalUnityTexture);
			Graphics.Blit(textureLoadingContext.OriginalUnityTexture, temporary, material);
			if (temporary.useMipMap)
			{
				temporary.GenerateMips();
			}
			if (reassign)
			{
				CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			}
			else
			{
				TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
				Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
				textureLoadingContext.Context.Allocations.Add(texture2D);
				CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
				textureLoadingContext.UnityTexture = texture2D;
			}
			textureLoadingContext.UnityTexture.name = (string.IsNullOrWhiteSpace(textureLoadingContext.UnityTexture.name) ? "Unnamed" : textureLoadingContext.UnityTexture.name) + "_albedo";
			Graphics.SetRenderTarget(null);
			temporary.Release();
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material);
			}
		}
	}

	public static void ExtractChannelData(int channelIndex, TextureLoadingContext textureLoadingContext, bool reassign = false, string suffix = "")
	{
		if (!(textureLoadingContext.OriginalUnityTexture == null) && !(textureLoadingContext.UnityTexture == null))
		{
			Material material = new Material(Shader.Find("Hidden/TriLib/ExtractChannelData"));
			material.SetInt("_ChannelIndex", channelIndex);
			RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
			RenderTexture temporary = RenderTexture.GetTemporary(textureLoadingContext.OriginalUnityTexture.width, textureLoadingContext.OriginalUnityTexture.height, 0, renderTextureFormat, (!textureLoadingContext.Context.Options.LoadTexturesAsSRGB) ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
			temporary.useMipMap = false;
			temporary.autoGenerateMips = false;
			material.SetTexture("_MainTex", textureLoadingContext.OriginalUnityTexture);
			Graphics.Blit(textureLoadingContext.OriginalUnityTexture, temporary, material);
			if (temporary.useMipMap)
			{
				temporary.GenerateMips();
			}
			if (reassign)
			{
				CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			}
			else
			{
				TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
				Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
				textureLoadingContext.Context.Allocations.Add(texture2D);
				CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
				textureLoadingContext.UnityTexture = texture2D;
			}
			textureLoadingContext.UnityTexture.name = (string.IsNullOrWhiteSpace(textureLoadingContext.UnityTexture.name) ? "Unnamed" : textureLoadingContext.UnityTexture.name) + "_" + suffix;
			Graphics.SetRenderTarget(null);
			temporary.Release();
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material);
			}
		}
	}

	public static void InvertChannels(TextureLoadingContext textureLoadingContext, bool reassign = false, string suffix = "")
	{
		if (!(textureLoadingContext.OriginalUnityTexture == null) && !(textureLoadingContext.UnityTexture == null))
		{
			Material material = new Material(Shader.Find("Hidden/TriLib/InvertChannels"));
			RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
			RenderTexture temporary = RenderTexture.GetTemporary(textureLoadingContext.OriginalUnityTexture.width, textureLoadingContext.OriginalUnityTexture.height, 0, renderTextureFormat, (!textureLoadingContext.Context.Options.LoadTexturesAsSRGB) ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
			temporary.useMipMap = false;
			temporary.autoGenerateMips = false;
			material.SetTexture("_MainTex", textureLoadingContext.OriginalUnityTexture);
			Graphics.Blit(textureLoadingContext.OriginalUnityTexture, temporary, material);
			if (temporary.useMipMap)
			{
				temporary.GenerateMips();
			}
			if (reassign)
			{
				CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			}
			else
			{
				TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
				Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
				textureLoadingContext.Context.Allocations.Add(texture2D);
				CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
				textureLoadingContext.UnityTexture = texture2D;
			}
			textureLoadingContext.UnityTexture.name = (string.IsNullOrWhiteSpace(textureLoadingContext.UnityTexture.name) ? "Unnamed" : textureLoadingContext.UnityTexture.name) + "_" + suffix;
			Graphics.SetRenderTarget(null);
			temporary.Release();
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material);
			}
		}
	}

	public static void SwapChannelData(int channelIndexA, int channelIndexB, TextureLoadingContext textureLoadingContext, bool reassign = false, string suffix = "")
	{
		if (!(textureLoadingContext.OriginalUnityTexture == null) && !(textureLoadingContext.UnityTexture == null))
		{
			Material material = new Material(Shader.Find("Hidden/TriLib/SwapChannelData"));
			material.SetFloat("_ChannelIndexB", channelIndexA);
			material.SetFloat("_ChannelIndexB", channelIndexB);
			RenderTextureFormat renderTextureFormat = GetRenderTextureFormat(textureLoadingContext.Data16.IsCreated ? UnityEngine.TextureFormat.RGBAHalf : UnityEngine.TextureFormat.RGBA32, textureLoadingContext.Context.Options.LoadTexturesAsSRGB);
			RenderTexture temporary = RenderTexture.GetTemporary(textureLoadingContext.OriginalUnityTexture.width, textureLoadingContext.OriginalUnityTexture.height, 0, renderTextureFormat, (!textureLoadingContext.Context.Options.LoadTexturesAsSRGB) ? RenderTextureReadWrite.Linear : RenderTextureReadWrite.sRGB);
			temporary.useMipMap = false;
			temporary.autoGenerateMips = false;
			material.SetTexture("_MainTex", textureLoadingContext.OriginalUnityTexture);
			Graphics.Blit(textureLoadingContext.OriginalUnityTexture, temporary, material);
			if (temporary.useMipMap)
			{
				temporary.GenerateMips();
			}
			if (reassign)
			{
				CopyTextureCPU(temporary, (Texture2D)textureLoadingContext.UnityTexture, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
			}
			else
			{
				TextureCreationFlags textureCreationFlags = GetTextureCreationFlags(textureLoadingContext);
				Texture2D texture2D = new Texture2D(temporary.width, temporary.height, temporary.graphicsFormat, textureCreationFlags);
				textureLoadingContext.Context.Allocations.Add(texture2D);
				CopyTextureCPU(temporary, texture2D, textureLoadingContext.Context.Options.GenerateMipmaps, makeNoLongerReadable: false);
				textureLoadingContext.UnityTexture = texture2D;
			}
			textureLoadingContext.UnityTexture.name = (string.IsNullOrWhiteSpace(textureLoadingContext.UnityTexture.name) ? "Unnamed" : textureLoadingContext.UnityTexture.name) + "_" + suffix;
			Graphics.SetRenderTarget(null);
			temporary.Release();
			if (Application.isPlaying)
			{
				Object.Destroy(material);
			}
			else
			{
				Object.DestroyImmediate(material);
			}
		}
	}
}
