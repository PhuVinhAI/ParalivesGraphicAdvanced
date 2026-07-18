using System.Collections.Generic;
using System.Linq;
using System.Text;

public class ManifestItem
{
	public string FieldName;

	public string Argument;

	public ManifestOperation Operation;

	public int Indendation;

	public ManifestItem Parent;

	public List<ManifestItem> Children = new List<ManifestItem>();

	public char OperationCode => Operation switch
	{
		ManifestOperation.Object => '#', 
		ManifestOperation.SetField => '=', 
		ManifestOperation.SetArrayElementByGUID => 'g', 
		ManifestOperation.SetArrayElementAtIndex => 'i', 
		ManifestOperation.SetArraySize => 's', 
		ManifestOperation.RemoveArrayElementAtIndex => '-', 
		ManifestOperation.RemoveArrayElementByGUID => '_', 
		ManifestOperation.AddArrayElement => '+', 
		ManifestOperation.AddArrayElementByGUID => '@', 
		ManifestOperation.SetDictionaryElementAtKey => '^', 
		_ => '!', 
	};

	public ManifestItem(ManifestOperation operation, int indentation, ManifestItem parent, string fieldName, string argument = "")
	{
		Operation = operation;
		FieldName = fieldName;
		Indendation = indentation;
		Parent = parent;
		Argument = argument;
	}

	public ManifestItem(string line)
	{
		Indendation = line.TakeWhile(char.IsWhiteSpace).Count();
		line = line.TrimStart();
		char operationCode = line[0];
		int num = line.IndexOf(':');
		if (num == -1)
		{
			FieldName = line.Substring(1);
			Argument = null;
		}
		else
		{
			FieldName = line.Substring(1, num - 1);
			Argument = line.Substring(num + 1);
		}
		Operation = GetOperationFromCode(operationCode);
	}

	public string ToString(int indent = -1)
	{
		if (indent == -1)
		{
			indent = Indendation;
		}
		string value = AssetManager.LineIndentations[indent];
		AssetManager.StringBuilder.Clear();
		if (Argument != null && Argument.Length > 0)
		{
			return AssetManager.StringBuilder.Append(value).Append(OperationCode).Append(FieldName)
				.Append(":")
				.Append(Argument)
				.ToString();
		}
		return AssetManager.StringBuilder.Append(value).Append(OperationCode).Append(FieldName)
			.ToString();
	}

	public void AddToStringBuilder(StringBuilder sb, int indent = -1)
	{
		if (indent == -1)
		{
			indent = Indendation;
		}
		string value = AssetManager.LineIndentations[indent];
		if (Argument != null && Argument.Length > 0)
		{
			sb.Append(value).Append(OperationCode).Append(FieldName)
				.Append(":")
				.Append(Argument)
				.Append(AssetManager.NewLine);
		}
		else
		{
			sb.Append(value).Append(OperationCode).Append(FieldName)
				.Append(AssetManager.NewLine);
		}
	}

	public ManifestOperation GetOperationFromCode(char operationCode)
	{
		return operationCode switch
		{
			'#' => ManifestOperation.Object, 
			'=' => ManifestOperation.SetField, 
			'g' => ManifestOperation.SetArrayElementByGUID, 
			'i' => ManifestOperation.SetArrayElementAtIndex, 
			's' => ManifestOperation.SetArraySize, 
			'-' => ManifestOperation.RemoveArrayElementAtIndex, 
			'_' => ManifestOperation.RemoveArrayElementByGUID, 
			'+' => ManifestOperation.AddArrayElement, 
			'@' => ManifestOperation.AddArrayElementByGUID, 
			'^' => ManifestOperation.SetDictionaryElementAtKey, 
			_ => ManifestOperation.Object, 
		};
	}
}
