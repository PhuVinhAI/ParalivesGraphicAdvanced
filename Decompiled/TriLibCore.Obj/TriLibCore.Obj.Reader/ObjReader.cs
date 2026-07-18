using System;
using System.IO;
using TriLibCore.Interfaces;

namespace TriLibCore.Obj.Reader;

public class ObjReader : ReaderBase
{
	internal enum ProcessingSteps
	{
		Parsing,
		PostProcessGeometry
	}

	public override string Name => "OBJ";

	protected override Type LoadingStepEnumType => typeof(ProcessingSteps);

	public static string[] GetExtensions()
	{
		return new string[1] { "obj" };
	}

	public override IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		base.ReadStream(stream, assetLoaderContext, filename, onProgress);
		IRootModel model = new ObjProcessor().Process(this, stream);
		PostProcessModel(ref model);
		return model;
	}

	protected override IRootModel CreateRootModel()
	{
		return new ObjRootModel();
	}
}
