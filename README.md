# Papita's ConfigEntryExt
I made this thing for my mods to use. It doesn't change anything Risk of Rain, so you can ignore it. Just don't disable or remove it.

If you're a developer, feel free to use this. I only made this for myself and my silly way of doing things, though.

## What the heck is this thing exactly?
This provides a wrapper for BepInEx's `ConfigEntry`, called `ConfigEntryExt`. It's typing is safer and it provides some nice utilities sprinkled on top:
* **Name migration**: if you want to change an entry's name, set the `previousName` in the constructor to the previous section and key this entry had.
  * *To-Do*: entry type migration maybe??????? don't need itttttttttttttttttt t
* **Description modifiers**: I think I'm literally the only person adding cute colors to descriptions in Risk of Options. This lets you remove the style tags on the TS client's side because those don't render outside of the game, of course. It may have other uses but I only use it for that right now.
* Generics are sometimes a pain in the ass so I added some interfaces for subscribing to and unsubscribing from the config entry's value changes and name migrations.
* That's it lmao.

## Usage
Should be easy to understand.
```csharp
//settings.cs
using ConfigEntryExt;

namespace SomeMod.Settings {
	internal static class ModSettings {
		public ConfigEntryExt<bool> Toggle = new(
			section: "Section",
			name: "Toggle",
			description: "This toggle's description.",
			defaultValue: 5);

		public static readonly ConstrainedConfigEntry<int, RangeEntryConstraint<int>> SomeInteger = new(
			section: "Section",
			name: "Some Integer",
			description: "This integer number's description.",
			defaultValue: 0,
			constraint: new(Min: -10, Max: 10));

		public static readonly ConstrainedConfigEntry<float, RangeEntryConstraint<float>> SomeFraction = new(
			section: "Another Section",
			name: "Some Fraction",
			previousName: new("Weird Section", "Some Decimal Value"),
			description: "This fractional number's description.",
			defaultValue: 44.5f,
			constraint: new(Min: 0f, Max: 100f));

		public enum SomeOptions { A, B, C }
		public static readonly ConstrainedConfigEntry<SomeOptions, ListEntryConstraint<SomeOptions>> Choice = new(
			section: "Another Section",
			name: "Choice of Your Life",
			description: "This choice's description.",
			defaultValue: SomeOptions.A,
			constraint: new(typeof(SomeOptions)));
	}
}
```
```csharp
//plugin.cs
using BepInEx;
using SomeMod.Settings;

namespace SomeMod {
	[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
	public sealed class SomeModPlugin: BaseUnityPlugin {
		//Realized config entries
		internal static ConfigEntry<bool> Toggle;
		internal static ConfigEntry<int> SomeInteger;
		internal static ConfigEntry<float> SomeFraction;
		internal static ConfigEntry<SomeOptions> Choice;

		public void Awake() {
			RegisterSettings();

			if(Toggle.Value)
				this.Logger.LogDebug("Wao!!!");
		}

		//You might want a class to manage config entry registration
		private void RegisterSettings() {
			//Observe migrations
			ModSettings.Toggle.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.SomeInteger.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.SomeFraction.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);
			ModSettings.Choice.ObserveConfigEntryMigrated(ConfigEntryExt_SettingMigrated);

			//Realize and bind config entries from ConfigEntryExt definitions
			Toggle = ModSettings.Toggle.RegisterFor(this);
			SomeInteger = ModSettings.SomeInteger.RegisterFor(this);
			SomeFraction = ModSettings.SomeFraction.RegisterFor(this);
			Choice = ModSettings.Choice.RegisterFor(this);
		}

		//This is the only thing I use the migration observer for btw
		private void ConfigEntryExt_SettingMigrated(
			object sender,
			SectionKeyPair previous,
			SectionKeyPair current) {
			this.Logger.LogInfo($"Migrated setting {sender} - from '{previous}' to '{current}'.");
		}
	}
}
```
Does code block syntax even work in thunderstore clients? We're about to find out.
