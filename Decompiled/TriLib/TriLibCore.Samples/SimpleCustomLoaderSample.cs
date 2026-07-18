using System;
using System.IO;
using System.Text;
using TriLibCore.Interfaces;
using TriLibCore.Utils;
using UnityEngine;

namespace TriLibCore.Samples;

public class SimpleCustomLoaderSample : MonoBehaviour
{
	private const string SmilePngData = "iVBORw0KGgoAAAANSUhEUgAAABAAAAAQAgMAAABinRfyAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAJUExURQAAAP/yAP///1XtZyMAAAA+SURBVAjXY1gFBAyrQkNXMawMDc1iWBoaGsUwNTQ0jGGqoyOMAHNBxJTQUDGGqaIhQK4DYxhEMVgb2ACQUQBbZhuGX7UQtQAAAABJRU5ErkJggg==";

	private const string CubeObjData = "mtllib cube.mtl\r\n        g default\r\n        v -0.500000 -0.500000 0.500000\r\n        v 0.500000 -0.500000 0.500000\r\n        v -0.500000 0.500000 0.500000\r\n        v 0.500000 0.500000 0.500000\r\n        v -0.500000 0.500000 -0.500000\r\n        v 0.500000 0.500000 -0.500000\r\n        v -0.500000 -0.500000 -0.500000\r\n        v 0.500000 -0.500000 -0.500000\r\n        vt 0.000000 0.000000\r\n        vt 1.000000 0.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 1.000000\r\n        vt 1.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vt 1.000000 0.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 0.000000\r\n        vt 1.000000 0.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 1.000000\r\n        vt 1.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        s off\r\n        g cube\r\n        usemtl initialShadingGroup\r\n        f 1/17/1 2/18/2 4/19/3 3/20/4\r\n        f 3/1/5 4/2/6 6/3/7 5/4/8\r\n        f 5/21/9 6/22/10 8/23/11 7/24/12\r\n        f 7/5/13 8/6/14 2/7/15 1/8/16\r\n        f 2/9/17 8/10/18 6/11/19 4/12/20\r\n        f 7/13/21 1/14/22 3/15/23 5/16/24\r\n        ";

	private const string CubeMtlData = "newmtl initialShadingGroup\r\n        illum 4\r\n        Kd 1.00 1.00 1.00\r\n        Ka 0.00 0.00 0.00\r\n        Tf 1.00 1.00 1.00\r\n        map_Kd smile.png\r\n        Ni 1.00\r\n        Ks 0.00 0.00 0.00\r\n        Ns 18.00\r\n        ";

	private const string CubeObjFilename = "cube.obj";

	private const string CubeMtlFilename = "cube.mtl";

	private const string SmilePngFilename = "smile.png";

	private void Start()
	{
		SimpleCustomAssetLoader.LoadModelFromByteData(Encoding.UTF8.GetBytes("mtllib cube.mtl\r\n        g default\r\n        v -0.500000 -0.500000 0.500000\r\n        v 0.500000 -0.500000 0.500000\r\n        v -0.500000 0.500000 0.500000\r\n        v 0.500000 0.500000 0.500000\r\n        v -0.500000 0.500000 -0.500000\r\n        v 0.500000 0.500000 -0.500000\r\n        v -0.500000 -0.500000 -0.500000\r\n        v 0.500000 -0.500000 -0.500000\r\n        vt 0.000000 0.000000\r\n        vt 1.000000 0.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 1.000000\r\n        vt 1.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vt 1.000000 0.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 0.000000\r\n        vt 1.000000 0.000000\r\n        vt 1.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 0.000000 1.000000\r\n        vt 1.000000 1.000000\r\n        vt 1.000000 0.000000\r\n        vt 0.000000 0.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 0.000000 1.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 1.000000 0.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 0.000000 -1.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 0.000000 -1.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn 1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        vn -1.000000 0.000000 0.000000\r\n        s off\r\n        g cube\r\n        usemtl initialShadingGroup\r\n        f 1/17/1 2/18/2 4/19/3 3/20/4\r\n        f 3/1/5 4/2/6 6/3/7 5/4/8\r\n        f 5/21/9 6/22/10 8/23/11 7/24/12\r\n        f 7/5/13 8/6/14 2/7/15 1/8/16\r\n        f 2/9/17 8/10/18 6/11/19 4/12/20\r\n        f 7/13/21 1/14/22 3/15/23 5/16/24\r\n        "), FileUtils.GetFileExtension("cube.obj", includeDot: false), OnError, OnProgress, OnModelFullyLoad, CustomDataReceivingCallback, CustomFilenameReceivingCallback, CustomTextureReceivingCallback, "cube.obj", base.gameObject);
	}

	private Stream CustomTextureReceivingCallback(ITexture texture)
	{
		if (FileUtils.GetShortFilename(texture.Filename) == "smile.png")
		{
			return new MemoryStream(Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAABAAAAAQAgMAAABinRfyAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAAJUExURQAAAP/yAP///1XtZyMAAAA+SURBVAjXY1gFBAyrQkNXMawMDc1iWBoaGsUwNTQ0jGGqoyOMAHNBxJTQUDGGqaIhQK4DYxhEMVgb2ACQUQBbZhuGX7UQtQAAAABJRU5ErkJggg=="));
		}
		return null;
	}

	private string CustomFilenameReceivingCallback(string filename)
	{
		return filename;
	}

	private Stream CustomDataReceivingCallback(string filename)
	{
		if (FileUtils.GetShortFilename(filename) == "cube.mtl")
		{
			return new MemoryStream(Encoding.UTF8.GetBytes("newmtl initialShadingGroup\r\n        illum 4\r\n        Kd 1.00 1.00 1.00\r\n        Ka 0.00 0.00 0.00\r\n        Tf 1.00 1.00 1.00\r\n        map_Kd smile.png\r\n        Ni 1.00\r\n        Ks 0.00 0.00 0.00\r\n        Ns 18.00\r\n        "));
		}
		return null;
	}

	private void OnModelFullyLoad(AssetLoaderContext assetLoaderContext)
	{
		if (assetLoaderContext.RootGameObject != null)
		{
			Debug.Log("Model successfully loaded.");
		}
	}

	private void OnProgress(AssetLoaderContext assetLoaderContext, float progress)
	{
		Debug.Log($"Progress: {progress:P}");
	}

	private void OnError(IContextualizedError contextualizedError)
	{
		Debug.LogError($"There was an error loading your model: {contextualizedError}");
	}
}
