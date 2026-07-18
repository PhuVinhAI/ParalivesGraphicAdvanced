using System;
using System.Collections.Generic;
using System.Xml.Linq;
using IxMilia.ThreeMf.Extensions;

namespace IxMilia.ThreeMf;

public class ThreeMfTexture2D : ThreeMfResource
{
	private const string PathAttributeName = "path";

	private const string ContentTypeAttributeName = "contenttype";

	private const string BoxAttributeName = "box";

	private const string TileStyleUAttributeName = "tilestyleu";

	private const string TileStyleVAttributeName = "tilestylev";

	private const string TextureContentType = "application/vnd.ms-package.3dmanufacturing-3dmodeltexture";

	private const string TextureRelationshipType = "http://schemas.microsoft.com/3dmanufacturing/2013/01/3dtexture";

	private byte[] _textureBytes;

	private Uri _textureUri;

	public ThreeMfImageContentType ContentType { get; set; }

	public ThreeMfBoundingBox BoundingBox { get; set; }

	public ThreeMfTileStyle TileStyleU { get; set; }

	public ThreeMfTileStyle TileStyleV { get; set; }

	public byte[] TextureBytes
	{
		get
		{
			return _textureBytes;
		}
		set
		{
			_textureBytes = value ?? throw new ArgumentNullException("value");
		}
	}

	public ThreeMfTexture2D(byte[] textureBytes, ThreeMfImageContentType contentType)
	{
		BoundingBox = ThreeMfBoundingBox.Default;
		TextureBytes = textureBytes;
		ContentType = contentType;
	}

	internal override XElement ToXElement(Dictionary<ThreeMfResource, int> resourceMap)
	{
		string text = "/3D/Textures/" + Guid.NewGuid().ToString("N") + ContentType.ToExtensionString();
		_textureUri = new Uri(text, UriKind.RelativeOrAbsolute);
		return new XElement(ThreeMfResource.Texture2DName, new XAttribute("id", base.Id), new XAttribute("path", text), new XAttribute("contenttype", ContentType.ToContentTypeString()), BoundingBox.ToXAttribute(), (TileStyleU == ThreeMfTileStyle.Wrap) ? null : new XAttribute("tilestyleu", TileStyleU.ToTileStyleString()), (TileStyleV == ThreeMfTileStyle.Wrap) ? null : new XAttribute("tilestylev", TileStyleV.ToTileStyleString()));
	}

	internal override void AfterPartAdded(Package package, PackagePart packagePart)
	{
		packagePart.CreateRelationship(_textureUri, TargetMode.Internal, "http://schemas.microsoft.com/3dmanufacturing/2013/01/3dtexture");
		package.WriteBinary(_textureUri.ToString(), "application/vnd.ms-package.3dmanufacturing-3dmodeltexture", TextureBytes);
	}

	internal static ThreeMfTexture2D ParseTexture(XElement element, Package package)
	{
		string uri = element.AttributeValueOrThrow("path");
		int id = element.AttributeIntValueOrThrow("id");
		byte[] partBytes = package.GetPartBytes(uri);
		ThreeMfImageContentType contentType = ThreeMfImageContentTypeExtensions.ParseContentType(element.AttributeValueOrThrow("contenttype"));
		return new ThreeMfTexture2D(partBytes, contentType)
		{
			BoundingBox = ThreeMfBoundingBox.ParseBoundingBox(element.Attribute("box")?.Value),
			TileStyleU = ThreeMfTileStyleExtensions.ParseTileStyle(element.Attribute("tilestyleu")?.Value),
			TileStyleV = ThreeMfTileStyleExtensions.ParseTileStyle(element.Attribute("tilestylev")?.Value),
			Id = id
		};
	}
}
