using TriLibCore.Interfaces;
using UnityEngine;

namespace TriLibCore;

public class MaterialRendererContext : IAssetLoaderContext, IAwaitable
{
	public Renderer Renderer;

	public int GeometryIndex;

	public IMaterial Material;

	public AssetLoaderContext Context { get; set; }

	public MaterialMapperContext MaterialMapperContext { get; set; }

	public bool Completed { get; set; }
}
