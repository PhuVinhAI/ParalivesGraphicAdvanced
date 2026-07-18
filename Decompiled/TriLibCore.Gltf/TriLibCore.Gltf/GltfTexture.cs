using System;
using System.Collections.Generic;
using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Gltf;

public class GltfTexture : ITexture, IObject
{
	private byte[] _data;

	private readonly IList<GltfTexture> TextureVariations = new List<GltfTexture>(1);

	public string Name { get; set; }

	public bool Used { get; set; }

	public byte[] Data
	{
		get
		{
			return _data ?? (_data = OpenImageFile(Index, ExternalReferenceSolver));
		}
		set
		{
			_data = value;
		}
	}

	public string Filename { get; set; }

	public TextureWrapMode WrapModeU { get; set; }

	public TextureWrapMode WrapModeV { get; set; }

	public Vector2 Tiling { get; set; } = Vector2.one;

	public Vector2 Offset { get; set; }

	public int TextureId { get; set; }

	public string ResolvedFilename { get; set; }

	public int Index { get; set; }

	public Func<string, byte[]> ExternalReferenceSolver { get; set; }

	public Func<int, Func<string, byte[]>, byte[]> OpenImageFile { get; set; }

	public bool IsValid
	{
		get
		{
			if (string.IsNullOrEmpty(Filename))
			{
				if (Data != null)
				{
					return Data.Length != 0;
				}
				return false;
			}
			return true;
		}
	}

	public bool HasAlpha { get; set; }

	public TriLibCore.General.TextureFormat TextureFormat { get; set; }

	public ITexture GetSubTexture(int index)
	{
		return this;
	}

	public int GetSubTextureCount()
	{
		return 0;
	}

	public float GetWeight(int index)
	{
		return 0f;
	}

	public void AddTexture(ITexture texture)
	{
	}

	public GltfTexture()
	{
		TextureVariations.Add(this);
	}

	public bool Equals(ITexture other)
	{
		return TextureComparators.TextureEquals(this, other);
	}

	public override bool Equals(object obj)
	{
		return TextureComparators.Equals(this, obj);
	}

	public override int GetHashCode()
	{
		return TextureComparators.GetHashCode(this);
	}

	public GltfTexture GetTextureWithTilingAndOffset(IList<ITexture> textures, Vector2 textureTiling, Vector2 textureOffset, TextureWrapMode wrapU, TextureWrapMode wrapV)
	{
		for (int i = 0; i < TextureVariations.Count; i++)
		{
			GltfTexture gltfTexture = TextureVariations[i];
			if (gltfTexture.Tiling == textureTiling && gltfTexture.Offset == textureOffset && gltfTexture.WrapModeU == wrapU && gltfTexture.WrapModeV == wrapV)
			{
				return gltfTexture;
			}
		}
		GltfTexture gltfTexture2 = new GltfTexture();
		gltfTexture2.Name = Name;
		gltfTexture2.Filename = Filename;
		gltfTexture2.Data = Data;
		gltfTexture2.ExternalReferenceSolver = ExternalReferenceSolver;
		gltfTexture2.OpenImageFile = OpenImageFile;
		gltfTexture2.WrapModeU = WrapModeU;
		gltfTexture2.WrapModeV = WrapModeV;
		gltfTexture2.TextureId = TextureId;
		gltfTexture2.TextureFormat = TextureFormat;
		gltfTexture2.Index = textures.Count;
		gltfTexture2.Tiling = textureTiling;
		gltfTexture2.Offset = textureOffset;
		TextureVariations.Add(gltfTexture2);
		textures.Add(gltfTexture2);
		return gltfTexture2;
	}
}
