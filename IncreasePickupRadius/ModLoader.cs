using UnityEngine;
using HarmonyLib;
using System.Reflection;

namespace MOD_NAMESPACE_PLACEHOLDER
{
	/// <summary>
	/// Entry point for the MOD_NAME_PLACEHOLDER mod.
	/// This mod [DESCRIPTION_PLACEHOLDER].
	/// </summary>
	public class ModLoader : IModLoader
	{
		private static Harmony harmony;

		/// <summary>
		/// Called when mod is first loaded.
		/// </summary>
		public void OnCreated()
		{
			Debug.Log("[MOD_NAME_PLACEHOLDER] OnCreated() called - Applying patches...");

			try
			{
				// Initialize Harmony for patching with error handling
				harmony = new Harmony("com.MOD_CONFIG_NAME_PLACEHOLDER");
				Debug.Log("[MOD_NAME_PLACEHOLDER] Harmony created, applying patches...");
				harmony.PatchAll(Assembly.GetExecutingAssembly());
				Debug.Log("[MOD_NAME_PLACEHOLDER] Patches applied successfully");
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[MOD_NAME_PLACEHOLDER] Error applying patches: {ex.Message}");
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
				harmony.UnpatchAll("com.MOD_CONFIG_NAME_PLACEHOLDER");
				harmony = null;
			}
		}

		/// <summary>
		/// Called when game is loaded.
		/// </summary>
		/// <param name="mode">Either a new game, or a previously saved game.</param>
		public void OnGameLoaded(LoadMode mode)
		{
			Debug.Log("[MOD_NAME_PLACEHOLDER] OnGameLoaded() called");
		}

		/// <summary>
		/// Called when game is unloaded.
		/// </summary>
		public void OnGameUnloaded()
		{
			Debug.Log("[MOD_NAME_PLACEHOLDER] OnGameUnloaded() called");
		}
	}
}
