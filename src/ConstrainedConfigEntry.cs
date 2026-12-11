using BepInEx;
using BepInEx.Configuration;
using System;

namespace ConfigEntryExt {
	/// <summary>
	/// Represents a constrained wrapper for <see cref="ConfigEntry{T}"/> objects, providing improved type safety
	/// and additional utilities for enforcing acceptable entry values on top of the ones provided
	/// by <see cref="ConfigEntryExt{T}"/>.
	/// </summary>
	/// <typeparam name="TValue">The type of the value stored by the entry.</typeparam>
	/// <typeparam name="TConstraint">The type of the constraint applied to the entry.</typeparam>
	/// <param name="section">The section under which the entry is registered.</param>
	/// <param name="name">The name of the entry.</param>
	/// <param name="description">The description associated with the entry.</param>
	/// <param name="defaultValue">The default value assigned to the entry when it is first registered.</param>
	/// <param name="constraint">The constraint that defines the acceptable values for the entry.</param>
	/// <param name="previousName">The previous section and key of the entry, whenever it should be migrated from an entry.</param>
	public sealed class ConstrainedConfigEntry<TValue, TConstraint>(
		string section,
		string name,
		string description,
		TValue defaultValue,
		TConstraint constraint,
		SectionKeyPair? previousName = null
	): ConfigEntryExt<TValue>(section, name, description, defaultValue, previousName)
		where TValue : IComparable
		where TConstraint : IEntryConstraint<TValue> {
		/// <summary>
		/// Gets the constraint applied to the entry, defining its acceptable values.
		/// </summary>
		public TConstraint Constraint { get; } = constraint;

		protected override ConfigEntry<TValue> MaterializeAndBind(BaseUnityPlugin plugin)
			=> plugin.Config.Bind(
				this.CachedConfigDefinition,
				this.Default,
				new ConfigDescription(this.ModifiedDescription, this.Constraint.AcceptableValue));
	}
}
