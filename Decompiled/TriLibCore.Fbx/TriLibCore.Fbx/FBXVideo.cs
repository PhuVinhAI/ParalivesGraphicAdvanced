using UnityEngine;

namespace TriLibCore.Fbx;

public class FBXVideo : FBXObject
{
	public Color Color;

	public long ClipIn;

	public long ClipOut;

	public bool Mute;

	public bool ImageSequence;

	public int ImageSequenceOffset;

	public float FrameRate;

	public int LastFrame;

	public int Width;

	public int Height;

	public int StartFrame;

	public int StopFrame;

	public string Path;

	public string RelPath;

	public float PlayOffset;

	public long Offset;

	public FBXInterlaceMode InterlaceMode;

	public bool FreeRunning;

	public bool Loop;

	public FBXAccessMode AccessMode;

	public string Type;

	public bool UseMipMap;

	public string Filename;

	public string RelativeFilename;

	public byte[] Content;

	public FBXVideo(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Video;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.VideoDefinition != null)
		{
			Color = base.Document.VideoDefinition.Color;
			ClipIn = base.Document.VideoDefinition.ClipIn;
			ClipOut = base.Document.VideoDefinition.ClipOut;
			Mute = base.Document.VideoDefinition.Mute;
			ImageSequence = base.Document.VideoDefinition.ImageSequence;
			ImageSequenceOffset = base.Document.VideoDefinition.ImageSequenceOffset;
			FrameRate = base.Document.VideoDefinition.FrameRate;
			LastFrame = base.Document.VideoDefinition.LastFrame;
			Width = base.Document.VideoDefinition.Width;
			Height = base.Document.VideoDefinition.Height;
			StartFrame = base.Document.VideoDefinition.StartFrame;
			StopFrame = base.Document.VideoDefinition.StopFrame;
			Path = base.Document.VideoDefinition.Path;
			RelPath = base.Document.VideoDefinition.RelPath;
			PlayOffset = base.Document.VideoDefinition.PlayOffset;
			Offset = base.Document.VideoDefinition.Offset;
			InterlaceMode = base.Document.VideoDefinition.InterlaceMode;
			FreeRunning = base.Document.VideoDefinition.FreeRunning;
			Loop = base.Document.VideoDefinition.Loop;
			AccessMode = base.Document.VideoDefinition.AccessMode;
		}
	}
}
