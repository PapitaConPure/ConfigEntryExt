using System;
using System.Collections.Generic;

namespace ConfigEntryExt {
	/// <summary>
	/// Provides an interface for applying description modifiers to <see cref="ConfigEntryExt"/> objects' descriptions
	/// before they get registered as BepInEx config entries.
	/// </summary>
	public static class DescriptionModifiers {
		private sealed class Modifier(Func<string, string> modifyFn): IDisposable {
			Func<string, string> modifyFn = modifyFn;

			public Func<string, string> Modify => modifyFn;

			public void Dispose() {
				this.modifyFn = null;
			}
		}

		private static readonly List<Modifier> Modifiers = [];

		/// <summary>
		/// Adds a the specified function as a new description modifier node in the modifiers chain.
		/// </summary>
		/// <param name="modifyFn">The function that the modifier node uses to modify a description and pass the result down the chain.</param>
		/// <exception cref="ArgumentNullException"></exception>
		public static void Register(Func<string, string> modifier) {
			if(modifier == null)
				throw new ArgumentNullException(nameof(modifier));

			Modifiers.Add(new(modifier));
		}

		/// <summary>
		/// Clears the chain of description modifiers, leaving it empty.
		/// </summary>
		public static void Clear() {
			foreach(Modifier modifier in Modifiers)
				modifier?.Dispose();

			Modifiers.Clear();
		}

		internal static string Apply(string description) {
			foreach(Modifier modifier in Modifiers)
				description = modifier.Modify(description)
					?? throw new InvalidOperationException("A description modifier returned null.");

			return description;
		}
	}
}
