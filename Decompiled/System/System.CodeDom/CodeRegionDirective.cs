using System.Runtime.InteropServices;
using Unity;

namespace System.CodeDom;

/// <summary>Specifies the name and mode for a code region.</summary>
[Serializable]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class CodeRegionDirective : CodeDirective
{
	/// <summary>Gets or sets the mode for the region directive.</summary>
	/// <returns>One of the <see cref="T:System.CodeDom.CodeRegionMode" /> values. The default is <see cref="F:System.CodeDom.CodeRegionMode.None" />.</returns>
	public CodeRegionMode RegionMode
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(CodeRegionMode);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets or sets the name of the region.</summary>
	/// <returns>The name of the region.</returns>
	public string RegionText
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

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeRegionDirective" /> class with default values.</summary>
	public CodeRegionDirective()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeRegionDirective" /> class, specifying its mode and name.</summary>
	/// <param name="regionMode">One of the <see cref="T:System.CodeDom.CodeRegionMode" /> values.</param>
	/// <param name="regionText">The name for the region.</param>
	public CodeRegionDirective(CodeRegionMode regionMode, string regionText)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
