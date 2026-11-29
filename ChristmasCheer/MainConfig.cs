using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using BepInEx.Configuration;
using Jotunn.Extensions;

namespace ChristmasCheer;

internal static class MainConfig
{
	public static ConfigEntry<bool> modEnabled;
	public static ConfigEntry<LightPattern> lightsPattern;
	public static ConfigEntry<float> lightsSpeed;
	public static ConfigEntry<LightPattern> lights02Pattern;
	public static ConfigEntry<float> lights02Speed;
	public static ConfigEntry<LightPattern> angelsPattern;
	public static ConfigEntry<float> angelsSpeed;
	public static ConfigEntry<LightPattern> bellsPattern;
	public static ConfigEntry<float> bellsSpeed;
	public static ConfigEntry<LightPattern> deerPattern;
	public static ConfigEntry<float> deerSpeed;
	public static ConfigEntry<LightPattern> snowmanPattern;
	public static ConfigEntry<float> snowmanSpeed;
	public static ConfigEntry<LightPattern> gatesPattern;
	public static ConfigEntry<float> gatesSpeed;
	public static ConfigEntry<LightPattern> gingerbreadPattern;
	public static ConfigEntry<float> gingerbreadSpeed;
	public static ConfigEntry<LightPattern> garlandPattern;
	public static ConfigEntry<float> garlandSpeed;
	public static ConfigEntry<LightPattern> wreathPattern;
	public static ConfigEntry<float> wreathSpeed;
	public static ConfigEntry<LightPattern> carouselPattern;
	public static ConfigEntry<float> carouselSpeed;
	public static ConfigEntry<float> carouselMusicVolume;
	public static ConfigEntry<float> trainSoundVolume;
	public static ConfigEntry<LightPattern> treePattern;
	public static ConfigEntry<float> treeSpeed;

