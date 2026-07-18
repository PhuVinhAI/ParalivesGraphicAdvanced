using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Represents a collection of <see cref="T:System.CodeDom.CodeDirective" /> objects.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeDirectiveCollection : CollectionBase
{
	/// <summary>Gets or sets the <see cref="T:System.CodeDom.CodeDirective" /> object at the specified index in the collection.</summary>
	/// <param name="index">The index position to access.</param>
	/// <returns>The <see cref="T:System.CodeDom.CodeDirective" /> at the index position.</returns>
	/// <exception cref="T:System.ArgumentOutOfRangeException">
	///   <paramref name="index" /> is outside the valid range of index positions for the collection.</exception>
	public CodeDirective this[int index]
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDirectiveCollection" /> class.</summary>
	public CodeDirectiveCollection()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDirectiveCollection" /> class with the elements in the specified code directive collection.</summary>
	/// <param name="value">A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object with which to initialize the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public CodeDirectiveCollection(CodeDirectiveCollection value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDirectiveCollection" /> class with the code directive objects in the specified array.</summary>
	/// <param name="value">An array of <see cref="T:System.CodeDom.CodeDirective" /> objects with which to initialize the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public CodeDirectiveCollection(CodeDirective[] value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds the specified <see cref="T:System.CodeDom.CodeDirective" /> object to the collection.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeDirective" /> object to add.</param>
	/// <returns>The index position at which the new element was inserted.</returns>
	public int Add(CodeDirective value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Adds the contents of the specified <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object to the end of the collection.</summary>
	/// <param name="value">A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing the <see cref="T:System.CodeDom.CodeDirective" /> objects to add to the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public void AddRange(CodeDirectiveCollection value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Adds an array of <see cref="T:System.CodeDom.CodeDirective" /> objects to the end of the collection.</summary>
	/// <param name="value">An array of <see cref="T:System.CodeDom.CodeDirective" /> objects to add to the collection.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	public void AddRange(CodeDirective[] value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets a value indicating whether the collection contains the specified <see cref="T:System.CodeDom.CodeDirective" /> object.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeDirective" /> object to search for in the collection.</param>
	/// <returns>
	///   <see langword="true" /> if the collection contains the specified object; otherwise, <see langword="false" />.</returns>
	public bool Contains(CodeDirective value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Copies the contents of the collection to a one-dimensional array beginning at the specified index.</summary>
	/// <param name="array">An array of type <see cref="T:System.CodeDom.CodeDirective" /> that is the destination of the values copied from the collection.</param>
	/// <param name="index">The index in the array at which to begin inserting collection objects.</param>
	/// <exception cref="T:System.ArgumentException">The destination array is multidimensional.  
	///  -or-  
	///  The number of elements in the <see cref="T:System.CodeDom.CodeDirectiveCollection" /> is greater than the available space between the index of the target array specified by <paramref name="index" /> and the end of the target array.</exception>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="array" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentOutOfRangeException">
	///   <paramref name="index" /> is less than the target array's minimum index.</exception>
	public void CopyTo(CodeDirective[] array, int index)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the index in the collection of the specified <see cref="T:System.CodeDom.CodeDirective" /> object, if it exists in the collection.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeDirective" /> object to locate in the collection.</param>
	/// <returns>The index position in the collection of the specified object, if found; otherwise, -1.</returns>
	public int IndexOf(CodeDirective value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(int);
	}

	/// <summary>Inserts the specified <see cref="T:System.CodeDom.CodeDirective" /> object into the collection at the specified index.</summary>
	/// <param name="index">The zero-based index position where the specified object should be inserted.</param>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeDirective" /> object to insert.</param>
	/// <exception cref="T:System.ArgumentOutOfRangeException">
	///   <paramref name="index" /> is less than 0.  
	/// -or-  
	/// <paramref name="index" /> is greater than <see cref="P:System.Collections.CollectionBase.Count" />.</exception>
	public void Insert(int index, CodeDirective value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Removes the specified <see cref="T:System.CodeDom.CodeDirective" /> object from the collection.</summary>
	/// <param name="value">The <see cref="T:System.CodeDom.CodeDirective" /> object to remove from the collection.</param>
	/// <exception cref="T:System.ArgumentException">The specified object is not found in the collection.</exception>
	public void Remove(CodeDirective value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
