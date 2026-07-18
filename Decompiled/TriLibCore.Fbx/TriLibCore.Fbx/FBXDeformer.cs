namespace TriLibCore.Fbx;

public class FBXDeformer : FBXObject
{
	public float Link_DeformAcuracy;

	public IFBXGeometryGroup Geometry;

	public FBXDeformer(FBXDocument document, string name, long objectId, string objectClass)
		: base(document, name, objectId, objectClass)
	{
		base.ObjectType = FBXObjectType.Deformer;
		if (objectId > -1)
		{
			LoadDefinition();
		}
	}

	public sealed override void LoadDefinition()
	{
		if (base.Document.DeformerDefinition != null)
		{
			Link_DeformAcuracy = base.Document.DeformerDefinition.Link_DeformAcuracy;
		}
	}
}
