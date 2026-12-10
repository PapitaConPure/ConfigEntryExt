using BepInEx.Configuration;
using System;
using ConfigEntryExt.Patches;

namespace ConfigEntryExt.Constraints {
	/// <summary>
	/// Defines a constraint that restricts an entry's values to a predefined list of enum members.
	/// </summary>
	/// <typeparam name="TValue">The enum type whose members define the acceptable values.</typeparam>
	/// <param name="Values">The enum members that are considered acceptable.</param>
	public sealed record ListEntryConstraint<TValue>(params TValue[] Values): IEntryConstraint<TValue> where TValue : struct, Enum {
		/// <summary>
		/// Creates a <see cref="ListEntryConstraint{TValue}"/> using the members of the specified enum type as acceptable values.
		/// </summary>
		/// <param name="ValuesEnum">The enum type whose members define the acceptable values.</param>
		public ListEntryConstraint(Type ValuesEnum) : this(Enum.GetValues(ValuesEnum) as TValue[]) { }

		public AcceptableValueBase AcceptableValue { get; } = new AcceptableValueEnum<TValue>(Values);

		public TValue Clamp(TValue value) => (TValue)this.AcceptableValue.Clamp(value);

		public bool IsValid(object value) => this.AcceptableValue.IsValid(value);
	}
}
