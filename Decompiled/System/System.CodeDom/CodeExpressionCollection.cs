using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a collection of <see cref="T:System.CodeDom.CodeExpression" /> objects.</summary>
[Serializable]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[ComVisible(true)]
public class CodeExpressionCollection : CollectionBase
{
	/// <summary>Gets or sets the <see cref="T:System.CodeDom.CodeExpression" /> object at the specified index in the collection.</summary>
	/// <param name="index">The zero-based index of the collection to access.</param>
	/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> object at each valid index.</returns>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="index" /> parameter is outside the valid range of indexes for the collection.</exception>
	public CodeExpression this[int index]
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionCollection" /> class.</summary>
	public CodeExpressionCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionCollection" /> class containing the elements of the specified source collection.</summary>
	/// <param name="value">A <see cref="T:System.CodeDom.CodeExpressionCollection" /> with which to initialize the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public CodeExpressionCollection(CodeExpressionCollection value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionCollection" /> class containing the specified array of <see cref="T:System.CodeDom.CodeExpression" /> objects.</summary>
	/// <param name="value">An array of <see cref="T:System.CodeDom.CodeExpression" /> objects with which to initialize the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">One or more objects in the array are <see langword="null" />.</exception>
	public CodeExpressionCollection(CodeExpression[] value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds the specified <see cref="T:System.CodeDom.CodeExpression" /> object to the collection.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeExpression" /> object to add.</param>
	/// <returns>The index at which the new element was inserted.</returns>
	public int Add(CodeExpression value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Copies the contents of another <see cref="T:System.CodeDom.CodeExpressionCollection" /> object to the end of the collection.</summary>
	/// <param name="value">A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that contains the objects to add to the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public void AddRange(CodeExpressionCollection value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Copies the elements of the specified array to the end of the collection.</summary>
	/// <param name="value">An array of type <see cref="T:System.CodeDom.CodeExpression" /> that contains the objects to add to the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public void AddRange(CodeExpression[] value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets a value that indicates whether the collection contains the specified <see cref="T:System.CodeDom.CodeExpression" /> object.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeExpression" /> object to locate in the collection.</param>
	/// <returns>
	///   <see langword="true" /> if the collection contains the specified object; otherwise, <see langword="false" />.</returns>
	public bool Contains(CodeExpression value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Copies the collection objects to a one-dimensional <see cref="T:System.Array" /> instance beginning at the specified index.</summary>
	/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from the collection.</param>
	/// <param name="index">The index of the array at which to begin inserting.</param>
	/// <exception cref="T:System.ArgumentException">The destination array is multidimensional.  
	///  -or-  
	///  The number of elements in the <see cref="T:System.CodeDom.CodeExpressionCollection" /> is greater than the available space between the index of the target array specified by the <paramref name="index" /> parameter and the end of the target array.</exception>
	/// <exception cref="T:System.ArgumentNullException">The <paramref name="array" /> parameter is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="index" /> parameter is less than the target array's minimum index.</exception>
	public void CopyTo(CodeExpression[] array, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the index of the specified <see cref="T:System.CodeDom.CodeExpression" /> object in the collection, if it exists in the collection.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeExpression" /> object to locate in the collection.</param>
	/// <returns>The index of the specified object, if found, in the collection; otherwise, -1.</returns>
	public int IndexOf(CodeExpression value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Inserts the specified <see cref="T:System.CodeDom.CodeExpression" /> object into the collection at the specified index.</summary>
	/// <param name="index">The zero-based index where the specified object should be inserted.</param>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeExpression" /> object to insert.</param>
	public void Insert(int index, CodeExpression value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the specified <see cref="T:System.CodeDom.CodeExpression" /> object from the collection.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeExpression" /> object to remove from the collection.</param>
	/// <exception cref="T:System.ArgumentException">The specified object is not found in the collection.</exception>
	public void Remove(CodeExpression value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
