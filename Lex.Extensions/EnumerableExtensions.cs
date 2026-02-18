using System;
using System.Collections.Generic;
using System.Linq;

namespace Lex.Extensions
{
	public static class EnumerableExtensions
	{
		/// <summary>
		/// Determines whether the specified value is in the specified collection
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="value"></param>
		/// <param name="collection"></param>
		/// <returns></returns>
		public static bool IsIn<T>(this T value, IEnumerable<T> collection)
		{
			if (collection == null)
				return false;

			if (value == null)
				return collection.Any(item => item == null);
			
			return collection.Any(item => item.Equals(value));
		}

		/// <summary>
		/// Determines whether the specified value is in the specified collection
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="value"></param>
		/// <param name="collection"></param>
		/// <returns></returns>
		public static bool IsIn<T>(this T value, params T[] collection)
		{
			if (value == null)
				return collection.Any(item => item == null);
			
			return collection.Any(item => item.Equals(value));
		}

		/// <summary>
		/// Determines whether the specified value is not in the specified collection
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="value"></param>
		/// <param name="collection"></param>
		/// <returns></returns>
		public static bool IsNotIn<T>(this T value, IEnumerable<T> collection)
		{
			if (collection == null)
				return true;
			
			if (value == null)
				return collection.All(item => item != null);
			
			return collection.All(item => !item.Equals(value));
		}

		/// <summary>
		/// Determines whether the specified value is not in the specified collection
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="value"></param>
		/// <param name="collection"></param>
		/// <returns></returns>
		public static bool IsNotIn<T>(this T value, params T[] collection)
		{
			if (value == null)
				return collection.All(item => item != null);
			
			return collection.All(item => !item.Equals(value));
		}

		/// <summary>
		/// Determines whether the specified values are all in the specified collection
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="values"></param>
		/// <param name="collection"></param>
		/// <returns></returns>
		public static bool AreAllIn<T>(this IEnumerable<T> values, IEnumerable<T> collection)
		{
			if (values is null || collection is null)
				return false;

			return values.All(value => value == null ? collection.Any(item => item == null) : collection.Any(item => item?.Equals(value) ?? false));
		}

		/// <summary>
		/// Projects each element of specified sequences to an <see cref="T:System.Collections.Generic.IEnumerable`1"/> and flattens the resulting sequences into one sequence.
		/// Null <paramref name="enumerations"/> and their values are excluded.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="enumerations"></param>
		/// <returns></returns>
		public static IEnumerable<T> SelectMany<T>(params IEnumerable<T>[] enumerations) where T : class
		{
			return enumerations?
				.Where(x => x != null)
				.SelectMany(x => x)
				.Where(x => x != null);
		}

		/// <summary>
		/// Checks if the <paramref name="values"/> is not null and contains any items
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="values"></param>
		/// <returns></returns>
		public static bool IsNotNullAny<T>(this IEnumerable<T> values)
		{
			return values != null && values.Any();
		}

		/// <summary>
		/// Checks if the <paramref name="values"/> is not null and contains any items
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="values"></param>
		/// <param name="predicate"></param>
		/// <returns></returns>
		public static bool IsNotNullAny<T>(this IEnumerable<T> values, Func<T, bool> predicate)
		{
			return values != null && values.Any(predicate);
		}
	}
}