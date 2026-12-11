using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace ConfigEntryExt.Utils {
	internal static class ConfigMigrationHelper {
		//private Dictionary<ConfigDefinition, string> OrphanedEntries { get; } = ...
		private static readonly PropertyInfo OrphanedEntriesProperty =
			typeof(ConfigFile).GetProperty("OrphanedEntries",
				BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			?? throw new MissingMemberException(typeof(ConfigFile).FullName, "OrphanedEntries");

		public static bool TryMigrate(ConfigFile configFile, ConfigDefinition previousDefinition, ConfigDefinition currentDefinition) {
			IDictionary<ConfigDefinition, string> orphanedEntries = GetOrphanedEntriesFrom(configFile);

			bool hasCurrentEntry = orphanedEntries.ContainsKey(currentDefinition);

			bool migratedEntry = !hasCurrentEntry && TryMigrate(orphanedEntries, previousDefinition, currentDefinition);
			bool removedPreviousEntry = hasCurrentEntry && orphanedEntries.Remove(previousDefinition);

			if(migratedEntry || removedPreviousEntry)
				configFile.Save();

			return migratedEntry;
		}
		private static bool TryMigrate(IDictionary<ConfigDefinition, string> orphanedEntries, ConfigDefinition previousDefinition, ConfigDefinition currentDefinition) {
			if(!orphanedEntries.TryGetValue(previousDefinition, out string previousValue))
				return false;

			orphanedEntries.Remove(previousDefinition);
			orphanedEntries.Add(currentDefinition, previousValue);

			return true;
		}

		private static readonly ConditionalWeakTable<ConfigFile, IDictionary<ConfigDefinition, string>> cachedOrphanedEntries = [];
		private static IDictionary<ConfigDefinition, string> GetOrphanedEntriesFrom(ConfigFile configFile)
			=> cachedOrphanedEntries.GetValue(configFile,
				cf => (IDictionary<ConfigDefinition, string>)OrphanedEntriesProperty.GetValue(cf));
	}
}
