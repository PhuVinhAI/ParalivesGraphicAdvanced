using TriLibCore.General;
using UnityEngine;

namespace TriLibCore.Interfaces;

public interface ITexture : IObject
{
	byte[] Data { get; set; }

	string Filename { get; set; }

	TextureWrapMode WrapModeU { get; set; }

	TextureWrapMode WrapModeV { get; set; }

	Vector2 Tiling { get; set; }

	Vector2 Offset { get; set; }

	int TextureId { get; set; }

	string ResolvedFilename { get; set; }

	bool IsValid { get; }

	TriLibCore.General.TextureFormat TextureFormat { get; set; }

	ITexture GetSubTexture(int index);

	int GetSubTextureCount();

	float GetWeight(int index);

	void AddTexture(ITexture texture);
}
