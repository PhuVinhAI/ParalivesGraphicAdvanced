using System;
using System.IO;
using TriLibCore.Interfaces;

namespace TriLibCore.Stl.Reader;

public class StlReader : ReaderBase
{
	internal enum ProcessingSteps
	{
		Parsing,
		ProcessTriangle
	}

	public static bool FixInfacingNormals;

	public override string Name => "STL";

	protected override Type LoadingStepEnumType => typeof(ProcessingSteps);

	public static string[] GetExtensions()
	{
		return new string[1] { "stl" };
	}

	public override IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		base.ReadStream(stream, assetLoaderContext, filename, onProgress);
		IRootModel model = new StlProcessor().Process(this, stream);
		PostProcessModel(ref model);
		return model;
	}

	protected override IRootModel CreateRootModel()
	{
		return new StlRootModel();
	}
}
