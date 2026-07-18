using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents an expression that creates an array.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeArrayCreateExpression : CodeExpression
{
	/// <summary>Gets or sets the type of array to create.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of the array.</returns>
	public CodeTypeReference CreateType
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

	/// <summary>Gets the initializers with which to initialize the array.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the initialization values.</returns>
	public CodeExpressionCollection Initializers
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the number of indexes in the array.</summary>
	/// <returns>The number of indexes in the array.</returns>
	public int Size
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the expression that indicates the size of the array.</summary>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the size of the array.</returns>
	public CodeExpression SizeExpression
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class.</summary>
	public CodeArrayCreateExpression()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and code expression indicating the number of indexes for the array.</summary>
	/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> indicating the data type of the array to create.</param>
	/// <param name="size">An expression that indicates the number of indexes of the array to create.</param>
	public CodeArrayCreateExpression(CodeTypeReference createType, CodeExpression size)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and initialization expressions.</summary>
	/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the array to create.</param>
	/// <param name="initializers">An array of expressions to use to initialize the array.</param>
	public CodeArrayCreateExpression(CodeTypeReference createType, CodeExpression[] initializers)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and number of indexes for the array.</summary>
	/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> indicating the data type of the array to create.</param>
	/// <param name="size">The number of indexes of the array to create.</param>
	public CodeArrayCreateExpression(CodeTypeReference createType, int size)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type name and code expression indicating the number of indexes for the array.</summary>
	/// <param name="createType">The name of the data type of the array to create.</param>
	/// <param name="size">An expression that indicates the number of indexes of the array to create.</param>
	public CodeArrayCreateExpression(string createType, CodeExpression size)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type name and initializers.</summary>
	/// <param name="createType">The name of the data type of the array to create.</param>
	/// <param name="initializers">An array of expressions to use to initialize the array.</param>
	public CodeArrayCreateExpression(string createType, CodeExpression[] initializers)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type name and number of indexes for the array.</summary>
	/// <param name="createType">The name of the data type of the array to create.</param>
	/// <param name="size">The number of indexes of the array to create.</param>
	public CodeArrayCreateExpression(string createType, int size)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and code expression indicating the number of indexes for the array.</summary>
	/// <param name="createType">The data type of the array to create.</param>
	/// <param name="size">An expression that indicates the number of indexes of the array to create.</param>
	public CodeArrayCreateExpression(Type createType, CodeExpression size)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and initializers.</summary>
	/// <param name="createType">The data type of the array to create.</param>
	/// <param name="initializers">An array of expressions to use to initialize the array.</param>
	public CodeArrayCreateExpression(Type createType, CodeExpression[] initializers)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and number of indexes for the array.</summary>
	/// <param name="createType">The data type of the array to create.</param>
	/// <param name="size">The number of indexes of the array to create.</param>
	public CodeArrayCreateExpression(Type createType, int size)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
