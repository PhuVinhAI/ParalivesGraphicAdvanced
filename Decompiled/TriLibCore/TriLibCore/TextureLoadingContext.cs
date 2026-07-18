using System.IO;
using TriLibCore.General;
using TriLibCore.Interfaces;
using Unity.Collections;
using UnityEngine;

namespace TriLibCore;

public class TextureLoadingContext : IAssetLoaderContext, IAwaitable
{
	public TextureType TextureType;

	public TextureDataContext TextureDataContext;

	public MaterialMapperContext MaterialMapperContext;

	public bool TextureProcessed;

	public int CreationBytesPerPixel;

	public bool Completed { get; set; }

	public AssetLoaderContext Context { get; set; }

	public ITexture Texture
	{
		get
		{
			return TextureDataContext.Texture;
		}
		set
		{
			TextureDataContext.Texture = value;
		}
	}

	public Texture UnityTexture { get; set; }

	public Stream Stream
	{
		get
		{
			return TextureDataContext.Stream;
		}
		set
		{
			TextureDataContext.Stream = value;
		}
	}

	public NativeArray<ushort> Data16
	{
		get
		{
			return TextureDataContext.Data16;
		}
		set
		{
			TextureDataContext.Data16 = value;
		}
	}

	public NativeArray<byte> Data
	{
		get
		{
			return TextureDataContext.Data;
		}
		set
		{
			TextureDataContext.Data = value;
		}
	}

	public bool HasAlpha
	{
		get
		{
			return TextureDataContext.HasAlpha;
		}
		set
		{
			TextureDataContext.HasAlpha = value;
		}
	}

	public bool TextureLoaded
	{
		get
		{
			return TextureDataContext.TextureLoaded;
		}
		set
		{
			TextureDataContext.TextureLoaded = value;
		}
	}

	public int Width
	{
		get
		{
			return TextureDataContext.Width;
		}
		set
		{
			TextureDataContext.Width = value;
		}
	}

	public int Height
	{
		get
		{
			return TextureDataContext.Height;
		}
		set
		{
			TextureDataContext.Height = value;
		}
	}

	public int Components
	{
		get
		{
			return TextureDataContext.Components;
		}
		set
		{
			TextureDataContext.Components = value;
		}
	}

	public Texture OriginalUnityTexture
	{
		get
		{
			return TextureDataContext.OriginalUnityTexture;
		}
		set
		{
			TextureDataContext.OriginalUnityTexture = value;
		}
	}

	public bool TextureCreated
	{
		get
		{
			return TextureDataContext.TextureCreated;
		}
		set
		{
			TextureDataContext.TextureCreated = value;
		}
	}

	public TextureLoadingContext(bool createTextureData = true)
	{
		if (createTextureData)
		{
			TextureDataContext = new TextureDataContext
			{
				Context = Context
			};
		}
	}
}
