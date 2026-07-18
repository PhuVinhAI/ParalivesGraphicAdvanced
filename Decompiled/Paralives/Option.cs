public readonly struct Option<T>
{
	private readonly bool _isSome;

	private readonly T _value;

	public static Option<T> None => default(Option<T>);

	public bool IsSomeValue => _isSome;

	public bool IsNone => !_isSome;

	public static Option<T> Some(T value)
	{
		return new Option<T>(value);
	}

	private Option(T value)
	{
		_value = value;
		_isSome = true;
	}

	public bool IsSome(out T value)
	{
		value = _value;
		return _isSome;
	}

	public override string ToString()
	{
		T value;
		T val;
		object obj;
		if (_isSome)
		{
			value = _value;
			ref T reference = ref value;
			val = default(T);
			if (val == null)
			{
				val = reference;
				reference = ref val;
				if (val == null)
				{
					obj = null;
					goto IL_0045;
				}
			}
			obj = reference.ToString();
			goto IL_0045;
		}
		value = _value;
		ref T reference2 = ref value;
		val = default(T);
		object obj2;
		if (val == null)
		{
			val = reference2;
			reference2 = ref val;
			if (val == null)
			{
				obj2 = null;
				goto IL_0092;
			}
		}
		obj2 = reference2.GetType().ToString();
		goto IL_0092;
		IL_0045:
		return "Option(" + (string)obj + ")";
		IL_0092:
		return "Option<" + (string)obj2 + ">.None";
	}

	public static explicit operator Option<T>(T value)
	{
		return new Option<T>(value);
	}
}
