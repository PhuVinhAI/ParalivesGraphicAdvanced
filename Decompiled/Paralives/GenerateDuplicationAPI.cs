using System;

public class GenerateDuplicationAPI : Attribute
{
	public string BasePath;

	public GenerateDuplicationAPI(string basePath = "")
	{
		BasePath = basePath;
	}
}
