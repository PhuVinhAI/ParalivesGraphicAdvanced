using System.ComponentModel;
using System.Security;
using System.Text;
using Unity;

namespace System;

/// <summary>Provides extension methods to work with string normalization.</summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class StringNormalizationExtensions
{
	/// <summary>Indicates whether the specified string is in Unicode normalization form C.</summary>
	/// <param name="value">A string.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="value" /> is in normalization form C; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="value" /> contains invalid Unicode characters.</exception>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static bool IsNormalized(this string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Indicates whether a string is in a specified Unicode normalization form.</summary>
	/// <param name="value">A string.</param>
	/// <param name="normalizationForm">A Unicode normalization form.</param>
	/// <returns>
	///   <see langword="true" /> if <paramref name="value" /> is in normalization form <paramref name="normalizationForm" />; otherwise, <see langword="false" />.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="value" /> contains invalid Unicode characters.</exception>
	[SecurityCritical]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static bool IsNormalized(this string value, NormalizationForm normalizationForm)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Normalizes a string to a Unicode normalization form C.</summary>
	/// <param name="value">The string to normalize.</param>
	/// <returns>A new string whose textual value is the same as <paramref name="value" /> but whose binary representation is in Unicode normalization form C.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="value" /> contains invalid Unicode characters.</exception>
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static string Normalize(this string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Normalizes a string to the specified Unicode normalization form.</summary>
	/// <param name="value">The string to normalize.</param>
	/// <param name="normalizationForm">The Unicode normalization form.</param>
	/// <returns>A new string whose textual value is the same as <paramref name="value" /> but whose binary representation is in the <paramref name="normalizationForm" /> normalization form.</returns>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="value" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="value" /> contains invalid Unicode characters.</exception>
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SecurityCritical]
	public static string Normalize(this string value, NormalizationForm normalizationForm)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}
}
