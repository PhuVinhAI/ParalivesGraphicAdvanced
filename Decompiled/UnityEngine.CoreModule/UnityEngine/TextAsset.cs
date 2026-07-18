using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Runtime/Scripting/TextAsset.h")]
public class TextAsset : Object
{
	internal enum CreateOptions
	{
		None,
		CreateNativeObject
	}

	private static class EncodingUtility
	{
		internal static readonly KeyValuePair<byte[], Encoding>[] encodingLookup;

		internal static readonly Encoding targetEncoding;

		static EncodingUtility()
		{
			targetEncoding = Encoding.GetEncoding(Encoding.UTF8.CodePage, new EncoderReplacementFallback("\ufffd"), new DecoderReplacementFallback("\ufffd"));
			Encoding encoding = new UTF32Encoding(bigEndian: true, byteOrderMark: true, throwOnInvalidCharacters: true);
			Encoding encoding2 = new UTF32Encoding(bigEndian: false, byteOrderMark: true, throwOnInvalidCharacters: true);
			Encoding encoding3 = new UnicodeEncoding(bigEndian: true, byteOrderMark: true, throwOnInvalidBytes: true);
			Encoding encoding4 = new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true);
			Encoding encoding5 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);
			encodingLookup = new KeyValuePair<byte[], Encoding>[5]
			{
				new KeyValuePair<byte[], Encoding>(encoding.GetPreamble(), encoding),
				new KeyValuePair<byte[], Encoding>(encoding2.GetPreamble(), encoding2),
				new KeyValuePair<byte[], Encoding>(encoding3.GetPreamble(), encoding3),
				new KeyValuePair<byte[], Encoding>(encoding4.GetPreamble(), encoding4),
				new KeyValuePair<byte[], Encoding>(encoding5.GetPreamble(), encoding5)
			};
		}
	}

	public extern byte[] bytes
	{
		[MethodImpl(MethodImplOptions.InternalCall)]
		get;
	}

	public string text => DecodeString(bytes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private extern byte[] GetPreviewBytes(int maxByteCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CreateInstance([Writable] TextAsset self, string text);

	public override string ToString()
	{
		return text;
	}

	public TextAsset()
		: this(CreateOptions.CreateNativeObject, null)
	{
	}

	public TextAsset(string text)
		: this(CreateOptions.CreateNativeObject, text)
	{
	}

	internal TextAsset(CreateOptions options, string text)
	{
		if (options == CreateOptions.CreateNativeObject)
		{
			Internal_CreateInstance(this, text);
		}
	}

	internal string GetPreview(int maxChars)
	{
		return DecodeString(GetPreviewBytes(maxChars * 4));
	}

	internal static string DecodeString(byte[] bytes)
	{
		int num = EncodingUtility.encodingLookup.Length;
		int num2;
		for (int i = 0; i < num; i++)
		{
			byte[] key = EncodingUtility.encodingLookup[i].Key;
			num2 = key.Length;
			if (bytes.Length < num2)
			{
				continue;
			}
			for (int j = 0; j < num2; j++)
			{
				if (key[j] != bytes[j])
				{
					num2 = -1;
				}
			}
			if (num2 >= 0)
			{
				try
				{
					Encoding value = EncodingUtility.encodingLookup[i].Value;
					return value.GetString(bytes, num2, bytes.Length - num2);
				}
				catch
				{
				}
			}
		}
		num2 = 0;
		Encoding targetEncoding = EncodingUtility.targetEncoding;
		return targetEncoding.GetString(bytes, num2, bytes.Length - num2);
	}
}
