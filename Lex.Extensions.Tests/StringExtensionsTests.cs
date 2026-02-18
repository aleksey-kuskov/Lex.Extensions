namespace Lex.Extensions.Tests;

public class StringExtensionsTests
{
	[Theory]
	[InlineData(null, true)]
	[InlineData("", true)]
	[InlineData(" ", false)]
	[InlineData("a", false)]
	public void IsNullOrEmpty(string? value, bool expected)
	{
		var result = value.IsNullOrEmpty();
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(null, true)]
	[InlineData("", true)]
	[InlineData(" ", true)]
	[InlineData("  ", true)]
	[InlineData("\t", true)]
	[InlineData("a", false)]
	[InlineData(" a", false)]
	public void IsNullOrWhitespace(string? value, bool expected)
	{
		var result = value.IsNullOrWhitespace();
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(null, false)]
	[InlineData("", false)]
	[InlineData(" ", true)]
	[InlineData("a", true)]
	public void IsNotEmpty(string? value, bool expected)
	{
		var result = value.IsNotEmpty();
		Assert.Equal(expected, result);
	}

	[Fact]
	public void TruncateException()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() => "a".Truncate(-1));
	}

	[Theory]
	[InlineData(null, 1, null)]
	[InlineData("", 1, "")]
	[InlineData("a", 0, "")]
	[InlineData("a", 1, "a")]
	[InlineData("a", 2, "a")]
	[InlineData("a", 3, "a")]
	[InlineData("ab", 1, "a")]
	[InlineData("abc", 2, "ab")]
	public void Truncate(string? value, int maxLength, string? expected)
	{
		var result = value.Truncate(maxLength);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(null, null, null)]
	[InlineData(null, "", "")]
	[InlineData(null, "a", "a")]
	[InlineData("", "a", "a")]
	[InlineData(" ", "a", " ")]
	[InlineData("a", null, "a")]
	[InlineData("a", "b", "a")]
	public void IfEmptyThen(string? value1, string? value2, string? expected)
	{
		var result = value1.IfEmptyThen(value2);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(null, null, true)]
	[InlineData("", "", true)]
	[InlineData("", null, false)]
	[InlineData("a", "a", true)]
	[InlineData("a", "b", false)]
	[InlineData("b", "a", false)]
	public void EqualsIgnoringCase(string? value1, string? value2, bool expected)
	{
		var result = value1.EqualsIgnoringCase(value2);
		Assert.Equal(expected, result);
	}
}