	public static void InitConfigs(ConfigFile config)
	{
		modEnabled = config.BindConfigInOrder("General Settings", "Enable Plugin", defaultValue: true, "Enable plugin.\n(A local setting, never synced from a server).\n", synced: false, sectionOrder: true, settingOrder: true);

		BindLights(config, "Fairy Lights", "the fairy lights", out lightsPattern, out lightsSpeed);
		BindLights(config, "Snowflake Lights", "the snowflake lights", out lights02Pattern, out lights02Speed,
			note: "The snowflakes are all white: ColourWave fades them in and out in turn, like SlowGlow, and Combination leaves it out.\n");
		// The window lights each glow as one picture
		const string windowNote = "The picture glows as one: Chase and ColourWave fade it in and out, like SlowGlow, and Combination leaves out ColourWave.\n";
		BindLights(config, "Angel Lights", "the angel lights", out angelsPattern, out angelsSpeed, note: windowNote);
		BindLights(config, "Bell Lights", "the bell lights", out bellsPattern, out bellsSpeed, note: windowNote);
		BindLights(config, "Reindeer Lights", "the reindeer lights", out deerPattern, out deerSpeed, note: windowNote);
		BindLights(config, "Snowman Lights", "the snowman lights", out snowmanPattern, out snowmanSpeed, note: windowNote);
		BindLights(config, "Christmas Garland", "the lights on the Christmas garland", out garlandPattern, out garlandSpeed);
		BindLights(config, "Christmas Wreath", "the lights on the Christmas wreath", out wreathPattern, out wreathSpeed);

		BindLights(config, "Christmas Tree", "the lights on the Christmas tree", out treePattern, out treeSpeed);

		BindLights(config, "Christmas Gates", "the lights on both posts of the Christmas gates", out gatesPattern, out gatesSpeed);

		BindLights(config, "Gingerbread House", "the lights on the gingerbread house", out gingerbreadPattern, out gingerbreadSpeed);

		BindLights(config, "Christmas Carousel", "the lights on the Christmas carousel", out carouselPattern, out carouselSpeed);
		carouselMusicVolume = config.BindConfigInOrder("Christmas Carousel", "Music Volume", defaultValue: 0.8f, "Volume of the music a running carousel plays, from 0 (off) to 1 (full). Follows the game's ambient volume too. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0f, 1f));

		trainSoundVolume = config.BindConfigInOrder("Christmas Toy Train", "Sound Volume", defaultValue: 0.6f, "Volume of the chugging and whistle a running toy train makes, from 0 (off) to 1 (full). Follows the game's ambient volume too. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0f, 1f));

		// Decimal settings rounded (and kept in range) whichever editor sets them
		MagicMike.ModSettings.ConfigRounding.RoundAll(config);

		CarryOverOldSections(config);
	}

	// A light set's Pattern and Speed settings, in their own section
	private static void BindLights(ConfigFile config, string section, string what, out ConfigEntry<LightPattern> pattern, out ConfigEntry<float> speed, string note = "")
	{
		pattern = config.BindConfigInOrder(section, "Pattern", defaultValue: LightPattern.Combination, "How " + what + " change.\nSteady: always on.\nChase: a bright pulse runs along the lights.\nColourWave: the colours move along the lights.\nTwinkle: bulbs flick on and off at random.\nSlowGlow: bulbs slowly fade in and out in turn.\nFlash: every bulb blinks together.\nCombination: runs through all of them in turn.\n" + note + "Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		speed = config.BindConfigInOrder(section, "Speed", defaultValue: 1f, "How fast the pattern runs (1 is normal). Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0.25f, 3f));
	}
	// Sections that were renamed: the new name, and the names it had before
	private static readonly Dictionary<string, string[]> OldSections = new Dictionary<string, string[]>
	{
	};

	// Settings that were removed (section name without its number, setting): taken out of the config file
	private static readonly HashSet<(string Section, string Key)> RemovedSettings = new HashSet<(string, string)>
	{
	};

	/// <summary>
	/// Sections are numbered in the config file ("2 - Shape"), so adding or removing one renumbers those after it, and a setting
	/// saved under the old number would be left behind (orphaned) and go back to its default. A setting still at its default
	/// takes the value it had under its section's old number (or old name, from <see cref="OldSections"/>), and the old entry
	/// is removed from the file.
	/// </summary>
	private static void CarryOverOldSections(ConfigFile config)
	{
		Dictionary<ConfigDefinition, string> orphans;
		try
		{
			PropertyInfo property = typeof(ConfigFile).GetProperty("OrphanedEntries", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			orphans = property?.GetValue(config) as Dictionary<ConfigDefinition, string>;
		}
		catch (System.Exception e)
		{
			Jotunn.Logger.LogWarning("[ChristmasCheer] Could not look for settings under old section names: " + e.Message);
			return;
		}
		if (orphans == null || orphans.Count == 0)
		{
			return;
		}

		int carried = 0, dropped = 0;
		HashSet<ConfigEntryBase> handled = new HashSet<ConfigEntryBase>();
		bool saveOnSet = config.SaveOnConfigSet;
		config.SaveOnConfigSet = false;
		try
		{
			// An earlier renumbering can leave the same setting under several old numbers; the highest is the latest
			foreach (ConfigDefinition old in orphans.Keys.OrderByDescending(d => SectionNumber(d.Section)).ToList())
			{
				string oldName = SectionName(old.Section);
				if (RemovedSettings.Contains((oldName, old.Key)))
				{
					orphans.Remove(old);
					dropped++;
					continue;
				}
				ConfigEntryBase entry = ((IDictionary<ConfigDefinition, ConfigEntryBase>)config).Values.FirstOrDefault(e => e.Definition.Key == old.Key && e.Definition.Section != old.Section
					&& (SectionName(e.Definition.Section) == oldName || OldSections.TryGetValue(SectionName(e.Definition.Section), out string[] before) && before.Contains(oldName)));
				if (entry == null)
				{
					continue;   // (not one of ours any more: left as it is)
				}
				if (handled.Add(entry) && Equals(entry.BoxedValue, entry.DefaultValue))
				{
					try
					{
						entry.SetSerializedValue(orphans[old]);
						carried++;
					}
					catch (System.Exception e)
					{
						Jotunn.Logger.LogWarning("[ChristmasCheer] Could not carry over " + old.Section + " / " + old.Key + ": " + e.Message);
					}
				}
				orphans.Remove(old);
				dropped++;
			}
		}
		finally
		{
			config.SaveOnConfigSet = saveOnSet;
		}
		if (dropped > 0)
		{
			config.Save();
			Jotunn.Logger.LogInfo("[ChristmasCheer] Tidied " + dropped + " old setting(s) out of the config file (" + carried + " carried over to their new section).");
		}
	}

	// A section's name without the number in front ("2 - Shape": Shape)
	private static string SectionName(string section) => Regex.Replace(section ?? "", @"^\d+\s*-\s*", "");

	private static int SectionNumber(string section)
	{
		Match match = Regex.Match(section ?? "", @"^(\d+)\s*-");
		return match.Success ? int.Parse(match.Groups[1].Value) : -1;
	}
}
