using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Linq.Expressions;
using System.Linq.Expressions.Compiler;
using Unity;

namespace System.Runtime.CompilerServices;

/// <summary>Contains helper methods called from dynamically generated methods.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
[DebuggerStepThrough]
public static class RuntimeOps
{
	internal sealed class MergedRuntimeVariables : IRuntimeVariables
	{
		private readonly IRuntimeVariables _first;

		private readonly IRuntimeVariables _second;

		private readonly int[] _indexes;

		public int Count => _indexes.Length;

		public object this[int index]
		{
			get
			{
				index = _indexes[index];
				if (index < 0)
				{
					return _second[-1 - index];
				}
				return _first[index];
			}
			set
			{
				index = _indexes[index];
				if (index >= 0)
				{
					_first[index] = value;
				}
				else
				{
					_second[-1 - index] = value;
				}
			}
		}

		internal MergedRuntimeVariables(IRuntimeVariables first, IRuntimeVariables second, int[] indexes)
		{
			_first = first;
			_second = second;
			_indexes = indexes;
		}
	}

	private sealed class EmptyRuntimeVariables : IRuntimeVariables
	{
		int IRuntimeVariables.Count => 0;

		object IRuntimeVariables.this[int index]
		{
			get
			{
				throw new IndexOutOfRangeException();
			}
			set
			{
				throw new IndexOutOfRangeException();
			}
		}
	}

	private sealed class RuntimeVariableList : IRuntimeVariables
	{
		private readonly object[] _data;

		private readonly long[] _indexes;

		public int Count => _indexes.Length;

		public object this[int index]
		{
			get
			{
				return GetStrongBox(index).Value;
			}
			set
			{
				GetStrongBox(index).Value = value;
			}
		}

		internal RuntimeVariableList(object[] data, long[] indexes)
		{
			_data = data;
			_indexes = indexes;
		}

		private IStrongBox GetStrongBox(int index)
		{
			long num = _indexes[index];
			object[] array = _data;
			for (int num2 = (int)(num >> 32); num2 > 0; num2--)
			{
				array = HoistedLocals.GetParent(array);
			}
			return (IStrongBox)array[(int)num];
		}
	}

	internal sealed class RuntimeVariables : IRuntimeVariables
	{
		private readonly IStrongBox[] _boxes;

		int IRuntimeVariables.Count => _boxes.Length;

		object IRuntimeVariables.this[int index]
		{
			get
			{
				return _boxes[index].Value;
			}
			set
			{
				_boxes[index].Value = value;
			}
		}

		internal RuntimeVariables(IStrongBox[] boxes)
		{
			_boxes = boxes;
		}
	}

	/// <summary>Gets the value of an item in an expando object.</summary>
	/// <param name="expando">The expando object.</param>
	/// <param name="indexClass">The class of the expando object.</param>
	/// <param name="index">The index of the member.</param>
	/// <param name="name">The name of the member.</param>
	/// <param name="ignoreCase">true if the name should be matched ignoring case; false otherwise.</param>
	/// <param name="value">The out parameter containing the value of the member.</param>
	/// <returns>True if the member exists in the expando object, otherwise false.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static bool ExpandoTryGetValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase, out object value)
	{
		return expando.TryGetValue(indexClass, index, name, ignoreCase, out value);
	}

	/// <summary>Sets the value of an item in an expando object.</summary>
	/// <param name="expando">The expando object.</param>
	/// <param name="indexClass">The class of the expando object.</param>
	/// <param name="index">The index of the member.</param>
	/// <param name="value">The value of the member.</param>
	/// <param name="name">The name of the member.</param>
	/// <param name="ignoreCase">true if the name should be matched ignoring case; false otherwise.</param>
	/// <returns>Returns the index for the set member.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static object ExpandoTrySetValue(ExpandoObject expando, object indexClass, int index, object value, string name, bool ignoreCase)
	{
		expando.TrySetValue(indexClass, index, value, name, ignoreCase, add: false);
		return value;
	}

	/// <summary>Deletes the value of an item in an expando object.</summary>
	/// <param name="expando">The expando object.</param>
	/// <param name="indexClass">The class of the expando object.</param>
	/// <param name="index">The index of the member.</param>
	/// <param name="name">The name of the member.</param>
	/// <param name="ignoreCase">true if the name should be matched ignoring case; false otherwise.</param>
	/// <returns>true if the item was successfully removed; otherwise, false.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static bool ExpandoTryDeleteValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase)
	{
		return expando.TryDeleteValue(indexClass, index, name, ignoreCase, ExpandoObject.Uninitialized);
	}

	/// <summary>Checks the version of the Expando object.</summary>
	/// <param name="expando">The Expando object.</param>
	/// <param name="version">The version to check.</param>
	/// <returns>Returns true if the version is equal; otherwise, false.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static bool ExpandoCheckVersion(ExpandoObject expando, object version)
	{
		return expando.Class == version;
	}

	/// <summary>Promotes an Expando object from one class to a new class.</summary>
	/// <param name="expando">The Expando object.</param>
	/// <param name="oldClass">The old class of the Expando object.</param>
	/// <param name="newClass">The new class of the Expando object.</param>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void ExpandoPromoteClass(ExpandoObject expando, object oldClass, object newClass)
	{
		expando.PromoteClass(oldClass, newClass);
	}

	/// <summary>Creates an interface that can be used to modify closed over variables at runtime.</summary>
	/// <param name="data">The closure array.</param>
	/// <param name="indexes">An array of indicies into the closure array where variables are found.</param>
	/// <returns>An interface to access variables.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IRuntimeVariables CreateRuntimeVariables(object[] data, long[] indexes)
	{
		return new RuntimeVariableList(data, indexes);
	}

	/// <summary>Creates an interface that can be used to modify closed over variables at runtime.</summary>
	/// <returns>An interface to access variables.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IRuntimeVariables CreateRuntimeVariables()
	{
		return new EmptyRuntimeVariables();
	}

	/// <summary>Combines two runtime variable lists and returns a new list.</summary>
	/// <param name="first">The first list.</param>
	/// <param name="second">The second list.</param>
	/// <param name="indexes">The index array indicating which list to get variables from.</param>
	/// <returns>The merged runtime variables.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IRuntimeVariables MergeRuntimeVariables(IRuntimeVariables first, IRuntimeVariables second, int[] indexes)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Quotes the provided expression tree.</summary>
	/// <param name="expression">The expression to quote.</param>
	/// <param name="hoistedLocals">The hoisted local state provided by the compiler.</param>
	/// <param name="locals">The actual hoisted local values.</param>
	/// <returns>The quoted expression.</returns>
	[Obsolete("do not use this method", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static Expression Quote(Expression expression, object hoistedLocals, object[] locals)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
