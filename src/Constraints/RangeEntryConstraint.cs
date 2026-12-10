using BepInEx.Configuration;
using System;

namespace ConfigEntryExt.Constraints {
	/// <summary>
	/// Defines a constraint that restricts an entry's values to a specified inclusive range.
	/// </summary>
	/// <typeparam name="TValue">The type of the value stored by the entry and subjected to this constraint.</typeparam>
	/// <param name="Min">The minimum acceptable value.</param>
	/// <param name="Max">The maximum acceptable value.</param>
	public sealed record RangeEntryConstraint<TValue>(TValue Min, TValue Max): IEntryConstraint<TValue> where TValue : IComparable {
		public AcceptableValueBase AcceptableValue { get; } = new AcceptableValueRange<TValue>(Min, Max);

		public TValue Clamp(TValue value) => (TValue)this.AcceptableValue.Clamp(value);

		public bool IsValid(object value) => this.AcceptableValue.IsValid(value);
	}
}
