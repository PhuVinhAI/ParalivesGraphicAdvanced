using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace IxMilia.ThreeMf.Extensions;

internal static class PackageExtensions
{
	private static XmlWriterSettings WriterSettings = new XmlWriterSettings
	{
		Encoding = Encoding.UTF8,
		Indent = true,
		IndentChars = "  "
	};

	public static byte[] GetPartBytes(this Package package, string uri)
	{
		using Stream stream = package.GetPart(new Uri(uri, UriKind.RelativeOrAbsolute)).GetStream();
		using MemoryStream memoryStream = new MemoryStream();
		stream.CopyTo(memoryStream);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[memoryStream.Length];
		memoryStream.Read(array, 0, array.Length);
		return array;
	}

	public static PackagePart WriteXml(this Package package, string path, string contentType, XElement xml)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		PackagePart packagePart = package.CreatePart(new Uri(path, UriKind.RelativeOrAbsolute), contentType, CompressionOption.Normal);
		using Stream output = packagePart.GetStream();
		using XmlWriter writer = XmlWriter.Create(output, WriterSettings);
		new XDocument(xml).WriteTo(writer);
		return packagePart;
	}

	public static PackagePart WriteBinary(this Package package, string path, string contentType, byte[] data)
	{
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		PackagePart packagePart = package.CreatePart(new Uri(path, UriKind.RelativeOrAbsolute), contentType, CompressionOption.Normal);
		using Stream output = packagePart.GetStream();
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(data);
		return packagePart;
	}
}
