using BepInEx.Configuration;
using System;

namespace ConfigEntryExt {
	/// <summary>
	/// Represents a config entry's identity (section and key).
	/// </summary>
	/// <param name="Section">The section under which the config entry is registered.</param>
	/// <param name="Key">The key of the config entry within the section.</param>
	public readonly record struct SectionKeyPair(string Section, string Key) {
		/// <summary>
		/// Creates a <see cref="SectionKeyPair"/> from the specified <paramref name="definition"/>.
		/// </summary>
		/// <param name="definition">The config definition from which to extract the section and key.</param>
		/// <returns>The derived <see cref="SectionKeyPair"/>.</returns>
		public static SectionKeyPair From(ConfigDefinition definition)
			=> new(definition.Section, definition.Key);

		/// <summary>
		/// Creates a <see cref="SectionKeyPair"/> from the specified <paramref name="entry"/>.
		/// </summary>
		/// <typeparam name="TValue">The type of value stored by the config entry.</typeparam>
		/// <param name="entry">The entry from which to extract the section and key.</param>
		/// <returns>The derived <see cref="SectionKeyPair"/>.</returns>
		public static SectionKeyPair From<TValue>(ConfigEntry<TValue> entry)
			=> From(entry.Definition);

		/// <summary>
		/// Creates a <see cref="SectionKeyPair"/> from the specified <paramref name="entry"/>.
		/// </summary>
		/// <typeparam name="TValue">The type of value stored by the config entry.</typeparam>
		/// <param name="entry">The entry from which to extract the section and key.</param>
		/// <returns>The derived <see cref="SectionKeyPair"/>.</returns>
		public static SectionKeyPair From<TValue>(ConfigEntryExt<TValue> entry) where TValue : IComparable
			=> From(entry.ConfigEntry.Definition);

		internal ConfigDefinition ToConfigDefinition()
			=> new(this.Section, this.Key);

		/// <summary>
		/// Returns a string representation of this pair's section and key.
		/// </summary>
		/// <returns>A string with the format: "{Section} → {Key}".</returns>
		public override string ToString() => $"{this.Section} → {this.Key}";
	}
}
