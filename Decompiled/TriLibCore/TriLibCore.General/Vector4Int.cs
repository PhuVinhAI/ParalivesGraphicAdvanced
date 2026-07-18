using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TriLibCore.General;

public struct Vector4Int(int x, int y, int z, int w) : IList<int>, ICollection<int>, IEnumerable<int>, IEnumerable
{
	public int x = x;

	public int y = y;

	public int z = z;

	public int w = w;

	public int Count => 4;

	public bool IsReadOnly => false;

	public int this[int index]
	{
		get
		{
			return index switch
			{
				0 => x, 
				1 => y, 
				2 => z, 
				3 => w, 
				_ => throw new IndexOutOfRangeException(), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				x = value;
				break;
			case 1:
				y = value;
				break;
			case 2:
				z = value;
				break;
			case 3:
				w = value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public IEnumerator<int> GetEnumerator()
	{
		throw new NotImplementedException();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(int item)
	{
		throw new NotImplementedException();
	}

	public void Clear()
	{
		throw new NotImplementedException();
	}

	public bool Contains(int item)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(int[] array, int arrayIndex)
	{
		throw new NotImplementedException();
	}

	public bool Remove(int item)
	{
		throw new NotImplementedException();
	}

	public int IndexOf(int item)
	{
		throw new NotImplementedException();
	}

	public void Insert(int index, int item)
	{
		throw new NotImplementedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotImplementedException();
	}

	public static explicit operator Vector4Int(Vector2 b)
	{
		return new Vector4Int((int)b.x, (int)b.y, 0, 0);
	}

	public static explicit operator Vector4Int(Vector3 b)
	{
		return new Vector4Int((int)b.x, (int)b.y, (int)b.z, 0);
	}

	public static explicit operator Vector4Int(Vector4 b)
	{
		return new Vector4Int((int)b.x, (int)b.y, (int)b.z, (int)b.w);
	}

	public static explicit operator Vector4Int(Color b)
	{
		return new Vector4Int((int)b.r, (int)b.g, (int)b.b, (int)b.a);
	}

	public static implicit operator Vector2(Vector4Int b)
	{
		return new Vector2(b.x, b.y);
	}

	public static implicit operator Vector3(Vector4Int b)
	{
		return new Vector3(b.x, b.y, b.z);
	}

	public static implicit operator Vector4(Vector4Int b)
	{
		return new Vector4(b.x, b.y, b.z, b.w);
	}

	public static implicit operator Color(Vector4Int b)
	{
		return new Color(b.x, b.y, b.z, b.w);
	}
}
