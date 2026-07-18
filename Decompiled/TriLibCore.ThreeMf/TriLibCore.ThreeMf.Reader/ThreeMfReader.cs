using System;
using System.IO;
using TriLibCore.Interfaces;

namespace TriLibCore.ThreeMf.Reader;

public class ThreeMfReader : ReaderBase
{
	internal enum ProcessingSteps
	{
		Parsing,
		Processing
	}

	public static double? ThreeMfConversionPrecision;

	internal int ModelCount { get; set; }

	public override string Name => "3MF";

	protected override Type LoadingStepEnumType => typeof(ProcessingSteps);

	public static string[] GetExtensions()
	{
		return new string[1] { "3mf" };
	}

	public override IRootModel ReadStream(Stream stream, AssetLoaderContext assetLoaderContext, string filename = null, Action<AssetLoaderContext, float> onProgress = null)
	{
		base.ReadStream(stream, assetLoaderContext, filename, onProgress);
		IRootModel model = new ThreeMfProcessor().Process(this, stream);
		PostProcessModel(ref model);
		return model;
	}

	protected override IRootModel CreateRootModel()
	{
		return new ThreeMfRootModel();
	}
}
