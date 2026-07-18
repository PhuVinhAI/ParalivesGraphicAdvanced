using System;

public class Result
{
	public readonly bool Success;

	public readonly string Error;

	public bool Failure => !Success;

	protected Result(bool success, string error)
	{
		Success = success;
		Error = error;
	}

	public static Result Ok()
	{
		return new Result(success: true, string.Empty);
	}

	public static Result Fail(string message)
	{
		return new Result(success: false, message);
	}

	public Result CombineWith(Result otherResult)
	{
		bool success = Success;
		bool success2 = otherResult.Success;
		if (success)
		{
			if (success2)
			{
				return Ok();
			}
			return otherResult;
		}
		if (success2)
		{
			return this;
		}
		return Fail(Error + "\n" + otherResult.Error);
	}

	public Result OnError(Action<string> action)
	{
		if (Success)
		{
			return this;
		}
		action(Error);
		return this;
	}
}
public class Result<T> : Result
{
	private readonly T _value;

	public Result(T value, bool sucess, string error)
		: base(sucess, error)
	{
		_value = value;
	}

	public Result OnSuccess(Action<T> action)
	{
		if (base.Failure)
		{
			return this;
		}
		action(_value);
		return Result.Ok();
	}

	public Result<T> OnSuccess(Func<T, Result<T>> func)
	{
		if (base.Failure)
		{
			return this;
		}
		return func(_value);
	}

	public Result<TOther> OnSuccess<TOther>(Func<T, Result<TOther>> func)
	{
		if (base.Failure)
		{
			return Result<TOther>.Fail(Error);
		}
		return func(_value);
	}

	public bool IsSuccess(out T value)
	{
		value = _value;
		return Success;
	}

	public new static Result<T> Fail(string message)
	{
		return new Result<T>(default(T), sucess: false, message);
	}

	public static Result<T> Ok(T value)
	{
		return new Result<T>(value, sucess: true, string.Empty);
	}

	public static implicit operator Result<T>(T value)
	{
		return Ok(value);
	}
}
