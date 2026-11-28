using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Managers;
using Jotunn.Utils;
using UnityEngine;

namespace ChristmasParty;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency("com.jotunn.jotunn", BepInDependency.DependencyFlags.HardDependency)]
[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Major)]
public class ChristmasPartyPlugin : BaseUnityPlugin
{
	public const string PluginName = "ChristmasParty";
	public const string PluginVersion = "1.0.0";
	public const string PluginAuthor = "MagicMike";
	internal const string PluginGUID = "MagicMike.ChristmasParty";
	internal const string PluginCopy = "Copyright © MagicMike 2026";
	public const string PluginLink = "https://discord.gg/mnr36G6J4x";

	public static ChristmasPartyPlugin plugininstance;

	public static AssetBundle christmasBundle;
	public static string bundleName = "christmas_party";

	internal static ConfigFile ConfigFile;
	internal static ConfigFileWatcher ConfigFileWatcher;

	private Harmony harmony;

	public void Awake()
	{
		plugininstance = this;
		ConfigFile = Config;
		ConfigFileWatcher = new ConfigFileWatcher(Config, 1000L);
		Config.SaveOnConfigSet = false;
		MainConfig.InitConfigs(Config);

		MagicMike.ModSettings.ModSettings.Init(this);

		Config.Save();

		// Translations are only shown on clients (a dedicated server has no graphics device)
		if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
		{
			Translations.Load(this);
		}

		if (MainConfig.modEnabled.Value)
		{
			LoadAssetBundles();
			PrefabManager.OnVanillaPrefabsAvailable += LoadChristmasParty;
		}

		harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGUID);
	}

	public static void LoadAssetBundles()
	{
		// Read the whole embedded bundle into memory and load it from there. Loading it from the resource stream
		// (AssetUtils.LoadAssetBundleFromResources) crashes the game: the bundle is LZ4 compressed, so Unity keeps reading
		// it from the stream as assets are loaded, but that stream is closed as soon as the bundle has loaded.
		Assembly assembly = Assembly.GetExecutingAssembly();
		string resource = Array.Find(assembly.GetManifestResourceNames(), name => name.EndsWith("." + bundleName, StringComparison.Ordinal));
		if (resource != null)
		{
			using (Stream stream = assembly.GetManifestResourceStream(resource))
			using (MemoryStream memory = new MemoryStream())
			{
				stream.CopyTo(memory);
				christmasBundle = AssetBundle.LoadFromMemory(memory.ToArray());
			}
		}
		if (christmasBundle == null)
		{
			Jotunn.Logger.LogError("Failed to load asset bundle with name: " + bundleName);
		}
	}

	private void LoadChristmasParty()
	{
		try
		{
			if (christmasBundle != null)
			{
				AddPrefabs.LoadPieces();
			}
		}
		catch (Exception ex)
		{
			Jotunn.Logger.LogError("Exception caught while loading ChristmasParty pieces: " + ex.Message);
		}
		finally
		{
			PrefabManager.OnVanillaPrefabsAvailable -= LoadChristmasParty;
		}
	}

	internal static void TryAddPiece(Action addPiece)
	{
		try
		{
			addPiece();
		}
		catch (Exception ex)
		{
			Jotunn.Logger.LogError("Exception caught while adding " + addPiece.Method.Name + ": " + ex);
		}
	}

	private void Update()
	{
		Translations.Tick();
		XmasLights.Tick();
	}

	private void OnDestroy()
	{
		Translations.Unload();
		harmony?.UnpatchSelf();
	}
}
