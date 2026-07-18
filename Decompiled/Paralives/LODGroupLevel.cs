using System.Collections.Generic;

public class LODGroupLevel
{
	[ItemObjectInspector(false, typeof(ItemMeshReference))]
	public List<UlongAndGuid> ItemMeshReferences = new List<UlongAndGuid>();
}
