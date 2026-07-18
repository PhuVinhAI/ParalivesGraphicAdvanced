using System.Collections.Generic;
using IxMilia.ThreeMf;
using TriLibCore.Interfaces;

namespace TriLibCore.ThreeMf;

public class ThreeMfRootModel : ThreeMfModel, IRootModel, IModel, IObject
{
	public ThreeMfFile File;

	public IList<IModel> AllModels { get; set; }

	public IList<IGeometryGroup> AllGeometryGroups { get; set; } = new List<IGeometryGroup>();

	public IList<IAnimation> AllAnimations { get; set; }

	public IList<IMaterial> AllMaterials { get; set; } = new List<IMaterial>();

	public IList<ITexture> AllTextures { get; set; } = new List<ITexture>();

	public IList<ICamera> AllCameras { get; set; }

	public IList<ILight> AllLights { get; set; }
}
