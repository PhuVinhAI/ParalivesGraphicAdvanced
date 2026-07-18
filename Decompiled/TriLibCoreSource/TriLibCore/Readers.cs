using System.Collections;
using System.Collections.Generic;
using TriLibCore.Fbx.Reader;
using TriLibCore.Gltf.Reader;
using TriLibCore.Obj.Reader;
using TriLibCore.Ply.Reader;
using TriLibCore.Stl.Reader;
using TriLibCore.ThreeMf.Reader;

namespace TriLibCore;

public class Readers
{
	public static IList<string> Extensions
	{
		get
		{
			List<string> list = new List<string>();
			list.AddRange(FbxReader.GetExtensions());
			list.AddRange(GltfReader.GetExtensions());
			list.AddRange(ObjReader.GetExtensions());
			list.AddRange(StlReader.GetExtensions());
			list.AddRange(PlyReader.GetExtensions());
			list.AddRange(ThreeMfReader.GetExtensions());
			return list;
		}
	}

	public static ReaderBase FindReaderForExtension(string extension)
	{
		if (((IList)FbxReader.GetExtensions()).Contains((object)extension))
		{
			return new FbxReader();
		}
		if (((IList)GltfReader.GetExtensions()).Contains((object)extension))
		{
			return new GltfReader();
		}
		if (((IList)ObjReader.GetExtensions()).Contains((object)extension))
		{
			return new ObjReader();
		}
		if (((IList)StlReader.GetExtensions()).Contains((object)extension))
		{
			return new StlReader();
		}
		if (((IList)PlyReader.GetExtensions()).Contains((object)extension))
		{
			return new PlyReader();
		}
		if (((IList)ThreeMfReader.GetExtensions()).Contains((object)extension))
		{
			return new ThreeMfReader();
		}
		return null;
	}
}
