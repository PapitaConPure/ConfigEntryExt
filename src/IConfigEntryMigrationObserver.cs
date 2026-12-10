namespace ConfigEntryExt {
	/// <summary>
	/// Represents a method that'll be invoked when a <see cref="ConfigEntryExt{T}"/> is migrated from a previous section and key.
	/// </summary>
	/// <param name="sender">The <see cref="ConfigEntryExt{T}"/> that migrated from a previous name.</param>
	/// <param name="previous">The previous section and key of the entry before migration.</param>
	/// <param name="current">The current section and key of the entry after migration.</param>
	public delegate void SettingMigratedEventHandler(
		object sender,
		SectionKeyPair previous,
		SectionKeyPair current);

	/// <summary>
	/// Defines methods for subscribing to and unsubscribing from <see cref="ConfigEntryExt{T}"/> name migrations.
	/// </summary>
	public interface IConfigEntryMigrationObserver {
		/// <summary>
		/// Subscribes the specified <paramref name="handler"/> to any name migrations that might trigger for an entry.
		/// </summary>
		/// <param name="handler">The handler that'll listen to entry name migrations.</param>
		void ObserveConfigEntryMigrated(SettingMigratedEventHandler handler);

		/// <summary>
		/// Unsubscribes the specified <paramref name="handler"/> from any name migrations that might trigger for this entry.
		/// </summary>
		/// <param name="handler">The handler that'll listen to entry name migrations.</param>
		void UnobserveConfigEntryMigrated(SettingMigratedEventHandler handler);
	}
}
