using BepInEx.Configuration;
using System;

namespace ConfigEntryExt {
	/// <summary>
	/// Defines a constraint for a <see cref="ConfigEntryExt{T}"/> values, providing methods for clamping and checking these.
	/// </summary>
	/// <typeparam name="TValue">The type of the value stored by the entry and subjected to this constraint.</typeparam>
	public interface IEntryConstraint<TValue> where TValue : IComparable {
		/// <summary>
		/// Gets the underlying <see cref="AcceptableValueBase"/> used to define the acceptable values of a config entry.
		/// </summary>
		AcceptableValueBase AcceptableValue { get; }

		/// <summary>
		/// Restricts the specified <paramref name="value"/> to this constraint's acceptable values.
		/// </summary>
		/// <param name="value">The value to clamp.</param>
		/// <returns>The clamped value.</returns>
		TValue Clamp(TValue value);

		/// <summary>
		/// Determines whether the specified <paramref name="value"/> satisfies this constraint's acceptable values
		/// (<see langword="true"/>) or not (<see langword="false"/>).
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
		bool IsValid(object value);
	}
}
