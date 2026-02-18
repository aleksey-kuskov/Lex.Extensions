using System;

namespace Lex.Extensions
{
	public static class StringExtensions
	{
		/// <summary>
		/// Is string null or empty
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool IsNullOrEmpty(this string value)
		{
			return string.IsNullOrEmpty(value);
		}

		/// <summary>
		/// Is string null or whitespace
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool IsNullOrWhitespace(this string value)
		{
			return string.IsNullOrWhiteSpace(value);
		}

		/// <summary>
		/// Is string not empty
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		public static bool IsNotEmpty(this string value)
		{
			return !string.IsNullOrEmpty(value);
		}

		/// <summary>
		/// Truncate a string to a maximum specified length
		/// </summary>
		/// <param name="value"></param>
		/// <param name="maxLength"></param>
		/// <returns></returns>
		public static string Truncate(this string value, int maxLength)
		{
			if (maxLength < 0)
				throw new ArgumentOutOfRangeException(nameof(maxLength));
			
			if (value == null)
				return null;

			return value.Length < maxLength
				? value
				: value.Substring(0, maxLength);
		}

		/// <summary>
		/// If null or empty returns <paramref name="replacement"/> else itself
		/// </summary>
		/// <param name="value"></param>
		/// <param name="replacement"></param>
		/// <returns></returns>
		public static string IfEmptyThen(this string value, string replacement)
		{
			return string.IsNullOrEmpty(value)
				? replacement
				: value;
		}

		/// <summary>
		/// Check if strings are equal using ordinal (binary) sort rules and ignoring the case of the strings
		/// </summary>
		/// <param name="value1"></param>
		/// <param name="value2"></param>
		/// <returns></returns>
		public static bool EqualsIgnoringCase(this string value1, string value2)
		{
			return string.Compare(value1, value2, StringComparison.OrdinalIgnoreCase) == 0;
		}
	}
}