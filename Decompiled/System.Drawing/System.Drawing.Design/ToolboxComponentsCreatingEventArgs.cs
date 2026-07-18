using System.ComponentModel.Design;
using System.Security.Permissions;
using Unity;

namespace System.Drawing.Design;

/// <summary>Provides data for the <see cref="E:System.Drawing.Design.ToolboxItem.ComponentsCreating" /> event that occurs when components are added to the toolbox.</summary>
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ToolboxComponentsCreatingEventArgs : EventArgs
{
	/// <summary>Gets or sets an instance of the <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that made the request to create toolbox components.</summary>
	/// <returns>The <see cref="T:System.ComponentModel.Design.IDesignerHost" /> that made the request to create toolbox components, or <see langword="null" /> if no designer host was provided to the toolbox item.</returns>
	public IDesignerHost DesignerHost
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.Drawing.Design.ToolboxComponentsCreatingEventArgs" /> class.</summary>
	/// <param name="host">The designer host that is making the request.</param>
	public ToolboxComponentsCreatingEventArgs(IDesignerHost host)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
