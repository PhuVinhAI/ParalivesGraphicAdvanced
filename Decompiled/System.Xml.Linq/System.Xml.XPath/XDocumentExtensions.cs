using System.ComponentModel;
using System.Xml.Linq;
using Unity;

namespace System.Xml.XPath;

/// <summary>Extends the <see cref="T:System.Xml.Linq.XDocument" /> class by providing a method for navigating and editing an XML node.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class XDocumentExtensions
{
	/// <summary>Returns an accessor that allows you to navigate and edit the specified <see cref="T:System.Xml.Linq.XNode" />.</summary>
	/// <param name="node">The XML node to navigate.</param>
	/// <returns>An interface that provides an accessor to the <see cref="T:System.Xml.XPath.XPathNavigator" /> class.</returns>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static IXPathNavigable ToXPathNavigable(this XNode node)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
