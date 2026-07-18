namespace System.Drawing.Printing;

/// <summary>Specifies a printer resolution.</summary>
[Serializable]
public enum PrinterResolutionKind
{
	/// <summary>Custom resolution.</summary>
	Custom = 0,
	/// <summary>Draft-quality resolution.</summary>
	Draft = -1,
	/// <summary>High resolution.</summary>
	High = -4,
	/// <summary>Low resolution.</summary>
	Low = -2,
	/// <summary>Medium resolution.</summary>
	Medium = -3
}
