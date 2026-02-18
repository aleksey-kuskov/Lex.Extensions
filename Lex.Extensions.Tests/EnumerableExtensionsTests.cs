using System.Collections.Generic;

namespace Lex.Extensions.Tests;

public class EnumerableExtensionsTests
{
	[Theory]
	[InlineData(false, null, null)]
	[InlineData(false, "a", null)]
	[InlineData(true, null, new string?[] { null })]
	[InlineData(false, null, new[] { "a", "b" })]
	[InlineData(false, "", new[] { "a", "b" })]
	[InlineData(false, "c", new[] { "a", "b" })]
	[InlineData(true, "b", new[] { "a", "b" })]
	public void IsIn(bool expected, string? value, IEnumerable<string?>? collection)
	{
		var result = value.IsIn(collection);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(false, null)]
	[InlineData(false, "a")]
	[InlineData(true, "a", "a")]
	[InlineData(true, null, "a", null)]
	[InlineData(true, "b", "a", "b")]
	public void IsInParams(bool expected, string? value, params string?[] collection)
	{
		var result = value.IsIn(collection);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(true, null, null)]
	[InlineData(true, "a", null)]
	[InlineData(false, null, new string?[] { null })]
	[InlineData(true, null, new[] { "a", "b" })]
	[InlineData(true, "", new[] { "a", "b" })]
	[InlineData(true, "c", new[] { "a", "b" })]
	[InlineData(false, "b", new[] { "a", "b" })]
	public void IsNotIn(bool expected, string? value, IEnumerable<string?>? collection)
	{
		var result = value.IsNotIn(collection);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(true, null)]
	[InlineData(true, "a")]
	[InlineData(false, "a", "a")]
	[InlineData(false, null, "a", null)]
	[InlineData(false, "b", "a", "b")]
	public void IsNotInParams(bool expected, string? value, params string?[] collection)
	{
		var result = value.IsNotIn(collection);
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(false, null, null)]
	[InlineData(false, null, new string?[] { })]
	[InlineData(false, new string?[] { }, null)]
	[InlineData(false, new[] { "c" }, new[] { "a", "b" })]
	[InlineData(true, new[] { "b", "a" }, new[] { "a", "b", "c" })]
	[InlineData(true, new[] { "c", null }, new[] { "a", null, "c" })]
	public void AreAllIn(bool expected, IEnumerable<string?>? values, IEnumerable<string?>? collection)
	{
		var result = values.AreAllIn(collection);
		Assert.Equal(expected, result);
	}

	[Fact]
	public void SelectMany()
	{
		var result = EnumerableExtensions.SelectMany(["a", "b"], ["c"], null, ["d", null, "e"]);
		Assert.Equal(["a", "b", "c", "d", "e"], result);
	}

	[Theory]
	[InlineData(false, null)]
	[InlineData(false, new string?[0])]
	[InlineData(true, new[] { "a" })]
	public void NotNullAny(bool expected, IEnumerable<string?>? values)
	{
		var result = values.IsNotNullAny();
		Assert.Equal(expected, result);
	}

	[Theory]
	[InlineData(false, null, null)]
	[InlineData(false, "a", new string?[0])]
	[InlineData(false, null, new[] { "a" })]
	[InlineData(true, "b", new[] { "a", "b" })]
	[InlineData(true, null, new[] { "a", null, "b" })]
	public void NotNullAny_with_predicate(bool expected, string? withValue, IEnumerable<string?>? values)
	{
		var result = values.IsNotNullAny(value => value == withValue);
		Assert.Equal(expected, result);
	}
}