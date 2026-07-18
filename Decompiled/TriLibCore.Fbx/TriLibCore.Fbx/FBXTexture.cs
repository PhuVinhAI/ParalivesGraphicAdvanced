using TriLibCore.General;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXTexture : FBXObject, ITexture, IObject
{
	public const int TextureCapacity = 128;

	public FBXTextureUse6 TextureTypeUse;

	public float TextureAlpha;

	public FBXUnifiedMappingType CurrentMappingType;

	public FBXWrapMode TextureWrapModeU;

	public FBXWrapMode TextureWrapModeV;

	public bool UVSwap;

	public bool PremultiplyAlpha;

	public Vector3? Translation;

	public Vector3? Rotation;

	public Vector3? Scaling;

	public Vector3 TextureRotationPivot;

	public Vector3 TextureScalingPivot;

	public FBXBlendMode CurrentTextureBlendMode;

	public string UVSet;

	public bool UseMaterial;

	public bool UseMipMap;

	public FBXAlphaSource AlphaSource;

	public Vector4 Cropping;

	public FBXVideo Video;

	public string TextureName;

	public string Media;

	public string FullFilename;

	public string RelativeFilename;

	public Vector2? ModelUVTranslation;

	public Vector2? ModelUVScaling;

	public string Texture_Alpha_Source;

	public string Type;

	public byte[] Data
	{
		get
		{
			return Video?.Content;
		}
		set
		{
		}
	}

	public string Filename
	{
		get
		{
			return RelativeFilename ?? FullFilename;
		}
		set
		{
		}
	}

	public TextureWrapMode WrapModeU
	{
		get
		{
			if (TextureWrapModeU != FBXWrapMode.eClamp)
			{
				return TextureWrapMode.Repeat;
			}
			return TextureWrapMode.Clamp;
		}
		set
		{
		}
	}

	public TextureWrapMode WrapModeV
	{
		get
		{
			if (TextureWrapModeV != FBXWrapMode.eClamp)
			{
				return TextureWrapMode.Repeat;
			}
			return TextureWrapMode.Clamp;
		}
		set
		{
		}
	}

	public Vector2 Tiling
	{
		get
		{
			return Scaling ?? ((Vector3)(ModelUVScaling ?? Vector2.one));
		}
		set
		{
		}
	}

	public Vector2 Offset
	{
		get
		{
			return Translation ?? ((Vector3)(ModelUVTranslation ?? Vector2.zero));
		}
		set
		{
		}
	}

	public int TextureId { get; set; }

	public string ResolvedFilename { get; set; }

	public bool IsValid
	{
		get
		{
			if (string.IsNullOrEmpty(Filename))
			{
				if (Video != null)
				{
					return Video.Content.Length != 0;
				}
				return false;
			}
			return true;
		}
	}

	public bool HasAlpha { get; set; }

	public TriLibCore.General.TextureFormat TextureFormat { get; set; }

	public virtual int GetSubTextureCount()
	{
		return 0;
	}

	public virtual float GetWeight(int index)
	{
		return 1f;
	}

	public virtual ITexture GetSubTexture(int index)
	{
		return this;
	}

	public virtual void AddTexture(ITexture texture)
	{
	}

	public FBXTexture(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Texture;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.TextureDefinition != null)
		{
			TextureTypeUse = base.Document.TextureDefinition.TextureTypeUse;
			TextureAlpha = base.Document.TextureDefinition.TextureAlpha;
			CurrentMappingType = base.Document.TextureDefinition.CurrentMappingType;
			TextureWrapModeU = base.Document.TextureDefinition.TextureWrapModeU;
			TextureWrapModeV = base.Document.TextureDefinition.TextureWrapModeV;
			UVSwap = base.Document.TextureDefinition.UVSwap;
			PremultiplyAlpha = base.Document.TextureDefinition.PremultiplyAlpha;
			Translation = base.Document.TextureDefinition.Translation;
			Rotation = base.Document.TextureDefinition.Rotation;
			Scaling = base.Document.TextureDefinition.Scaling;
			TextureRotationPivot = base.Document.TextureDefinition.TextureRotationPivot;
			TextureScalingPivot = base.Document.TextureDefinition.TextureScalingPivot;
			CurrentTextureBlendMode = base.Document.TextureDefinition.CurrentTextureBlendMode;
			UVSet = base.Document.TextureDefinition.UVSet;
			UseMaterial = base.Document.TextureDefinition.UseMaterial;
			UseMipMap = base.Document.TextureDefinition.UseMipMap;
			AlphaSource = base.Document.TextureDefinition.AlphaSource;
			Cropping = base.Document.TextureDefinition.Cropping;
		}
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
}
