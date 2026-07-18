namespace Setting;

[ClassGUID("GUID", "DisplayName", "")]
public class Terrain3DMeshRenderingQuality
{
	public ulong GUID;

	[TranslatedText("Terrain_MeshRenderingQuality_", "")]
	public string DisplayName;

	[Tooltip("The maximum rendering distance in meters of low the terrain 3D meshes. A value of -1 means infinite.")]
	public float MaxiumumRenderingDistanceForLow;

	[Tooltip("The maximum rendering distance in meters of medium the terrain 3D meshes. A value of -1 means infinite.")]
	public float MaxiumumRenderingDistanceForMedium;

	[Tooltip("The maximum rendering distance in meters of far the terrain 3D meshes. A value of -1 means infinite.")]
	public float MaxiumumRenderingDistanceForFar;

	[Tooltip("The distance in meters to group mesh material for culling calculation. A higher value gives a more squared looking border at rendering distance but is faster. A low value is slowers but has a rounder border at rendering distance.")]
	public float GroupingSize;
}
