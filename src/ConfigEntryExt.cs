using BepInEx;
using BepInEx.Configuration;
using ConfigEntryExt.Utils;
using System;

namespace ConfigEntryExt {
	/// <summary>
	/// Represents a wrapper for <see cref="ConfigEntry{T}"/> objects, providing improved type safety
	/// and some additional good-to-have utilities.
	/// </summary>
	/// <typeparam name="TValue">The type of the value stored by the entry.</typeparam>
	/// <param name="section">The section under which the entry is registered.</param>
	/// <param name="name">The name of the entry.</param>
	/// <param name="description">The description associated with the entry.</param>
	/// <param name="defaultValue">The default value assigned to the entry when it is first registered.</param>
	/// <param name="previousName">The previous section and key of the entry, whenever it should be migrated from an entry.</param>
	public class ConfigEntryExt<TValue>(
		string section,
		string name,
		string description,
		TValue defaultValue,
		SectionKeyPair? previousName = null)
		: IConfigEntryObserver
		where TValue : IComparable {
		internal event SettingMigratedEventHandler SettingMigrated;

		/// <summary>
		/// Gets the section under which the entry is registered.
		/// </summary>
		public string Section => this.FullName.Section;

		/// <summary>
		/// Gets the name of the entry.
		/// </summary>
		public string Name => this.FullName.Key;

		/// <summary>
		/// Gets the original description associated with the entry, before any modifiers are applied.
		/// </summary>
		public string Description { get; } = description;

		/// <summary>
		/// Takes the original description associated with the entry, applies all modifiers as defined through the
		/// <see cref="DescriptionModifiers"/> class, and returns the result of that.
		/// </summary>
		public string ModifiedDescription => DescriptionModifiers.Apply(this.Description);

		/// <summary>
		/// Gets the default value assigned to the entry when it is first registered.
		/// </summary>
		public TValue Default { get; } = defaultValue;

		/// <summary>
		/// Gets the section and key that identify the entry.
		/// </summary>
		public SectionKeyPair FullName { get; } = new(section, name);

		/// <summary>
		/// Gets the previous section and key of the entry, whenever it should be migrated from an existing entry.
		/// </summary>
		public SectionKeyPair? PreviousName { get; } = previousName;

		/// <summary>
		/// Gets the underlying, associated <see cref="ConfigEntry{TValue}"/> of this instance, after it's been registered.
		/// </summary>
		/// <remarks>Will return <see langword="null"/> if referenced before calling <see cref="RegisterFor(BaseUnityPlugin)"/> on this instance.</remarks>
		public ConfigEntry<TValue> ConfigEntry { get; private set; }

		private ConfigDefinition CachedConfigDefinition => field ??= this.FullName.ToConfigDefinition();

		/// <summary>
		/// Registers a <see cref="ConfigEntry{T}"/> for the specified plugin, based on this instance's definition,
		/// optionally migrating a related name that was registered on a previous execution before binding this one.
		/// </summary>
		/// <param name="plugin">The plugin under which the entry will be registered.</param>
		/// <returns>The registered <see cref="ConfigEntry{T}"/>.</returns>
		/// <exception cref="InvalidOperationException">When an entry with the same section and key is already registered.</exception>
		public ConfigEntry<TValue> RegisterFor(BaseUnityPlugin plugin) {
			if(plugin.Config.ContainsKey(this.CachedConfigDefinition))
				throw new InvalidOperationException($"Key '{this.Name}' in section '{this.Section}' already exists.");

			bool migratedEntry = this.PreviousName.HasValue
				&& this.TryMigrate(plugin.Config);

			this.ConfigEntry = this.MaterializeAndBind(plugin);

			if(migratedEntry)
				this.OnSettingMigrated(this.PreviousName.Value);

			return this.ConfigEntry;
		}

		private bool TryMigrate(ConfigFile configFile) {
			SectionKeyPair previousName = this.PreviousName.Value;

			bool hasCurrentOrphanedEntry = ConfigMigrationHelper.HasOrphanedEntry(configFile, this.FullName);

			bool migratedEntry = !hasCurrentOrphanedEntry
				&& ConfigMigrationHelper.TryMigrate(configFile, previousName, this.FullName);

			bool removedPreviousEntry = hasCurrentOrphanedEntry
				&& ConfigMigrationHelper.TryRemoveOrphanedEntry(configFile, previousName);

			if(migratedEntry || removedPreviousEntry)
				configFile.Save();

			return migratedEntry;
		}

		/// <remarks>Should call <see cref="BaseUnityPlugin.Config.Bind"/> on the <paramref name="plugin"/>.</remarks>
		protected virtual ConfigEntry<TValue> MaterializeAndBind(BaseUnityPlugin plugin)
			=> plugin.Config.Bind(
				this.Section, this.Name, this.Default,
				new ConfigDescription(this.ModifiedDescription, null));

		public void ObserveConfigEntryChanged(EventHandler handler) {
			this.ConfigEntry.SettingChanged += handler;
		}

		public void UnobserveConfigEntryChanged(EventHandler handler) {
			this.ConfigEntry.SettingChanged -= handler;
		}

		public void ObserveConfigEntryMigrated(SettingMigratedEventHandler handler) {
			this.SettingMigrated += handler;
		}

		public void UnobserveConfigEntryMigrated(SettingMigratedEventHandler handler) {
			this.SettingMigrated -= handler;
		}

		private void OnSettingMigrated(SectionKeyPair previous) {
			this.SettingMigrated?.Invoke(this, previous, this.FullName);
		}
	}
}
