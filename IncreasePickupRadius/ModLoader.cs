using UnityEngine;
using HarmonyLib;
using System.Reflection;

namespace IncreasePickupRadius
{
	/// <summary>
	/// Entry point for the Increase Pickup Radius mod.
	/// This mod increases the pickup radius for items with the AutoPickup attribute.
	/// </summary>
	public class ModLoader : IModLoader
	{
		private static Harmony harmony;
		private static ModConfig config;

		/// <summary>
		/// Called when mod is first loaded.
		/// </summary>
		public void OnCreated()
		{
			// Debug.Log"[IncreasePickupRadius] OnCreated() called - Applying patches...");

			try
			{
				// Initialize configuration
				config = ModConfig.GetDefault();
				config.ValidateSettings();
				config.ApplySettings();

				// Initialize Harmony for patching with error handling
				harmony = new Harmony("com.ggoDeye.increase-pickup-radius");
				// Debug.Log"[IncreasePickupRadius] Harmony created, applying patches...");
				harmony.PatchAll(Assembly.GetExecutingAssembly());
				// Debug.Log"[IncreasePickupRadius] Patches applied successfully");
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[IncreasePickupRadius] Error applying patches: {ex.Message}");
			}
		}

		/// <summary>
		/// Called when mod is unloaded.
		/// </summary>
		public void OnReleased()
		{
			// Clean up patches
			if (harmony != null)
			{
				harmony.UnpatchAll("com.ggoDeye.increase-pickup-radius");
				harmony = null;
			}

			// Debug.Log"[IncreasePickupRadius] Mod unloaded and patches removed");
		}

		/// <summary>
		/// Called when game is loaded.
		/// </summary>
		/// <param name="mode">Either a new game, or a previously saved game.</param>
		public void OnGameLoaded(LoadMode mode)
		{
			// Debug.Log$"[IncreasePickupRadius] OnGameLoaded() called - Load mode: {mode}");

			// Reapply configuration when game loads
			if (config != null)
			{
				config.ApplySettings();
			}
		}

		/// <summary>
		/// Called when game is unloaded.
		/// </summary>
		public void OnGameUnloaded()
		{
			// Debug.Log"[IncreasePickupRadius] OnGameUnloaded() called");
		}

		/// <summary>
		/// Get the current mod configuration.
		/// </summary>
		public static ModConfig GetConfig()
		{
			return config ?? ModConfig.GetDefault();
		}

		/// <summary>
		/// Update the mod configuration and apply settings.
		/// </summary>
		public static void UpdateConfig(ModConfig newConfig)
		{
			if (newConfig != null)
			{
				config = newConfig;
				config.ValidateSettings();
				config.ApplySettings();
				// Debug.Log"[IncreasePickupRadius] Configuration updated and applied");
			}
		}
	}
}