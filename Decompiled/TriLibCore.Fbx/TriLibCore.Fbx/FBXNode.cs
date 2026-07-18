using System.Collections;
using System.Collections.Generic;

namespace TriLibCore.Fbx;

public struct FBXNode : IEnumerable<FBXNode>, IEnumerable
{
	public string Name;

	public FBXProperties Properties;

	public int NodesCount;

	public int NameHashCode;

	public int NextNodeIndex;

	public int FirstNodeIndex;

	private readonly FBXProcessor _processor;

	public bool Valid => Name != null;

	public FBXNode(FBXProcessor processor, string name, FBXProperties properties, int nodesCount)
	{
		_processor = processor;
		Name = name;
		NameHashCode = Name.GetHashCode();
		Properties = properties;
		NodesCount = nodesCount;
		NextNodeIndex = -1;
		FirstNodeIndex = -1;
	}

	public FBXNode GetNodeByName(string name)
	{
		if (FirstNodeIndex != -1)
		{
			int hashCode = name.GetHashCode();
			FBXNode node = _processor.GetNode(FirstNodeIndex);
			while (node.Valid)
			{
				if (node.NameHashCode == hashCode)
				{
					return node;
				}
				node = _processor.GetNode(node.NextNodeIndex);
			}
		}
		return default(FBXNode);
	}

	public IEnumerable<FBXNode> GetNodesByName(string name)
	{
		if (FirstNodeIndex == -1)
		{
			yield break;
		}
		int nameHashCode = name.GetHashCode();
		FBXNode node = _processor.GetNode(FirstNodeIndex);
		while (node.Valid)
		{
			if (node.NameHashCode == nameHashCode)
			{
				yield return node;
			}
			node = _processor.GetNode(node.NextNodeIndex);
		}
	}

	public IEnumerator<FBXNode> GetEnumerator()
	{
		if (FirstNodeIndex != -1)
		{
			FBXNode node = _processor.GetNode(FirstNodeIndex);
			while (node.Valid)
			{
				yield return node;
				node = _processor.GetNode(node.NextNodeIndex);
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
