using System;
using UnityEngine;

namespace IncreasePickupRadius
{
	/// <summary>
	/// Configuration settings for the Increase Pickup Radius mod.
	/// These settings can be modified to customize the pickup behavior.
	/// </summary>
	[Serializable]
	public class ModConfig
	{
		[Header("Pickup Radius Settings")]
		[Tooltip("Multiplier for the pickup radius (vacuumDistance and pickDistance). Higher values = larger pickup range.")]
		[Range(1.0f, 20.0f)]
		public float PickupRadiusMultiplier = 12.0f;

		[Tooltip("Multiplier for vacuum speed. Higher values = items move faster toward you.")]
		[Range(1.0f, 10.0f)]
		public float VacuumSpeedMultiplier = 5.0f;


		[Header("Debug Settings")]
		[Tooltip("Enable debug logging to see pickup radius changes in the console.")]
		public bool EnableDebugLogging = false;

		[Tooltip("Show pickup radius multiplier in debug messages.")]
		public bool ShowMultiplierInLogs = true;

		/// <summary>
		/// Apply the configuration settings to the patch classes.
		/// This should be called when the mod loads or when settings change.
		/// </summary>
		public void ApplySettings()
		{
			// Apply settings to AutoPickItem patch
			AutoPickItemPatch.PickupRadiusMultiplier = PickupRadiusMultiplier;
			AutoPickItemPatch.VacuumSpeedMultiplier = VacuumSpeedMultiplier;

			if (EnableDebugLogging)
			{
				// Debug.Log$"[IncreasePickupRadius] Configuration applied:");
				// Debug.Log$"  - Pickup Radius Multiplier: {PickupRadiusMultiplier}x");
				// Debug.Log$"  - Vacuum Speed Multiplier: {VacuumSpeedMultiplier}x");
			}
		}

		/// <summary>
		/// Get a default configuration instance.
		/// </summary>
		public static ModConfig GetDefault()
		{
			return new ModConfig();
		}

		/// <summary>
		/// Validate the configuration settings and clamp values to valid ranges.
		/// </summary>
		public void ValidateSettings()
		{
			PickupRadiusMultiplier = Mathf.Clamp(PickupRadiusMultiplier, 1.0f, 20.0f);
			VacuumSpeedMultiplier = Mathf.Clamp(VacuumSpeedMultiplier, 1.0f, 10.0f);
		}
	}
}

