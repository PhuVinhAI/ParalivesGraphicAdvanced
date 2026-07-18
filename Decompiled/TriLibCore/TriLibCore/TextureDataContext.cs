using System.IO;
using TriLibCore.Interfaces;
using Unity.Collections;
using UnityEngine;

namespace TriLibCore;

public class TextureDataContext : IAssetLoaderContext, IAwaitable
{
	public NativeArray<byte> Data;

	public NativeArray<ushort> Data16;

	public ITexture Texture;

	public Texture OriginalUnityTexture;

	public int Width;

	public int Height;

	public Stream Stream;

	public int Components;

	public bool HasAlpha;

	public bool TextureLoaded;

	public bool TextureCreated;

	public bool Completed { get; set; }

	public AssetLoaderContext Context { get; set; }
}
