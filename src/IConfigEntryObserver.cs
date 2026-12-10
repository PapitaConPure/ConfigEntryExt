namespace ConfigEntryExt {
	/// <summary>
	/// Combines <see cref="IConfigEntryChangeObserver"/> and <see cref="IConfigEntryMigrationObserver"/>,
	/// providing methods for observing config entry value changes and name migrations.
	/// </summary>
	public interface IConfigEntryObserver: IConfigEntryChangeObserver, IConfigEntryMigrationObserver;
}
