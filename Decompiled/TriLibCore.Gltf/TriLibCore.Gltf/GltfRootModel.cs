using System.Collections.Generic;
using TriLibCore.Interfaces;

namespace TriLibCore.Gltf;

public class GltfRootModel : GltfModel, IRootModel, IModel, IObject
{
	public IList<IModel> AllModels { get; set; }

	public IList<IGeometryGroup> AllGeometryGroups { get; set; }

	public IList<IAnimation> AllAnimations { get; set; }

	public IList<IMaterial> AllMaterials { get; set; }

	public IList<ITexture> AllTextures { get; set; }

	public IList<ICamera> AllCameras { get; set; }

	public IList<ILight> AllLights { get; set; }
}
