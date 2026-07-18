using System.Text;

public class LogStringBuilder
{
	private readonly StringBuilder _stringBuilder = new StringBuilder();

	public int TabLevel { get; set; }

	public LogStringBuilder Parent { get; private set; }

	public void AppendLine(string line)
	{
		line = new string('\t', TabLevel) + line;
		if (Parent != null)
		{
			LogStringBuilder parent = Parent;
			while (parent.Parent != null)
			{
				parent = parent.Parent;
			}
			parent.AppendLine(line);
		}
		else
		{
			_stringBuilder.AppendLine(line);
		}
	}

	public void Append(string text)
	{
		text = new string('\t', TabLevel) + text;
		if (Parent != null)
		{
			LogStringBuilder parent = Parent;
			while (parent.Parent != null)
			{
				parent = parent.Parent;
			}
			parent.Append(text);
		}
		else
		{
			_stringBuilder.Append(text);
		}
	}

	public override string ToString()
	{
		return _stringBuilder.ToString();
	}

	public LogStringBuilder ForSubFunction()
	{
		return new LogStringBuilder
		{
			Parent = this,
			TabLevel = TabLevel + 1
		};
	}

	public void Clear()
	{
		_stringBuilder.Clear();
	}
}
