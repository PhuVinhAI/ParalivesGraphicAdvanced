using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a comment.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeComment : CodeObject
{
	/// <summary>Gets or sets a value that indicates whether the comment is a documentation comment.</summary>
	/// <returns>
	///   <see langword="true" /> if the comment is a documentation comment; otherwise, <see langword="false" />.</returns>
	public bool DocComment
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the text of the comment.</summary>
	/// <returns>A string containing the comment text.</returns>
	public string Text
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class.</summary>
	public CodeComment()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class with the specified text as contents.</summary>
	/// <param name="text">The contents of the comment.</param>
	public CodeComment(string text)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class using the specified text and documentation comment flag.</summary>
	/// <param name="text">The contents of the comment.</param>
	/// <param name="docComment">
	///   <see langword="true" /> if the comment is a documentation comment; otherwise, <see langword="false" />.</param>
	public CodeComment(string text, bool docComment)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
