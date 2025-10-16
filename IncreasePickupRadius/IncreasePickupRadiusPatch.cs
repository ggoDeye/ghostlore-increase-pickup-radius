using UnityEngine;
using HarmonyLib;
using System.Reflection;

namespace IncreasePickupRadius
{
	/// <summary>
	/// Harmony patches for increasing AutoPickup radius in Ghostlore.
	/// This mod increases the pickup radius for items with the AutoPickup attribute.
	/// Performance optimized: Sets values once during initialization instead of every frame.
	/// </summary>
	[HarmonyPatch(typeof(AutoPickItem))]
	public class AutoPickItemPatch
	{
		/// <summary>
		/// Multiplier for pickup radius. Can be configured via ModConfig.
		/// </summary>
		public static float PickupRadiusMultiplier = 12.0f;

		/// <summary>
		/// Multiplier for vacuum speed. Can be configured via ModConfig.
		/// </summary>
		public static float VacuumSpeedMultiplier = 5.0f;

		/// <summary>
		/// Cache for original values to avoid repeated reflection calls.
		/// </summary>
		private static readonly FieldInfo vacuumDistanceField = typeof(AutoPickItem).GetField("vacuumDistance", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly FieldInfo pickDistanceField = typeof(AutoPickItem).GetField("pickDistance", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly FieldInfo vacuumSpeedField = typeof(AutoPickItem).GetField("vacuumSpeed", BindingFlags.NonPublic | BindingFlags.Instance);

		/// <summary>
		/// Postfix patch for AutoPickItem.TriggerOnCharacterSpawn to set pickup radius once during initialization.
		/// This is much more performant than modifying values every frame in FixedUpdate.
		/// </summary>
		[HarmonyPostfix]
		[HarmonyPatch("TriggerOnCharacterSpawn")]
		static void Postfix(AutoPickItem __instance)
		{
			try
			{
				if (vacuumDistanceField != null && pickDistanceField != null && vacuumSpeedField != null)
				{
					// Get current values
					float currentVacuumDistance = (float)vacuumDistanceField.GetValue(__instance);
					float currentPickDistance = (float)pickDistanceField.GetValue(__instance);
					float currentVacuumSpeed = (float)vacuumSpeedField.GetValue(__instance);

					// Apply multiplier to increase pickup range (set once during initialization)
					vacuumDistanceField.SetValue(__instance, currentVacuumDistance * PickupRadiusMultiplier);
					pickDistanceField.SetValue(__instance, currentPickDistance * PickupRadiusMultiplier);
					vacuumSpeedField.SetValue(__instance, currentVacuumSpeed * VacuumSpeedMultiplier);
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[IncreasePickupRadius] Error in AutoPickItem TriggerOnCharacterSpawn postfix: {ex.Message}");
			}
		}

		/// <summary>
		/// Postfix patch for AutoPickItem.OnCharacterAfterDeserialize to handle loaded characters.
		/// This ensures the pickup radius is applied when loading saved games.
		/// </summary>
		[HarmonyPostfix]
		[HarmonyPatch("OnCharacterAfterDeserialize")]
		static void PostfixDeserialize(AutoPickItem __instance)
		{
			try
			{
				if (vacuumDistanceField != null && pickDistanceField != null && vacuumSpeedField != null)
				{
					// Get current values
					float currentVacuumDistance = (float)vacuumDistanceField.GetValue(__instance);
					float currentPickDistance = (float)pickDistanceField.GetValue(__instance);
					float currentVacuumSpeed = (float)vacuumSpeedField.GetValue(__instance);

					// Apply multiplier to increase pickup range (set once during deserialization)
					vacuumDistanceField.SetValue(__instance, currentVacuumDistance * PickupRadiusMultiplier);
					pickDistanceField.SetValue(__instance, currentPickDistance * PickupRadiusMultiplier);
					vacuumSpeedField.SetValue(__instance, currentVacuumSpeed * 100);
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[IncreasePickupRadius] Error in AutoPickItem OnCharacterAfterDeserialize postfix: {ex.Message}");
			}
		}
	}
}