using System;

namespace TriLibCore.General;

public enum GenericMaterialProperty
{
	DiffuseColor = 0,
	DiffuseMap = 1,
	[Obsolete("Replaced by DiffuseMap.")]
	DiffuseTexture = 1,
	SpecularColor = 2,
	SpecularMap = 3,
	NormalMap = 4,
	[Obsolete("Replaced by NormalMap.")]
	NormalTexture = 4,
	AlphaValue = 5,
	OcclusionMap = 6,
	[Obsolete("Replaced by OcclusionMap.")]
	OcclusionTexture = 6,
	DisplacementMap = 7,
	[Obsolete("Replaced by TransparencyMap.")]
	DisplacementTexture = 7,
	TransparencyMap = 7,
	EmissionColor = 8,
	EmissionMap = 9,
	[Obsolete("Replaced by EmissionMap.")]
	EmissionTexture = 9,
	Metallic = 10,
	Glossiness = 11,
	GlossinessOrRoughness = 11,
	MetallicMap = 12,
	[Obsolete("Replaced by GlossinessOrRoughnessMap.")]
	ParallaxMap = 13,
	GlossinessOrRoughnessMap = 13,
	OcclusionStrength = 14,
	NormalStrength = 15,
	Unknown = 17
}
