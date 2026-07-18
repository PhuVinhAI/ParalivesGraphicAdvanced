using System.Collections.Generic;
using TriLibCore.Interfaces;

namespace TriLibCore.Fbx;

public class FBXLayeredTexture : FBXTexture
{
	public FBXTextureBlendMode BlendModes;

	public IList<float> Weights;

	public IList<FBXTexture> Textures;

	public FBXLayeredTexture(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.LayeredTexture;
		Textures = new List<FBXTexture>(128);
	}

	public override void AddTexture(ITexture sourceTexture)
	{
		Textures.Add((FBXTexture)sourceTexture);
	}

	public override float GetWeight(int index)
	{
		return Weights[index];
	}

	public override ITexture GetSubTexture(int index)
	{
		return Textures[index];
	}

	public override int GetSubTextureCount()
	{
		return Textures.Count;
	}
}
