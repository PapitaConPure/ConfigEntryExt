using System;

namespace ConfigEntryExt {
	/// <summary>
	/// Defines methods for subscribing to and unsubscribing from config entry value changes.
	/// </summary>
	public interface IConfigEntryChangeObserver {
		/// <summary>
		/// Subscribes the specified <paramref name="handler"/> to changes in an entry's value.
		/// </summary>
		/// <param name="handler">The handler that'll listen to entry value changes.</param>
		void ObserveConfigEntryChanged(EventHandler handler);

		/// <summary>
		/// Unsubscribes the specified <paramref name="handler"/> from changes in an entry's value.
		/// </summary>
		/// <param name="handler">The handler that'll stop listening to entry value changes.</param>
		void UnobserveConfigEntryChanged(EventHandler handler);
	}
}
