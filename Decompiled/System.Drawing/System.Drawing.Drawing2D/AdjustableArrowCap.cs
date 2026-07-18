using Unity;

namespace System.Drawing.Drawing2D;

/// <summary>Represents an adjustable arrow-shaped line cap. This class cannot be inherited.</summary>
public sealed class AdjustableArrowCap : CustomLineCap
{
	/// <summary>Gets or sets whether the arrow cap is filled.</summary>
	/// <returns>This property is <see langword="true" /> if the arrow cap is filled; otherwise, <see langword="false" />.</returns>
	public bool Filled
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

	/// <summary>Gets or sets the height of the arrow cap.</summary>
	/// <returns>The height of the arrow cap.</returns>
	public float Height
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the number of units between the outline of the arrow cap and the fill.</summary>
	/// <returns>The number of units between the outline of the arrow cap and the fill of the arrow cap.</returns>
	public float MiddleInset
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the width of the arrow cap.</summary>
	/// <returns>The width, in units, of the arrow cap.</returns>
	public float Width
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(float);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Drawing2D.AdjustableArrowCap" /> class with the specified width and height. The arrow end caps created with this constructor are always filled.</summary>
	/// <param name="width">The width of the arrow.</param>
	/// <param name="height">The height of the arrow.</param>
	public AdjustableArrowCap(float width, float height)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Drawing2D.AdjustableArrowCap" /> class with the specified width, height, and fill property. Whether an arrow end cap is filled depends on the argument passed to the <paramref name="isFilled" /> parameter.</summary>
	/// <param name="width">The width of the arrow.</param>
	/// <param name="height">The height of the arrow.</param>
	/// <param name="isFilled">
	///   <see langword="true" /> to fill the arrow cap; otherwise, <see langword="false" />.</param>
	public AdjustableArrowCap(float width, float height, bool isFilled)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
