using System.IO;
using Unity.Collections;
using UnityEngine;

namespace HDRLoader;

public static class HDRLoader
{
	public static Texture2D Load(Stream stream, out float gamma, out float exposure)
	{
		using BinaryReader binaryReader = new BinaryReader(stream);
		Rgbe rgbe = new Rgbe();
		Rgbe.Header header = Rgbe.ReadHeader(binaryReader);
		gamma = header.Gamma;
		exposure = header.Exposure;
		byte[] array = new byte[header.Width * header.Height * 4];
		Rgbe.ReadPixelsRawRle(binaryReader, array, 0, header.Width, header.Height);
		Texture2D texture2D = new Texture2D(header.Width, header.Height, TextureFormat.RGBAFloat, mipChain: false, linear: true);
		NativeArray<float> rawTextureData = texture2D.GetRawTextureData<float>();
		for (int i = 0; i < header.Height; i++)
		{
			for (int j = 0; j < header.Width; j++)
			{
				int num = header.Height - i - 1;
				rgbe.Rgbe2Float(rawTextureData, array, (i * header.Width + j) * 4, (num * header.Width + j) * 4);
			}
		}
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		return texture2D;
	}
}
