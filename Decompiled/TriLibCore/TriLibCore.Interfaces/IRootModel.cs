using System.Collections.Generic;

namespace TriLibCore.Interfaces;

public interface IRootModel : IModel, IObject
{
	IList<IModel> AllModels { get; set; }

	IList<IGeometryGroup> AllGeometryGroups { get; set; }

	IList<IAnimation> AllAnimations { get; set; }

	IList<IMaterial> AllMaterials { get; set; }

	IList<ITexture> AllTextures { get; set; }

	IList<ICamera> AllCameras { get; set; }

	IList<ILight> AllLights { get; set; }
}
